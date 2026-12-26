// Lighting-only preview for already exported Sculta triangles.
// Uses the public Embree 4 scalar ray C ABI. This file does not create,
// modify, retopologize, or export geometry; it only traces the existing GLB.
#include <cmath>
#include <cstdint>
#include <cstring>
#include <algorithm>
#include <vector>
#include <cstdio>
#include <limits>
#ifdef _OPENMP
#include <omp.h>
#endif

extern "C" {
using Handle=void*;
Handle rtcNewDevice(const char*);
int rtcGetDeviceError(Handle);
Handle rtcNewScene(Handle);
Handle rtcNewGeometry(Handle, unsigned);
void* rtcSetNewGeometryBuffer(Handle,unsigned,unsigned,unsigned,size_t,size_t);
void rtcCommitGeometry(Handle);
unsigned rtcAttachGeometry(Handle,Handle);
void rtcReleaseGeometry(Handle);
void rtcCommitScene(Handle);
void rtcReleaseScene(Handle);
void rtcReleaseDevice(Handle);
void rtcIntersect1(Handle,void*,void*);
void rtcOccluded1(Handle,void*,void*);
}

// ABI fields are documented in Embree 4's RTCRay / RTCHit. Extra storage
// is reserved for instance-id stack entries; this scene is a single mesh
// (no Embree instance geometry), so only geomID and primID are consumed.
struct alignas(16) Ray {
    float ox,oy,oz,tnear,dx,dy,dz,time,tfar;
    uint32_t mask,id,flags;
};
struct alignas(16) Hit {
    float nx,ny,nz,u,v;
    uint32_t prim,geom;
    uint32_t unused[33];
};
struct alignas(16) RayHit { Ray ray; Hit hit; };
static_assert(sizeof(Ray)==48, "Embree scalar ray ABI");

struct V {float x,y,z; V():x(0),y(0),z(0){} V(float a,float b,float c):x(a),y(b),z(c){}};
V operator+(V a,V b){return {a.x+b.x,a.y+b.y,a.z+b.z};}
V operator-(V a,V b){return {a.x-b.x,a.y-b.y,a.z-b.z};}
V operator-(V a){return {-a.x,-a.y,-a.z};}
V operator*(V a,float b){return {a.x*b,a.y*b,a.z*b};}
V operator*(float b,V a){return a*b;}
V operator*(V a,V b){return {a.x*b.x,a.y*b.y,a.z*b.z};}
V operator/(V a,float b){return a*(1.0f/b);}
V& operator+=(V&a,V b){a=a+b;return a;}
float dot(V a,V b){return a.x*b.x+a.y*b.y+a.z*b.z;}
V cross(V a,V b){return {a.y*b.z-a.z*b.y,a.z*b.x-a.x*b.z,a.x*b.y-a.y*b.x};}
float len(V a){return std::sqrt(dot(a,a));}
V normal(V a){float l=len(a);return l>1e-15f?a/l:V{0,1,0};}
float sat(float f){return std::max(0.f,std::min(1.f,f));}
float mix(float a,float b,float t){return a+(b-a)*t;}
V mix(V a,V b,float t){return a+(b-a)*t;}
V load(const float*p){return {p[0],p[1],p[2]};}
constexpr float PI=3.14159265358979323846f;
uint32_t hash(uint32_t x){x^=x>>16;x*=0x7feb352du;x^=x>>15;x*=0x846ca68bu;x^=x>>16;return x;}
float rand01(uint32_t& state){state=hash(state+0x9e3779b9u);return (state>>8)*(1.f/16777216.f);}
float lattice(int x,int y,int z){
    return (hash(uint32_t(x)*0xa341316cu^uint32_t(y)*0xc8013ea4u^uint32_t(z)*0xad90777du)>>8)*(1.f/16777216.f);
}
float noise(V p){
    int x=int(std::floor(p.x)),y=int(std::floor(p.y)),z=int(std::floor(p.z));
    float a=p.x-x,b=p.y-y,c=p.z-z;
    a=a*a*(3-2*a);b=b*b*(3-2*b);c=c*c*(3-2*c);
    return mix(mix(mix(lattice(x,y,z),lattice(x+1,y,z),a),mix(lattice(x,y+1,z),lattice(x+1,y+1,z),a),b),
               mix(mix(lattice(x,y,z+1),lattice(x+1,y,z+1),a),mix(lattice(x,y+1,z+1),lattice(x+1,y+1,z+1),a),b),c);
}
V hemisphere(V n,uint32_t& rng){
    float u=rand01(rng),phi=2*PI*rand01(rng);
    V tangent=normal(cross(std::abs(n.y)<.95f?V{0,1,0}:V{1,0,0},n)),bitangent=cross(n,tangent);
    return normal(tangent*(std::sqrt(u)*std::cos(phi))+bitangent*(std::sqrt(u)*std::sin(phi))+n*std::sqrt(1-u));
}
Ray ray(V p,V d,float limit){
    return {p.x,p.y,p.z,.00015f,d.x,d.y,d.z,0.f,limit,0xffffffffu,0u,0u};
}
bool visible(Handle scene,V p,V d,float dist){
    Ray r=ray(p,d,std::max(.0005f,dist-.001f));
    rtcOccluded1(scene,&r,nullptr);
    return r.tfar>=0;
}
bool trace(Handle scene,V p,V d,RayHit& rh){
    rh={};rh.ray=ray(p,d,100.f);
    rh.hit.geom=rh.hit.prim=0xffffffffu;
    rtcIntersect1(scene,&rh,nullptr);
    return rh.hit.geom!=0xffffffffu;
}

