using System;
using System.Collections.Generic;

namespace DeepOrbitValidation
{
    [Serializable]
    public class ManifestAsset
    {
        public string name;
        public string source_path;
        public string project_asset_path;
        public long bytes;
        public string sha256;
        public float gltf_size_x;
        public float gltf_size_y;
        public float gltf_size_z;
        public int gltf_nodes;
        public int gltf_scene_roots;
        public int gltf_mesh_nodes;
        public int gltf_mesh_definitions;
        public int gltf_primitives;
        public int gltf_materials;
    }

    [Serializable]
    public class ManifestFile
    {
        public ManifestAsset[] assets;
    }

    [Serializable]
    public class MeshWindingValidation
    {
        public string mesh_name;
        public int instance_count;
        public int submeshes;
        public int triangles;
        public float total_triangle_area;
        public float area_weighted_mean_dot;
        public float positive_area_ratio;
        public float negative_area_ratio;
        public float indeterminate_area_ratio;
        public string classification;
    }

    [Serializable]
    public class AssetValidation
    {
        public string name;
        public string source_path;
        public string project_asset_path;
        public bool copy_success;
        public bool sha256_match;
        public long bytes_expected;
        public long bytes_copied;
        public bool import_success;
        public string import_error = "";
        public float expected_size_x;
        public float expected_size_y;
        public float expected_size_z;
        public float measured_size_x;
        public float measured_size_y;
        public float measured_size_z;
        public float size_delta_x;
        public float size_delta_y;
        public float size_delta_z;
        public string axis_size_check = "not run";
        public string bounds_contributors = "";
        public int gltf_nodes;
        public int gltf_scene_roots;
        public int gltf_mesh_nodes;
        public int gltf_mesh_definitions;
        public int gltf_primitives;
        public int gltf_materials;
        public int unity_transforms;
        public int unity_mesh_renderers;
        public int unity_mesh_filters;
        public int unity_unique_meshes;
        public int unity_submeshes_total;
        public int unity_material_slots_total;
        public int unity_unique_materials;
        public int missing_material_slots;
        public int missing_shaders;
        public int submesh_material_slot_mismatches;
        public int missing_scripts;
        public int positioned_child_nodes;
        public int empty_group_nodes;
        public float winding_normal_mean_dot;
        public float winding_normal_positive_ratio;
        public float winding_normal_negative_area_ratio;
        public float radial_normal_positive_ratio;
        public int winding_consistent_mesh_count;
        public int winding_mixed_mesh_count;
        public int winding_inverted_mesh_count;
        public string mesh_readability_note = "";
        public List<MeshWindingValidation> winding_meshes = new List<MeshWindingValidation>();
        public string pivot_summary = "";
        public List<string> material_names = new List<string>();
        public List<string> shader_names = new List<string>();
        public List<string> pivot_examples = new List<string>();
        public string hierarchy_file = "";
    }

    [Serializable]
    public class MeasurementRecord
    {
        public string scene;
        public string name;
        public string value;
        public string units = "";
        public string details = "";
    }

    [Serializable]
    public class ArticulationRecord
    {
        public string scene;
        public string mechanism;
        public string node;
        public string test;
        public string result;
        public string evidence = "";
    }

    [Serializable]
    public class ShotRecord
    {
        public string scene;
        public string name;
        public string path;
        public string camera_position;
        public string camera_target;
        public string note = "";
    }

    [Serializable]
    public class SceneRecord
    {
        public string name;
        public string status;
        public string scene_asset_path = "";
        public string note = "";
    }

    [Serializable]
    public class ValidationReport
    {
        public string generated_utc;
        public string unity_version;
        public string project_path;
        public string color_space;
        public string render_pipeline;
        public string quality_level;
        public string gltfast_package_version = "not found";
        public string urp_package_version = "not found";
        public string validation_asset_count;
        public List<string> notes = new List<string>();
        public List<AssetValidation> assets = new List<AssetValidation>();
        public List<SceneRecord> scenes = new List<SceneRecord>();
        public List<ShotRecord> shots = new List<ShotRecord>();
        public List<MeasurementRecord> measurements = new List<MeasurementRecord>();
        public List<ArticulationRecord> articulation = new List<ArticulationRecord>();
    }
}
