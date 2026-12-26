# Scene 06 review 002 — 第二阶段电影级深度细化（Pass 6–7）

- 日期：2026-12-26（分支 `modeling/scene-06-cryo-archive`，基于检查点 `179b92c`）
- 视觉目标：`references/06-Cryogenic-Archive.png`
- 本阶段修改的权威源码（严禁修改原有 33 个 `.sculta`、`create_project.sh`、`ValidationRunner.cs` 与 `production/continuation.md`）：
  - `assets/sculta/cryo_archive_pod.sculta`
  - `assets/sculta/eva_flashlight_arm_proxy.sculta`
  - `assets/sculta/tactical_flashlight.sculta`
  - `assets/sculta/cryo_archive_bay.sculta`
  - `tools/unity-validation/Editor/ReferenceSixSameAngleShot.cs`
- 生成的验证产物（均在 gitignored 的 `build/` 下）：
  - `build/unity-validation/screenshots/reference06_same_angle.png`（`1600 × 900`，Pass 7 最终 accepted）
  - `build/unity-validation/screenshots/reference06_pod_closeup.png`
  - `build/unity-validation/screenshots/reference06_flashlight_hand_closeup.png`
  - `build/unity-validation/screenshots/reference06_overview_elevated.png`
  - `build/unity-validation/screenshots/pass5b_backup.png`（对比基准）
  - `build/unity-validation/screenshots/pass6_backup.png`（Pass 6 中间备份）
  - `build/unity-validation/logs/unity-reference06-same-angle.log`

## 一、Sculta 源码精雕与严格校验

运行全量严格校验：

```bash
tools/validate_sculta_assets.sh
```

结果：全部 **39** 个 `.sculta` 资产以 `exit 0` 通过，全部 `WT=ok`、`NM=0`；无 Blender 或外部建模依赖。

| 资产 | 严格校验 | Parts / Insts | GLB nodes / mesh nodes | Unique meshes / primitives | GLB materials | glTF-axis 尺寸 X × Y × Z (m) |
|---|---|---:|---:|---:|---:|---|
| `cryo_archive_pod` | pass (`WT=ok NM=0`) | `18 / 80` | `107 / 98` | `44 / 99` | `34` | `1.198 × 2.300 × 1.589` |
| `cryo_archive_bay` | pass (`WT=ok NM=0`) | `2 / 94` | `101 / 96` | `26 / 96` | `26` | `5.960 × 4.490 × 2.440` |
| `tactical_flashlight` | pass (`WT=ok NM=0`) | `11 / 12` | `27 / 23` | `13 / 23` | `13` | `0.078 × 0.094 × 0.241` |
| `eva_flashlight_arm_proxy` | pass (`WT=ok NM=0`) | `18 / 6` | `28 / 24` | `20 / 24` | `10` | `0.283 × 0.255 × 0.392` |

关键几何改进（已通过 `build/sculta/*.png` 768 px 四视图目视检查）：

- **`cryo_archive_pod.sculta`**：新增后上方斜切散热背箱（`crown_rear_cowling` + 3 条百叶 `crown_rear_louvers`）；`flank_id_plates` 改为贴合侧颊前斜边的齐平梯形装甲嵌板（厚度降至 `12 mm`）；收窄 `crown_beacon_lens` 与 `crown_side_leds` 并转向冷冰白蓝色调；缩小脚部 `foot_status_leds` 并强化两侧暖橙角灯 `foot_amber_pips`；收柔 `interior_bolsters` 倒角（`0.042`, `segs=3`）并略收窄 `headrest_pillow`（`r=0.076`, `l=0.26`）。
- **`eva_flashlight_arm_proxy.sculta`**：将生硬的等距圆环改为 4 条谐波起伏布料折痕环（`fold_profile`），保留前移后的铁锈橙色袖带（`t = 0.56..0.69`）；深钴蓝腕环收薄壁厚并细化为 **16 齿**纤薄阳极氧化金属凹槽锁环；指尖与拇指护片由圆球改为扁平倒角石墨包裹片，微调指距留出黄标可视缝隙。
- **`tactical_flashlight.sculta`**：`emitter_lens` 前移至 `y = -0.114` 并扩大发光面半径至 `0.0315`；`caution_plate` 移至面向相机清晰可见的外上侧（`at=(0.022, -0.022, 0.012)`）。
- **`cryo_archive_bay.sculta`**：增加 2 根顶部斜交叉支管与 4 个管卡环以丰富暗部穹顶剪影，严格维持 `2.44 m` 拼接间距。

## 二、Unity Lookdev 与自定义 Shader 升级（`ReferenceSixSameAngleShot.cs`）