struct Material { V base, emission; float metallic,roughness,wear; };
struct Light { V p,color; float power,radius,range; };
struct Context {
    Handle scene;
    const float* normals;
    const uint32_t* triangles;
    const uint32_t* mats;
    const float* material_data;
    const float* light_data;
    int lights;
    const float* environment;
};
V shade(const Context& c, const RayHit& h, V origin,V direction,uint32_t& rng,int aosamples){
    // The source GLB normals are interpolated rather than replacing them.
    const uint32_t* idx=c.triangles+3*h.hit.prim;
    V n=normal(load(c.normals+3*idx[0])*(1-h.hit.u-h.hit.v)+
               load(c.normals+3*idx[1])*h.hit.u+load(c.normals+3*idx[2])*h.hit.v);
    V ng=normal({h.hit.nx,h.hit.ny,h.hit.nz});
    if(dot(n,-direction)<0)n=-n;
    if(dot(ng,-direction)<0)ng=-ng;
    if(dot(n,ng)<0)n=ng;
    V p=origin+direction*h.ray.tfar, safe=p+ng*.0018f;
    const float* m=c.material_data+9*c.mats[h.hit.prim];
    V base=load(m), emission=load(m+3);
    float metallic=m[6],roughness=m[7],wear=m[8];
    bool entrancePaint=wear>1.1f && wear<1.9f;
    bool walkPlate=wear>=1.9f && wear<2.5f;
    bool peeledSkin=wear>=2.5f && wear<3.f;
    bool radialPaint=wear>=3.f && wear<3.4f;
    bool radialSteel=wear>=3.4f;
    wear=std::min(wear,1.f);
    // Deterministic world-space paint wear: broad mottling plus localized
    // fine oxidation/grain; no image projection or new geometry.
    float mottled=.54f*noise(p*2.2f)+.30f*noise(p*9.7f)+.16f*noise(p*47.f);
    float abrasion=noise({p.x*22.f,p.y*4.6f,p.z*37.f});
    float stain=noise(p*1.43f+V{7.8f,2.1f,12.5f});
    float worn=std::pow(sat((.46f-mottled)*3.8f),1.6f)*wear;
    float patches=std::pow(sat((.44f-stain)*3.2f),1.7f)*wear;
    float scratch=std::pow(sat((abrasion-.73f)*4.f),2.f)*wear;
    base=base*(1.f+wear*(mottled-.48f)*.72f-patches*.28f);
    V oxide{.105f,.080f,.065f};
    base=mix(base,oxide,worn*.39f);
    base=mix(base,V{.22f,.235f,.23f},scratch*.08f);
    roughness=std::clamp(roughness+wear*(mottled-.42f)*.48f+wear*(abrasion-.5f)*.16f+patches*.18f,.16f,.95f);
    // Local material profiles retain native panel geometry and base color.
    // Chip clusters expose metal on ochre armor, rather than repainting
    // whole alternate plates. The steel walkway wears in longitudinal lanes.
    if(entrancePaint){
        float cluster=noise(p*3.8f+V{3.2f,11.7f,.8f});
        float patchmask=sat((cluster-.34f)*2.8f);
        float chipfield=.48f*noise(p*46.f+V{12.8f,4.9f,1.4f})+
                        .52f*noise(p*21.f+V{2.2f,7.4f,13.6f});
        float chip=sat((chipfield-(.77f-.25f*patchmask))*23.f)*patchmask;
        float largerFlake=sat((noise(p*12.f+V{6.4f,2.7f,8.9f})-.79f)*12.f)*patchmask;
        chip=std::max(chip,largerFlake*.92f);
        float edgeRust=sat((noise(p*13.5f)-.67f)*3.0f)*(1-chip);
        V bare{.36f,.39f,.40f};
        base=mix(base,bare,chip*.90f);
        base=mix(base,V{.21f,.10f,.045f},edgeRust*.24f);
        metallic=mix(metallic,.72f,chip);
        roughness=mix(roughness,.48f,chip);
    }
    if(walkPlate){
        float stride=noise(V{p.x*32.f,p.y*14.f,p.z*4.2f});
        float stains=noise(V{p.x*8.5f,p.y*11.f,p.z*2.9f});
        float lane=std::exp(-std::pow((std::abs(p.x)-.23f)/.19f,2.f));
        float abrasion2=sat((stride-.55f)*2.5f)*lane;
        // Coarse, directional traffic burnish over local dark deposit;
        // narrower longitudinal scrape lines appear only in damaged patches.
        float coarse=noise(p*6.2f+V{5.1f,12.8f,2.7f});
        float flecks=noise(V{p.x*112.f,p.y*28.f,p.z*13.f});
        float wearGroup=sat((coarse-.44f)*3.5f);
        // Break the regular rake-like scratches into isolated worn islands.
        float localScrape=sat((noise(p*9.3f+V{3.7f,9.1f,5.5f})-.48f)*2.8f);
        float streak=sat((flecks-.79f)*7.f)*wearGroup*lane*localScrape;
        float tileY=(-p.z)-.49f*std::floor((-p.z)/.49f);
        float crossEdge=1.f-sat((std::min(tileY,.49f-tileY)-.012f)*22.f);
        float sideEdge=1.f-sat((.267f-std::abs(std::abs(p.x)-.274f))*24.f);
        float exposed=sat((std::max(crossEdge,sideEdge)*(.35f+.65f*noise(p*39.f))-.37f)*2.0f);
        float deposit=sat((.53f-noise(p*5.8f+V{12,7,3}))*3.7f)*(1-.6f*lane);
        base=base*(.78f+.32f*stains-.18f*deposit);
        base=mix(base,V{.35f,.36f,.335f},abrasion2*.34f);
        base=mix(base,V{.44f,.45f,.43f},std::max(streak*.31f,exposed*(.22f+.20f*wearGroup)));
        base=mix(base,V{.104f,.073f,.045f},deposit*.24f);
        roughness=std::clamp(roughness+(.5f-stains)*.27f-abrasion2*.20f-streak*.21f+.17f*deposit,.24f,.87f);
    }
    // Damaged pale panel profile: larger clustered torn paint patches,
    // elongated oxide traces down the hanging skin, and small exposed metal
    // grains. Distinct from the small ochre entrance-band chipping.
    if(peeledSkin){
        float cluster=noise(p*4.8f+V{8.1f,2.7f,13.2f});
        float mask=sat((cluster-.30f)*2.6f);
        float streaks=noise(V{p.x*15.5f+4.2f,p.y*3.8f,p.z*13.2f});
        float rust=sat((streaks-(.68f-.24f*mask))*6.0f)*mask;
        // Fracture edges and joints retain slightly darker, elongated
        // oxide traces instead of a uniform artificial noise overlay.
        float edge=std::max(std::max(sat((1.13f-p.y)*4.f),sat((p.y-1.78f)*3.2f)),
                            std::max(sat((.58f-p.x)*4.f),sat((p.x-1.72f)*4.f)));
        float edgeStain=edge*sat((noise(p*19.f+V{4,8,1})-.38f)*4.f);
        float seamLeft=std::abs(p.x-(.65f+.45f*(1.81f-p.y)));
        float seamRight=std::abs(p.x-(1.22f+.55f*(1.93f-p.y)));
        float seamCross=std::abs(p.y-(1.30f+.060f*sat((p.x-.52f)/1.3f)));
        float joint=std::max(std::max(sat((.055f-seamLeft)*18.f),sat((.055f-seamRight)*18.f)),
                             sat((.045f-seamCross)*22.f));
        float jointStain=joint*sat((noise(p*26.f+V{2,12,5})-.36f)*3.f);
        rust=std::max(rust,std::max(edgeStain*.85f,jointStain*.72f));
        float broad=noise(p*10.5f+V{4.1f,5.7f,1.9f});
        float fine=noise(p*41.5f+V{12.1f,1.7f,8.5f});
        float chip=sat((.67f*broad+.33f*fine-(.72f-.19f*mask))*18.f)*mask;
        float scorch=sat((noise(p*6.5f+V{2.9f,3.3f,6.6f})-.73f)*8.f);
        base=mix(base,V{.083f,.038f,.014f},rust*.87f);
        base=mix(base,V{.10f,.11f,.105f},chip*.82f);
        base=mix(base,V{.095f,.056f,.027f},scorch*.48f);
        metallic=mix(metallic,.70f,chip);
        roughness=std::clamp(roughness+.16f*rust-.12f*chip,.36f,.88f);
    }
    // Radial assembly weathering follows coherent localized coating failure
    // and frame abrasion, with a fine secondary scale, not alternating panel
    // colors or identical scratches. World-space fields follow each native
    // surface independently; nothing is projected from the target image.
    if(radialPaint || radialSteel){
        const float r=std::max(.1f,std::sqrt(p.x*p.x+p.y*p.y));
        V radial{p.x/r,p.y/r,0};
        float facing=std::abs(dot(n,radial));
        float cluster=noise(p*3.45f+V{9.3f,2.7f,14.5f});
        float activity=sat((cluster-.37f)*3.0f);
        V q=p+V{noise(p*10.1f+V{3,5,8})-.5f,
                noise(p*10.1f+V{7,3,1})-.5f,
                noise(p*8.5f+V{2,11,5})-.5f}*.036f;
        float shapes=.65f*noise(q*23.0f+V{9,2,14})+
                     .35f*noise(q*58.0f+V{3,12,5});
        float broad=noise(q*11.5f+V{5.2f,3.9f,16.2f});
        float threshold=.79f-.18f*activity-.035f*(1-facing);
        float chip=sat((shapes-threshold)*18.f)*activity;
        float flake=sat((broad-(.86f-.12f*activity))*15.f)*activity;
        chip=std::max(chip,flake*.87f);
        float rim=std::max(0.f,sat((shapes-threshold+.055f)*12.f)-chip)*activity;
        float grain=noise(q*115.f);
        float oxidePatch=sat((.48f-noise(q*5.9f+V{7,9,12}))*3.6f)*activity;
        if(radialPaint){
            // Distinct discoloured coating, clustered jagged exposed steel
            // and narrow dark oxide at exposed flake boundaries.
            base=base*(.82f+.25f*noise(q*7.7f)-.20f*oxidePatch);
            base=mix(base,V{.038f,.042f,.038f}*(.72f+.56f*grain),chip*.92f);
            base=mix(base,V{.082f,.048f,.026f},rim*.63f+oxidePatch*.25f);
            metallic=mix(metallic,.83f,chip);
            roughness=std::clamp(roughness+.13f*oxidePatch-.17f*chip+.14f*rim,.29f,.91f);
        }else{
            // Worn edges expose leveled gray steel. Oxide stays localized
            // and muted; adjacent dark frames do not become rusty orange.
            float directionField=noise(V{q.x*20.f,q.y*33.f,q.z*5.3f});
            float streak=sat((directionField-.68f)*6.f)*activity;
            float exposed=sat(std::max(chip,streak*.45f)*(1.f-.40f*facing));
            base=base*(.81f+.35f*broad-.18f*oxidePatch);
            base=mix(base,V{.19f,.20f,.18f}*(.8f+.35f*grain),exposed*.68f);
            base=mix(base,V{.096f,.063f,.035f},oxidePatch*.48f+rim*.29f);
            roughness=std::clamp(roughness+.22f*oxidePatch-.12f*exposed,.24f,.89f);
        }
    }
    float ao=0;
    for(int k=0;k<aosamples;k++){
        V d=hemisphere(n,rng);
        // True occlusion of nearby surfaces, no screen-space depth approximation.
        ao+=visible(c.scene,safe,d,.65f)?1.f:0.f;
    }
    ao= aosamples ? ao/aosamples : 1.f;
    float aomix=.18f+.82f*ao;
    // Layered, gravity-independent service grime: dark deposit on radial
    // tunnel structure, clustered oxidation and fine surface roughness.
    // Distinguish bare structural metal from luminous fixtures and painted
    // hero armor; avoid applying a single noise overlay to every material.
    if(!entrancePaint && !walkPlate && !peeledSkin && !radialPaint && !radialSteel && wear>.5f && len(emission)<.001f){
        float radial=std::sqrt(p.x*p.x+p.y*p.y);
        float region=sat((radial-1.45f)*1.35f);
        float warped=noise(p*2.8f+V{noise(p*5.4f)*1.7f,0,1.4f});
        float deposit=sat((.57f-warped)*4.3f)*region;
        float fine=noise(V{p.x*54.f,p.y*61.f,p.z*22.f});
        float oxid=sat((noise(p*13.8f+V{7,11,3})-.61f)*4.f)*deposit;
        base=base*(1-.34f*deposit-.10f*(1-fine)*region);
        base=mix(base,V{.100f,.066f,.032f},oxid*.40f);
        roughness=std::clamp(roughness+.18f*deposit-.09f*fine,.22f,.94f);
    }
    const float* env=c.environment;
    V ambient=load(env)*base*(.82f-.35f*metallic)*aomix;
    // Low-energy reflected interior fill; slightly warm floor and cool roof.
    V result=ambient+base*V{.065f,.053f,.035f}*(.35f+.65f*sat(-n.y))*aomix;
    V view=-direction;
    float ndv=std::max(.035f,dot(n,view));
    V f0=mix(V{.04f,.04f,.04f},base,metallic);
    for(int i=0;i<c.lights;i++){
        const float* l=c.light_data+9*i;
        V lp=load(l),lc=load(l+3);
        float power=l[6],radius=l[7],range=l[8];
        V delta=lp-p;
        float dist2=dot(delta,delta);
        if(dist2>range*range)continue;
        // Soft shadow: spherical area emitter sampling around each real fixture.
        float z=2*rand01(rng)-1,phi=2*PI*rand01(rng),r=std::sqrt(std::max(0.f,1-z*z));
        lp+=V{r*std::cos(phi),z,r*std::sin(phi)}*radius;
        delta=lp-p;float dl=len(delta);V ldir=delta/std::max(dl,.01f);
        float ndl=dot(n,ldir);
        if(ndl<=0 || !visible(c.scene,safe,ldir,dl))continue;
        V halfway=normal(view+ldir);
        float ndh=std::max(.001f,dot(n,halfway)),vdh=sat(dot(view,halfway));
        float alpha=roughness*roughness,alpha2=alpha*alpha;
        float dd=ndh*ndh*(alpha2-1)+1;
        float D=alpha2/(PI*dd*dd+.00001f);
        float k=(roughness+1)*(roughness+1)*.125f;
        float G=(ndl/(ndl*(1-k)+k))*(ndv/(ndv*(1-k)+k));
        V F=f0+(V{1,1,1}-f0)*std::pow(1-vdh,5.f);
        V spec=F*(D*G/(4*ndl*ndv+.0001f));
        V diffuse=base*(V{1,1,1}-F)*((1-metallic)/PI);
        // Finite emitter radius avoids point-source singularities.
        float fall=power/(dl*dl+radius*radius+.025f);
        float edge=sat((range-dl)/std::max(.25f,.15f*range));
        result+=(diffuse+spec)*lc*(fall*ndl*edge);
    }
    return result+emission*2.0f;
}

