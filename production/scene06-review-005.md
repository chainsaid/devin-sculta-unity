# Scene 06 review 005 — 共享 EVA 右手只读接入与手电握持替换

- 日期：2026-12-26（分支 `modeling/scene-06-cryo-archive`，基于检查点 `22993d4`）
- 视觉目标：`references/06-Cryogenic-Archive.png`
- 本阶段修改的权威源码：
  - `tools/unity-validation/Editor/ReferenceSixSameAngleShot.cs`
  - `tools/unity-validation/run_reference06_same_angle.sh`
- 明确未修改：
  - 共享 EVA 手部 `.sculta` 母版、手指姿势、网格、材质代码或共享 Editor 实现；
  - 其他场景/分支文件、`create_project.sh`、`ValidationRunner.cs`；
  - `assets/sculta/eva_flashlight_arm_proxy.sculta` 母版；
  - `build/unity-validation/DeepOrbitValidation/` 下的任何生成副本。
- 生成的验证产物（均在 gitignored 的 `build/` 下）：
  - `build/unity-validation/screenshots/reference06_same_angle.png`（`1600 × 900`，本阶段最终图）
  - `build/unity-validation/screenshots/reference06_pod_closeup.png`
  - `build/unity-validation/screenshots/reference06_flashlight_hand_closeup.png`
  - `build/unity-validation/screenshots/reference06_overview_elevated.png`
  - `build/unity-validation/screenshots/shared_hand_iter2.png` … `shared_hand_iter6.png`（迭代对比基准）
  - `build/unity-validation/logs/unity-reference06-same-angle.log`

## 一、共享手部依赖接入方式

按共享手部维护者发布的只读接口，在 `tools/unity-validation/run_reference06_same_angle.sh` 中、`create_project.sh` 之后和 Unity 启动之前加入固定提交 staging：

```bash
EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134
git -C "$ROOT" show "${EVA_REV}:tools/unity-validation/stage_eva_hands.sh" | bash -s -- "$ROOT" "$EVA_REV"
```

该方式直接在一次性 Unity validation project 中准备共享手部 GLB 和四个独立 Editor 文件，不需要合并 `modeling/ghost-ring`，也没有把共享实现复制进本仓库的权威源码树。若另一台机器的本地对象库缺少该固定提交，需要先执行 `git fetch origin modeling/ghost-ring`。 staging 输出确认：

```text
Shared EVA hands staged from 09c8e545bb031ec068369f78db53167bef3a6134
```

每次运行还会执行共享接口自带的握持检查。右手 canonical 38 mm 工具检查结果为：

```text
right thumb tip +0.14 mm
right index tip +20.38 mm (extended)
right middle tip +0.01 mm
right ring tip -0.18 mm
right pinky tip -0.07 mm
right minimum pinky_intermediate_pad -0.79 mm
```

这些数值是共享手部针对其 canonical 38 mm 握杆的内部检查结果，不是针对 Scene 06 手电网格的碰撞认证；详见“剩余差距”。

## 二、Scene 06 入口接线

`ReferenceSixSameAngleShot.cs` 现在只加载并实例化现有 `tactical_flashlight`，随后使用共享接口：

```csharp
var sharedHand = new SharedEvaHands().AtGrip(
    EvaHand.Right,
    rig.transform,
    sharedGripCenter,
    sharedHandRotation);
```

关键场景侧刚性放置参数：

- flashlight rig 相机相对位置：`right +0.260`、`up -0.100`、`forward +0.76`；
- 瞄准点：`(0.00, -0.05, 1.90)`，让光柱更明确地压向湿脚印区域；
- 共享手握点：沿手电轴向尾部偏移 `rig.forward * -0.015 m`；
- 手局部 `-X` 对齐手电镜头方向；
- 绕握杆轴 roll `140°`，使右手腕到手指在主视角中向上/左，前臂和袖口向下/右，手背织纹与黑色防滑垫朝向镜头。

为便于以后检查构图，`LogProjectedBounds()` 现在单独输出共享右手包围盒。最终主视角投影：

```text
Reference06 projection shared EVA right hand: vx=[0.68,1.36] vy=[-0.29,0.45]
```

这意味着手/袖口有意识地延伸出右边缘和下边缘；与参考图的第一人称前景手构图一致。

## 三、旧 proxy 停用

- `eva_flashlight_arm_proxy` 已从 Scene 06 GLB 复制列表和 `BuildFlashlightRig()` 实例化路径中移除。
- 旧 proxy 的 Scene 06 材质覆盖、盒式 UV 重投影和袖管/橙色带材质逻辑也已从场景入口删除；共享手部使用其自带材质，不再套 Scene 06 统一替换材质。
- 运行脚本会删除一次性 validation project 中可能遗留的生成版 `eva_flashlight_arm_proxy.glb`，避免旧缓存造成误判。
- 最终保存场景内 `eva_flashlight_arm_proxy` 引用数为 `0`；生成 project 中也不存在该 GLB。
- 权威母版 `assets/sculta/eva_flashlight_arm_proxy.sculta` 仍保留未改，仅作为历史资产存在；是否正式废弃/删除应另作仓库级决策。

