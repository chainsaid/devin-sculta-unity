# Scene 06 review 003 — 第三阶段无缝手臂与低调湿地板收敛（Pass 8–9）

- 日期：2026-12-26（分支 `modeling/scene-06-cryo-archive`，基于检查点 `ce6a8cb`）
- 视觉目标：`references/06-Cryogenic-Archive.png`
- 本阶段修改的权威源码：
  - `assets/sculta/eva_flashlight_arm_proxy.sculta`
  - `tools/unity-validation/Editor/ReferenceSixSameAngleShot.cs`
- 明确未修改：`create_project.sh`、`ValidationRunner.cs`、`production/continuation.md`、原有 33 个 `.sculta` 资产，以及 `build/unity-validation/DeepOrbitValidation/` 下的任何生成副本。
- 生成的验证产物（均在 gitignored 的 `build/` 下）：
  - `build/unity-validation/screenshots/reference06_same_angle.png`（`1600 × 900`，Pass 9 当前检查点）
  - `build/unity-validation/screenshots/reference06_pod_closeup.png`
  - `build/unity-validation/screenshots/reference06_flashlight_hand_closeup.png`
  - `build/unity-validation/screenshots/reference06_overview_elevated.png`
  - `build/unity-validation/screenshots/pass7_backup.png`、`pass8_backup.png`（迭代对比基准）
  - `build/unity-validation/logs/unity-reference06-same-angle.log`

## 一、Sculta 源码改动与严格校验

运行全量严格校验：

```bash
tools/validate_sculta_assets.sh
```

结果：全部 **39** 个 `.sculta` 主文件以 `exit 0` 通过，严格输出保持 `WT=ok`、`NM=0`；未使用 Blender 或任何外部建模工具。

`eva_flashlight_arm_proxy.glb` 当前导出统计：`nodes=24`、`mesh_nodes=20`、`meshes=16`、`primitives=16`、`materials=9`。节点/网格数量下降是有意结果：原先多条独立布料折痕圆环被合并进单一连续袖管，消除了重叠壳体与 z-fighting 风险。

`assets/sculta/eva_flashlight_arm_proxy.sculta` 的关键变化：

- 前臂袖管由多段 `sweep` 圆环改为 **单一无缝 14 站 `loft`**，每站 28 点，半径与谐波褶皱随纵向位置连续变化；袖管轴线仍严格沿 `p(t)`，避免 Euler 漂移。
- 保留铁锈橙识别带并继续沿同一中心线扫掠，确保其与无缝袖管同轴。
- 深钴蓝腕部断开环改为更克制的哑光深藏青蓝，保留纤细 16 齿锁定凹槽。
- 修正 `thumb_tip_pad` 的变换顺序：`rot` 现在先发生于 `at=` 平移之前，拇指尖护垫回到拇指末端，不再绕原点飞入食指区域。
- 预览检查后确认袖口、腕环、手掌和手指之间没有新穿插；`PART_INTERSECTION` 仍只出现在刻意的装配接触/嵌入位置。

## 二、Unity Pass 8–9 Lookdev 改动

`tools/unity-validation/Editor/ReferenceSixSameAngleShot.cs` 本阶段重点不是增加新资产，而是把 Pass 7 已确认有效的电影化低调照明继续向参考图收敛：

- **无缝袖管材质**：新增 `BuildSleeveLoftMaterial()`，生成 `512 × 512` 斜向细折痕 + 细密织纹 albedo/normal；移除旧独立 fold ring 材质路径，避免把已经不存在的折痕环当成脏污迷彩斑块。
- **腕环材质收敛**：腕部断开环在 Unity 中覆盖为哑光深藏青蓝（metalness `0.52`、smoothness `0.44`），不再读取 Pass 7 偏亮的钴蓝金属。
- **绑带与脐带整理**：`CA-734` 内只保留右侧一条浅旧帆布织带；双 19 针插头回到绗缝垫可见区域，主脐带改成宽 U 形曲线，副脐带沿右侧短路径布置，二者不交叉、不穿入侧护垫。
- **脚印位置与尺寸**：18 步湿润赤脚轨迹提前到 `Z = 0.88 m`，单脚印放大到 `0.195 × 0.385 m`，前排脚印明确落在手电主光斑内。
- **低地寒雾重组**：前景 `Z < 2.4 m` 手电池保持清晰，`Z = 3.4–7.7 m` 布置四层低位水平冷雾和多处软边雾团，远端保留暖橙门口雾。
- **手电光束加强**：双层自定义 `DeepOrbit/VolumetricBeam` 锥壳加长、加亮，outer `3.8 m`、inner `2.9 m`；瞄点压向 `(−0.14, 0.06, 2.55)`，意图让光柱直接扫过前排湿脚印。
- **湿地板柔化**：`1024 × 1024` 地板的水膜过渡改为连续湿混凝土/金属薄膜，降低黑斑式硬边界；脚印弯月面高光略提亮，避免脚印变成纯黑贴纸。
- **右侧舱体与顶部层次恢复**：提高 flat ambient 到 `(0.036, 0.040, 0.045)`，新增 `MidRightRimFill` 与 `UpperVaultColdWash`，让右侧舱体边缘和顶棚不再完全死黑。
- **Bug 修复**：`CreateFlatStrapAlongPoints()` 的三角形绕序判断移动到顶点全部生成之后，修复 Pass 8 首次运行时的 `ArgumentOutOfRangeException`；重跑后 Unity `exit 0`。