// A bounded artistic dust-scattering preview in the existing tunnel.
// Integrate optical depth along the actual visible ray; stop at mesh hits.
// Only two far-service filling sources contribute, with true shadow rays.
// The medium never creates or changes native geometry or exterior space.
V atmosphere(const Context& c,V eye,V dir,float distance,V surface){
    const float* e=c.environment;
    float density=e[3];
    if(density<=0 || distance<=0)return surface;
    float transmission=1.f;
    V scatter;
    const int steps=12;
    float ds=distance/steps;
    for(int i=0;i<steps;i++){
        V p=eye+dir*((i+.5f)*ds);
        float depth=-p.z;
        float radius=std::sqrt(p.x*p.x+p.y*p.y);
        // Fade in beyond entrance and fade out at the end of the service bay.
        float volume=sat((depth-1.7f)/3.f)*sat((15.0f-depth)/2.5f)*sat((2.45f-radius)*2.0f);
        float extinction=density*volume*(.75f+.25f*noise(p*1.8f));
        float loss=1-std::exp(-extinction*ds);
        if(loss<.00001f)continue;
        V illumination=load(e+4);
        for(int j=0;j<2;j++){
            const float* l=e+7+j*7;
            V delta=load(l)-p;
            float d=len(delta);
            if(d>4.0f || d<.001f)continue;
            V ld=delta/d;
            if(visible(c.scene,p,ld,d)){
                float phase=.5f+.5f*sat(dot(dir,ld));
                illumination+=load(l+3)*(l[6]*phase/(.4f+d*d));
            }
        }
        scatter+=illumination*(transmission*loss);
        transmission*=1-loss;
    }
    return surface*transmission+scatter;
}