- **自定义 URP Fresnel 柔边体积光束 Shader**：运行时向一次性验证工程写入 `Assets/ValidationContent/Shaders/DeepOrbitVolumetricBeam.shader`（SRP Batcher 兼容 `CBUFFER`、`Blend One One`、`ZWrite Off`、`Cull Off`），结合 `pow(abs(dot(N, V)), _EdgePower)` 边缘羽化、轴向衰减与尘雾噪声贴图。挂载双层锥壳（`beam_outer_scatter` + `beam_inner_core`）并在灯杯口添加一颗精致高斯发光光晕 Sprite，彻底消除纸扇条纹。
- **去“荧光青灯箱化”与色彩收敛**：仅保留 Bay 1 与 Bay 3 左侧 2 处极微弱暗冷白顶灯（emissive `0.36–0.52`），其余顶灯设为断电暗格栅（`0.02`）；舱顶灯条收敛为冷冰白淡蓝（`CA-739`、`CA-747` 模拟断电熄灭）；门侧绿灯收紧至 `range = 1.4 m`、`intensity = 0.95`；工业漆面与金属材质贴图（`CreateGrimeAlbedoTexture`）新增垂向冷凝水锈迹（rust drips）。
- **连绵覆霜舱口、分形冰花玻璃与零穿模脐带**：`CA-734` 的 `tray_gasket` 与 `rim_flange` 替换为高覆霜 PBR 材质，并面积加权密铺 **460** 颗细碎霜簇；透明舱盖采用多八度蕨叶分形雪白霜环掩码（无蓝斑），沿前弧与两侧悬挂 **140** 根粗细渐变的半透明尖锐冰柱 + **190** 颗霜簇；内胆新增 2 条灰旧帆布织带安全带，调整两条黑色脐带软管与两枚 19 针插头路径至靠背中心区域，避免穿模右侧护垫；补一盏冷侧微光轻扫 `CA-735` 黄色斜切识别带。
- **`1024 × 1024` 细粒湿润地板与弯月面法线赤脚印**：大幅提高地板纹理频率与微粒凹凸感，消除大块灰白云斑；赤脚印新增专属线性弯月面法线贴图 `_BumpMap` 与 `_MetallicGlossMap`（18 步交替轨迹，起始 `z = 1.25 m`），前几只大尺寸湿脚印完整落入明亮手电光斑中心。
- **延长暖橙走廊纵深**：将尽头复用 `airlock_corridor_module` 从 6 节延长至 **8 节**，隐藏尽头门干扰纵深的手轮，布置 3 段渐层暖金橙光与门口暖雾；中景补充 7 团软边贴地寒雾。

## 三、Pass 6 → Pass 7 目视迭代记录

两次渲染均 `exit 0`，自定义 `DeepOrbit/VolumetricBeam` Shader 日志确认编译支持且零 C# / Shader 错误：

1. **Pass 6**（`32s`）：成功验证自定义 Fresnel 体积光束、去顶棚灯箱、8 节暖橙走廊、1024px 细粒湿地板、140 根锐利冰柱与零穿模脐带。目视审查发现 6 项可进一步收敛的瑕疵：`frostRimPbrMat` 反差过大近看像黑白迷彩花纹；闭舱 `CA-735`/`CA-736` 玻璃冰花过厚发白；手电光柱向前延伸偏短；两条内胆织带偏黑偏硬；中景脚印边缘弯月面法线高光略显银白线描感；`p90 = 0.4855` 略高于参考图。
2. **Pass 7**（`20s`，本阶段最终 accepted）：将 `frostRimPbrMat` 基底色提亮至 `(0.62, 0.66, 0.70)` 并细化高频冰晶与法线强度（`0.55`），消除迷彩感；压薄闭舱玻璃冰花（`borderBand = 0.07`, `alpha ≤ 0.38`）恢复暗冷通透感；强化并拉长双层体积光束（`outer intensity = 0.82, axialPower = 1.10`; `inner intensity = 1.45, axialPower = 1.28`），略收灯口光晕（`0.19 m`, `1.10`）；织带改为浅灰旧帆布色 `(0.46, 0.44, 0.40)`；压柔脚印 `meniscusTint` 至 `(0.11, 0.13, 0.16)`、`BumpScale = 0.55` 并前移起点至 `z = 1.25 m`；回调 `postExposure` 从 `0.44` 至 `0.36`。

## 四、Rec.709 亮度客观对比

| 图像 | 分辨率 | Mean | p10 | p90 | Std dev |
|---|---:|---:|---:|---:|---:|
| `references/06-Cryogenic-Archive.png` | `1672 × 941` | `0.2106` | `0.0493` | `0.4364` | `0.1588` |
| Pass 5b（上一检查点） | `1600 × 900` | `0.1493` | `0.0037` | `0.4354` | `0.1840` |
| Pass 6 | `1600 × 900` | `0.1688` | `0.0034` | `0.4855` | `0.2100` |
| Pass 7（本阶段最终） | `1600 × 900` | `0.1570` | `0.0034` | `0.4490` | `0.2009` |

`mean` 较 Pass 5b 提升且 `p90` 稳定收敛在参考图高光区间（`0.4490` vs `0.4364`）；`p10` 仍偏暗，反映 Unity URP Forward 缺少多反弹全局光照（GI）与真实环境体散射。

## 五、诚实残余差距

- **体积光束对比参考图仍略显轻柔**：虽然已通过自定义 Fresnel Shader 消除条纹并明显延展，但与参考图高浓度寒雾中锐利厚重的白色探照光锥仍有差距（需真实光线步进体积雾 / participating media）。
- **地板与脚印物理位移**：湿地板与脚印均具备 `1024px` 高频法线与弯月面法线贴图，但仍无视差/顶点位移与屏幕空间反射（SSR），近距离大角度掠视仍可见平面本质。
- **霜簇与冰花有机造型**：边缘霜簇仍基于细碎抖动多面体散点而非真实透光晶体网格或毛茸茸的树枝状白霜卡片；内部黑脐带与外部波纹冷却软管仍为静态程序化管道。
- **手部骨骼与布料变形**：`eva_flashlight_arm_proxy` 虽升级了 16 齿纤薄锁环、起伏褶皱与扁平石墨护片，但仍是静态硬表面代理，未接骨骼绑定与蒙皮褶皱。
- **环境反射与暗部填充**：缺少烘焙/实时多反弹 GI 与平面镜面反射（目前由单颗 `256` Realtime `ReflectionProbe` 承担橙光拉丝），导致右侧暗部休眠舱与大厅死角显著暗于参考图。
- **暂未提交 Git**：按用户要求，本阶段改动保留在工作区供审阅，待用户明确确认后再执行 `git commit` 与推送。