## 四、目视迭代结论

本轮先修正两个刚性放置问题，再确认最终图：

1. 初次接入时共享手和前臂过大且侵入画面中下部；逐步右移/后退后，袖口仍过宽。
2. 旋转诊断发现原 roll 方向让前臂在屏幕上向左下延伸，与参考图相反；改为 `140°` 后，腕部、袖口、橙色识别带和共享右手掌背的方向才与参考构图一致。
3. 最终位置略向左/上回收，使蓝色腕环和橙色袖带在主视角右下边缘可读，而不是完全裁出画面。
4. 手电瞄准点靠近湿脚印后，尾部仍略显正对镜头，但光束方向、地面光池和脚印叙事关系比原瞄准更明确。
5. 因更近的瞄准让光柱/光池更亮，beam ribbon 强度从 outer `0.34` / inner `0.78` 收束到 `0.30` / `0.62`。这仍是验证用 cone-shell + camera-facing ribbon 近似，不是物理体积光。

最终四张图均已目视检查：

- `reference06_same_angle.png`：共享右手、蓝色腕环、橙色袖带、手电和斜向光束在右下前景可读；不再出现旧 proxy 的简化圆珠手指。光柱靠近脚印，手部尺度与参考图的第一人称遮挡关系接近。
- `reference06_flashlight_hand_closeup.png`：共享手套织纹、黑色防滑垫、蓝色腕环、橙色袖带和金属挂环清晰；中指/无名指/小指视觉上包住手电肋纹桶身，伸食指沿上侧 barrel/caution 区域伸展，符合共享右手预设。
- `reference06_pod_closeup.png`：英雄舱、菱形绗缝垫、霜边和插头保持 Pass 15 状态，未因手部接入退化。
- `reference06_overview_elevated.png`：前景手部按既有诊断逻辑隐藏，走廊、雾气、湿地板和暖色门口保持稳定。

## 五、验证结果

严格 Sculta 全量校验：

```bash
tools/validate_sculta_assets.sh
```

结果：`exit 0`；全部 **39** 个 `.sculta` 主文件通过，未发现 `WT=(bad|fail)` 或 `NM>0` 标记。本阶段没有编辑任何 `.sculta` 文件；该命令作为最终回归执行。

Unity 渲染：

```bash
tools/unity-validation/run_reference06_same_angle.sh
```

结果：`exit status 0`。无 C# 编译错误、无 shader 编译错误、无缺失脚本/材质错误。`DeepOrbit/VolumetricBeam` 继续编译成功。最终场景内存在：

```text
shared_eva_right_hand_flashlight_grip
tactical_flashlight
```

旧 proxy 场景引用数为 `0`。

## 六、客观亮度统计（Rec.709 PNG luminance）

| 图像 | mean | p10 | p90 | std |
|---|---:|---:|---:|---:|
| `references/06-Cryogenic-Archive.png` | `0.2106` | `0.0493` | `0.4364` | `0.1588` |
| Pass 15（旧 proxy 手部） | `0.2300` | `0.0866` | `0.5032` | `0.1774` |
| 共享右手最终图 | `0.2293` | `0.0866` | `0.5175` | `0.1822` |

解释：共享手替换本身没有显著改变全局 mean/p10；更近、更明确的脚印瞄准使高光 `p90` 和 std 略升。最终图仍然偏亮、光柱高光偏强，这是已知的 Pass 15 遗留偏差，不应误报为完全匹配参考图。

## 七、诚实剩余差距

1. **手电直径与共享 canonical 握持不完全一致**：共享右手按 38 mm 工具直径设计；Scene 06 手电主 barrel 半径约 `22.5 mm`、肋纹外径约 `24.8 mm`。目视接触已经可信，但近景仍存在轻微压缩/嵌入，尤其肋纹区。按冻结要求，本轮没有修改手指姿势、网格或缩放，也没有为了规避接触而改动手电资产。
2. **接触检查不是碰撞认证**：共享 staging 的毫米级输出只针对 canonical 38 mm 握杆；当前没有自动化网格级 hand-vs-flashlight 穿插测试。结论来自四张渲染图的目视检查。
3. **手电尾部仍偏正对镜头**：调整后比初始放置更好，但尾部圆盖在主视角仍较大；若继续改善，应只调整整手/道具刚性角度，不应改共享手本身。
4. **体积光依旧偏亮且是近似**：ribbon + cone shell 在主视角连续，但仍会在近景和地面形成过曝白色实块；真正的 volumetric scattering 或多平面柔和体积仍是后续工作。
5. **脚印在强光池下仍不够清晰**：光束现在更靠近脚印，但湿脚印弯月面部分被高光淹没，仍未达到参考图的叙事清晰度。
6. **静态共享手没有场景特异性手指适配**：共享右手握持和伸食指是既定 canonical pose；它明显优于旧 proxy，但不是针对这支手电肋纹/直径重新捏合的动画级手部。
7. **旧 proxy 母版仍在仓库中 unused**：这是刻意保留的历史资产，不代表当前 Scene 06 仍在使用它。