// Distant decorative planet, evaluated only on primary rays missing every
// Sculta triangle. Analytic spherical limb; no image plate or texture file.
float terrain_fbm(V p){
    float sum=0, amplitude=.52f;
    for(int k=0;k<5;k++){sum+=amplitude*noise(p);p=p*2.07f+V{4.7f,9.1f,2.3f};amplitude*=.48f;}
    return sum;
}
V earth_backdrop(V dir){
    const V space{.003f,.005f,.010f};
    const V center=normal(V{-1.65f,-1.46f,-1.f});
    const float radius=.65f, r2=radius*radius;
    float projected=dot(dir,center), d2=1.f-projected*projected;
    if(projected<=0)return space;
    // Extended atmospheric rim on rays grazing the globe.
    if(d2>=r2){
        float rim=std::exp(-(std::sqrt(std::max(0.f,d2))-radius)*330.f);
        return space+V{.015f,.10f,.43f}*rim;
    }
    V n=normal(dir*(projected-std::sqrt(r2-d2))-center);
    float facing=sat(dot(n,-dir));
    V p=n*7.2f+V{4.1f,1.9f,12.8f};
    float land=sat((terrain_fbm(p)-.54f)*13.f);
    float fine=terrain_fbm(p*4.1f);
    V surface=mix(V{.008f,.057f,.15f}*(.7f+fine*.65f),
                  V{.13f,.17f,.12f}*(.55f+fine*.85f),land);
    // Broad atmospheric weather bands warped across the spherical surface;
    // finer curls and intermittent cloud gaps share that coherent flow.
    V q=n*13.f+V{3.2f,7.6f,14.1f};
    V warp{terrain_fbm(q*.53f),terrain_fbm(q*.57f+V{2,4,6}),terrain_fbm(q*.51f+V{9,1,3})};
    q=q+warp*3.5f;
    float flow=terrain_fbm(V{q.x*1.8f,q.y*3.6f,q.z*.85f});
    float broad=terrain_fbm(q*.48f);
    float clouds=sat((flow*.68f+broad*.32f-.43f)*4.9f);
    float cloudDetail=terrain_fbm(q*4.f);
    surface=mix(surface,V{.68f,.76f,.82f}*(.64f+.5f*cloudDetail),clouds*.88f);
    float daylight=.60f+.40f*sat(dot(n,normal(V{-1,.7f,1})));
    V color=surface*daylight;
    float rim=std::pow(1.f-facing,3.f);
    color=mix(color,V{.045f,.23f,.62f},rim*.82f);
    return color;
}

