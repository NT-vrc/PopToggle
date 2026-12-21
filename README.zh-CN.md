<div align="center">

# Pop Toggle Generator

[한국어](README.md) · [English](README.en.md) · [日本語](README.ja.md) · **简体中文**

一款 **一键为 VRChat 模型生成"弹出开关（Pop Toggle）"的 Unity 编辑器工具**。
裤子滑落时，藏在下面的部件会"啵"地弹出来——整个动画无需你手动编辑 Animator。

[![添加到 VCC](https://img.shields.io/badge/VCC%20%2F%20ALCOM-添加-f05fa0)](https://nt-vrc.github.io/PopToggle/)
[![Release](https://img.shields.io/github/v/release/NT-vrc/PopToggle?label=release)](https://github.com/NT-vrc/PopToggle/releases/latest)
![Unity](https://img.shields.io/badge/Unity-2022.3-black)
![License](https://img.shields.io/badge/license-MIT-blue)

</div>

> [!WARNING]
> 本工具用于制作 **成人向（18+）模型机关**。请勿在公开房间（Public 实例）中使用。
> 生成的主开关默认为 OFF，"允许他人拉下"每次进入世界时都会从 OFF 开始。

> [!NOTE]
> 编辑器窗口的界面是 **韩语**。本 README 在韩语标签后附上了中文含义，方便你找到对应的按钮和设置。

---

## 这是什么工具？

**Pop Toggle Generator** 会自动为 VRChat 模型制作如下效果：

1. 在 Expression 菜单中打开开关后，**裤子（Clothing）会向下滑落**（可选淡出），
2. 与此同时，原本隐藏的 **部件（Body Part）从缩放 0 "啵"地弹出**，并通过过冲、回弹和旋转抖动有弹性地停稳，
3. 弹出完成后，本工具的动画层会自动退出，**模型原有的尺寸调节、勃起、SPS 等机关会照常工作**。

只需指定模型并点击 **「딸깍! 자동 감지 + 생성」（一键！自动检测 + 生成）**，FX 层、动画片段、Expression 参数、菜单、音效、PhysBone 都会一次性生成。
重复生成不会产生重复内容，而是更新之前的生成结果。

## 主要功能

| 功能 | 说明 |
|---|---|
| ⚡ 一键生成 | 一次生成 FX 层、动画片段、参数、菜单和音效。重新生成时保留资源 GUID，只刷新内容 |
| 🔍 自动检测清单 | 自动查找 Body Part 网格及根骨骼、网格状态、已有 PhysBone、裤子脱下方式、Hips、音效、Modular Avatar 和已有生成结果，并以图标清单显示 |
| 🛡️ 保留原有机关 | 弹出后将层权重（Weight）降为 0，不会覆盖原有的 MA 机关（尺寸调节、勃起、SPS 开关等）。绝不对原有 PhysBone 做动画 |
| 🎚️ 手感预设 | 可选 柔和 / 默认 / Q弹。细节数值可在高级设置中调整 |
| ✋ 他人拉下（Contact） | 仅在你允许时，其他玩家可以用手抓住腰部把裤子拉下来 |
| 🔊 音效 / 晃动 | 弹出音效和 PhysBone 晃动可在菜单中分别开关。未设置音效片段时只跳过音效部分 |
| 👕 掀起上衣下摆 | 适用于上衣盖住裤子的模型。脱下时联动其他网格的形态键；如果没有合适的形态键，可自动生成掀起下摆用的形态键（`PT_HemLift`）（直线 / 中间拱形、场景预览，也支持纽扣等独立网格） |
| 🔀 其他版本网格 | 自动检测像 `uped` / `downed` 这样通过菜单切换的不同版本网格，只显示其中一个，并跟随原机关的切换开关 |

## 运行环境

| 项目 | 版本 |
|---|---|
| Unity | 2022.3 LTS |
| VRChat SDK | Avatars 3.5.0 及以上（VCC 会自动处理） |
| Modular Avatar | 可选。安装后会被自动检测，并以非破坏方式整合 |
| 同步参数 | 占用 13 bit |

## 安装

### VCC / ALCOM（推荐）

1. 在 [安装页面](https://nt-vrc.github.io/PopToggle/) 点击 **「VCC / ALCOM에 추가하기」（添加到 VCC / ALCOM）**，VCC 弹出窗口后点击 **I Understand, Add Repository**。
   - 如果按钮没有反应，请复制下面的地址，粘贴到 VCC 的 **Settings > Packages > Add Repository** 中。
     ```
     https://nt-vrc.github.io/PopToggle/index.json
     ```
2. 在 VCC 中打开模型项目的 **Manage Project**，点击列表中 **Pop Toggle Generator** 旁边的 **＋**。
3. 有新版本时，在同一界面提升版本即可。

### .unitypackage

如果不使用 VCC，请从 [Releases](https://github.com/NT-vrc/PopToggle/releases/latest) 下载 `.unitypackage` 并导入项目。
以前安装在 `Assets/AvatarTools` 下的旧文件，通过 VCC 安装时会被自动清理。

## 使用方法

1. 打开 Unity 顶部菜单 **Tools > Avatar Pop Toggle Generator**。
2. 在 **아바타（模型）** 栏中放入带有 VRC Avatar Descriptor 的模型。（在 Hierarchy 中点击模型会自动填入并开始检测。）
3. 在检测清单中确认 **Body Part** 和 **Clothing (바지 / 裤子)** 是否识别正确。如不正确，请手动指定。
   - Body Part 可以放网格，也可以放骨骼。放入网格时，工具会读取权重并自动找到根骨骼。
4. 选择 **手感预设**，然后点击 **「딸깍! 자동 감지 + 생성」**。
5. 在窗口内的结果面板中确认是否成功以及验证结果，然后上传。

修改设置后，点击 **「현재 설정으로 생성 / 갱신」（按当前设置生成 / 更新）** 即可覆盖更新之前的生成结果。

## 高级设置

**고급 설정（高级设置）** 默认折叠，可调整以下内容：

- **메뉴 · 파라미터 · 아이콘（菜单・参数・图标）**：参数名（默认 `BodyPop`）、是否保存脱下状态、安装位置（根菜单 / 指定菜单资源 / 已有 MA 菜单下）、是否归入子菜单、各开关的名称和图标
- **바지 퇴장（裤子退场）**：滑落距离、淡出、重新穿上时的过渡时间（自动选择 Transform 方式或形态键方式）
- **타이밍 / 바운스（时机 / 回弹）**：总时长、裤子退场比例、弹出开始时机、弹出后释放控制的时间、过冲、回弹强度与次数、旋转抖动
- **PhysBone (출렁임 / 晃动)**：仅在没有原有 PhysBone 时创建专用 PhysBone，并调整 Pull、Spring、Stiffness、Immobile 等数值
- **사운드（音效）**：音效片段、音量、最大距离
- **다른 사람 잡아내리기（他人拉下，Contact）**：腰部高度和半径、拉动判定范围、完全脱下所需的拉动量等
- **벗을 때 다른 메쉬 셰이프키 같이 조절（脱下时联动调整其他网格的形态键）**：掀起上衣下摆、形态键自动生成与删除、场景预览
- **출력 / 통합（输出 / 整合）**：输出文件夹（默认 `Assets/AvatarPopToggle`）、是否使用 Modular Avatar、Write Defaults

## 生成内容

### Expression 参数（`P` = 你输入的参数名）

| 参数 | 用途 | 类型 | 同步 | 保存 | 默认值 |
|---|---|---|---|---|---|
| `P` | 脱下裤子 / Body Part 弹出 | Bool | 是 | 可选 | false |
| `P_GrabOn` | 允许他人拉下 | Bool | 是 | 否 | false |
| `P_Sound` | 弹出音效 | Bool | 是 | 是 | true |
| `P_Jiggle` | PhysBone 晃动 | Bool | 是 | 是 | true |
| `P_Grabbing` | 被抓住状态 | Bool | 是 | 否 | false |
| `P_Pull` | 拉动量 | Float | 是 | 否 | 0 |
| `P_Touch` | 腰部接触（本地） | Bool | 否 | 否 | false |

### FX 层

| 层 | 作用 |
|---|---|
| `P_Cloth` | 只控制裤子（穿着 / 拉动中 / 滑落 / 脱下） |
| `P_Body` | 只控制 Body Part（隐藏 / 弹出 / 释放）。弹出后将 Weight 降为 0 |
| `P_Visibility` | 脱下期间确保 Body Part 一定可见 |
| `P_Jiggle` | 只开关本工具创建的 PhysBone |
| `P_Sound` | 弹出音效 |
| `P_GrabLogic` | 拉下的接触判定（仅本地） |

安装了 Modular Avatar 时，通过 MA Merge Animator / Parameters / Menu Item 非破坏地整合；未安装时直接注册到 Expression Parameters / Menu（此时需要手动合并 FX 层）。

## 常见问题

<details>
<summary>我以前用 .unitypackage 安装过，现在该怎么办？</summary>

直接通过 VCC 添加即可。旧位置（`Assets/AvatarTools`）的文件会由 VCC 自动清理。
</details>

<details>
<summary>点击"添加到 VCC"按钮没有任何反应。</summary>

说明没有安装 VCC 或 ALCOM，或者没有注册链接关联。请复制 `https://nt-vrc.github.io/PopToggle/index.json`，手动粘贴到 **Settings > Packages > Add Repository**。
</details>

<details>
<summary>Unity 菜单中看不到这个工具。</summary>

如果 Unity Console 中有红色错误，脚本就无法编译。请把错误内容反馈到 [Issues](https://github.com/NT-vrc/PopToggle/issues)。
</details>

<details>
<summary>会不会破坏原有的尺寸调节 / 勃起 / SPS 机关？</summary>

不会。弹出动画结束后，本工具会把自己的层权重降为 0 并退出，也不会动原有的 PhysBone。弹出后以原有机关为准。
</details>

<details>
<summary>同时出现了两个 Body Part（例如 uped / downed）。</summary>

打开 **감지 상세 · 보조 옵션（检测详情・辅助选项）**，确认检测到的其他版本；如有遗漏的网格，用 **「+ 숨길 다른 버전 직접 추가」（+ 手动添加要隐藏的其他版本）** 添加后重新生成。
</details>

<details>
<summary>遇到问题时应该发送什么？</summary>

请一并发送窗口中 **「진단 로그 복사」（复制诊断日志）** 或结果面板中 **「전체 검증 로그 복사」（复制完整验证日志）** 复制的内容，这样能更快定位问题。
</details>

## 补充说明

- 编辑器界面为韩语。
- 生成结果保存在 `Assets/AvatarPopToggle` 下。不会修改原始 FBX。（形态键自动生成作用于复制出的网格资源。）

## 许可证

[MIT](https://opensource.org/licenses/MIT) © NT