## 三、渲染与目视检查记录

两次有效渲染均通过 `tools/unity-validation/run_reference06_same_angle.sh` 执行，最终 Pass 9 Unity `exit status: 0`。日志确认：

```text
Reference06 custom shader compiled cleanly: DeepOrbit/VolumetricBeam
Reference06 Pass 9 renders completed under build/unity-validation/screenshots
```

无 C# 编译错误、无 Shader 编译错误、无缺失材质/脚本错误。

目视检查结论（与 `references/06-Cryogenic-Archive.png` 同机位对比）：

- 改进成立：袖管不再有独立折环接缝；腕环不再过亮钴蓝；`CA-734` 舱内双插头与枪灰脐带更整洁；前排湿脚印落在手电池内；右侧舱体轮廓和顶棚管线层次恢复；地面大块黑斑水渍明显减少。
- 仍未完全收敛：画面目前比参考图更“湿亮混凝土”，而参考图是更接近黑色金属格栅+局部水膜反射；手电照亮的地面区域过大，导致参考图中那种窄而锋利的白色锥形光柱不够突出。

## 四、客观亮度统计（Rec.709 PNG luminance）

| 图像 | 分辨率 | mean | p10 | p90 | std |
|---|---:|---:|---:|---:|---:|
| `references/06-Cryogenic-Archive.png` | `1672 × 941` | `0.2106` | `0.0493` | `0.4364` | `0.1588` |
| Pass 7 `reference06_same_angle.png` | `1600 × 900` | `0.1570` | `0.0034` | `0.4490` | `0.2009` |
| Pass 8 `reference06_same_angle.png` | `1600 × 900` | `0.2075` | `0.0034` | `0.5885` | `0.2399` |
| Pass 9 `reference06_same_angle.png` | `1600 × 900` | `0.1823` | `0.0034` | `0.5030` | `0.2080` |

解释：Pass 8 的 mean 最接近参考图，但 `p90 = 0.5885` 明显过曝；Pass 9 收回到 `p90 = 0.5030`，仍高于目标 `0.4364`。`p10 = 0.0034` 继续说明 URP Forward 批量渲染缺乏多反弹 GI，深黑区域比参考图更死。

## 五、诚实剩余差距（下一步优先级）

1. **地板材料语义仍偏混凝土**：当前湿地板过亮、过连续，参考图更暗、更金属、更依赖局部水膜镜面反射；下一步应降低整体湿膜亮度，把亮度集中到门口橙色倒影和手电椭圆池。
2. **体积光柱不够窄锐**：双层锥壳仍被宽 spot 与 floor bounce 稀释；下一步应收窄 `spotAngle`/提高 inner-outer 对比，并降低 `FlashlightFloorBounce` 或改为更小范围。
3. **舱盖玻璃仍偏乳白色**：透明舱盖上的霜花边缘可读，但整体仍像半透明实心板；下一步应降低玻璃 base alpha/白霜覆盖率，只保留边缘蕨叶状霜。
4. **顶部管线太亮太完整**：参考图顶棚大部隐入黑暗，只看到少量结构和冷光；下一步应压暗顶部金属材质或降低 `UpperVaultColdWash`。
5. **前景手套/袖管材质仍有规则织纹感**：`512 × 512` 斜纹已经比迷彩斑块好，但在近景仍有重复纹理；下一步可降低法线强度和织纹对比，并加入更大尺度污渍/磨损变化。
6. **手部比例与镜头构图仍可调整**：手套、手电和袖口在画面右下占比偏大，腕环/橙带比参考图更醒目；下一步可轻微前移或下移 rig，而非继续放大材质对比。
7. **有机/柔性对象仍是验证替代**：寒雾、脚印、霜晶、脐带软管和静态手套代理均为 Unity 程序化验证替代，不是最终游戏资产；这符合本阶段 modeling-first/lookdev-validation 目标，但必须在后续报告中继续如实标注。