static int render_impl(
    const float* vertices,const float* normals,int nverts,
    const uint32_t* indices,const uint32_t* matids,int ntris,
    const float* materials,const float* lights,int nlights,
    const float* camera,const float* environment,int width,int height,int spp,int aosamples,
    float* output, bool earth) {
    Handle device=rtcNewDevice(nullptr);if(!device)return 1;
    Handle scene=rtcNewScene(device);
    Handle geom=rtcNewGeometry(device,0u); // RTC_GEOMETRY_TYPE_TRIANGLE
    // Public Embree formats: UINT3=0x5003, FLOAT3=0x9003.
    void*v=rtcSetNewGeometryBuffer(geom,1,0,0x9003u,3*sizeof(float),nverts);
    void*t=rtcSetNewGeometryBuffer(geom,0,0,0x5003u,3*sizeof(uint32_t),ntris);
    if(!v||!t||rtcGetDeviceError(device)!=0){rtcReleaseGeometry(geom);rtcReleaseScene(scene);rtcReleaseDevice(device);return 2;}
    std::memcpy(v,vertices,3*sizeof(float)*nverts);
    std::memcpy(t,indices,3*sizeof(uint32_t)*ntris);
    rtcCommitGeometry(geom);rtcAttachGeometry(scene,geom);rtcReleaseGeometry(geom);
    rtcCommitScene(scene);
    if(rtcGetDeviceError(device)!=0){rtcReleaseScene(scene);rtcReleaseDevice(device);return 3;}
    Context c{scene,normals,indices,matids,materials,lights,nlights,environment};
    V eye=load(camera),target=load(camera+3),up=load(camera+6);
    V forward=normal(target-eye),right=normal(cross(forward,up)),vertical=cross(right,forward);
    float halfH=std::tan(camera[9]*PI/360.f),halfW=halfH*width/height;
    int ns=std::max(1,spp);
    #pragma omp parallel for schedule(dynamic,4)
    for(int y=0;y<height;y++){
        for(int x=0;x<width;x++){
            uint32_t rng=hash(uint32_t(y*width+x)+0x1cc8a9f1u);
            V accum;
            for(int j=0;j<ns;j++){
                float u=(2.f*(x+rand01(rng))/width-1)*halfW;
                float w=(1.f-2.f*(y+rand01(rng))/height)*halfH;
                V dir=normal(forward+right*u+vertical*w);
                RayHit rh;
                if(trace(scene,eye,dir,rh))accum+=atmosphere(c,eye,dir,rh.ray.tfar,shade(c,rh,eye,dir,rng,aosamples));
                else accum+=earth?earth_backdrop(dir):V{.003f,.005f,.010f}; // unlit space, not a bright studio backdrop
            }
            accum=accum/float(ns);
            float* dest=output+3*(y*width+x);
            dest[0]=accum.x;dest[1]=accum.y;dest[2]=accum.z;
        }
    }
    rtcReleaseScene(scene);rtcReleaseDevice(device);return 0;
}


// Retain original ABI/behavior for all native inspection callers.
#define RENDER_PARAMS const float* vertices,const float* normals,int nverts, \
    const uint32_t* indices,const uint32_t* matids,int ntris, \
    const float* materials,const float* lights,int nlights, \
    const float* camera,const float* environment,int width,int height,int spp,int aosamples,float* output
#define RENDER_ARGS vertices,normals,nverts,indices,matids,ntris,materials,lights,nlights,camera,environment,width,height,spp,aosamples,output
extern "C" int render_reference02(RENDER_PARAMS) {return render_impl(RENDER_ARGS,false);}
extern "C" int render_reference02_with_earth(RENDER_PARAMS) {return render_impl(RENDER_ARGS,true);}
#undef RENDER_PARAMS
#undef RENDER_ARGS
