<div align="center">

# Pop Toggle Generator

[한국어](README.md) · **English** · [日本語](README.ja.md) · [简体中文](README.zh-CN.md)

A Unity editor tool that builds a **"pop toggle" for VRChat avatars in one click**.
When the pants slide down, the part hidden underneath pops out with a bounce, and you never have to touch the Animator yourself.

[![Add to VCC](https://img.shields.io/badge/VCC%20%2F%20ALCOM-Add%20to%20VCC-f05fa0)](https://nt-vrc.github.io/PopToggle/)
[![Release](https://img.shields.io/github/v/release/NT-vrc/PopToggle?label=release)](https://github.com/NT-vrc/PopToggle/releases/latest)
![Unity](https://img.shields.io/badge/Unity-2022.3-black)
![License](https://img.shields.io/badge/license-MIT-blue)

</div>

> [!WARNING]
> This tool creates an **adult-only (18+) avatar gimmick**. Do not use it in public instances.
> The generated main toggle is OFF by default, and "Allow others to pull down" always starts OFF every time you join.

> [!NOTE]
> The editor window is in **Korean**. This README shows each Korean label followed by its English meaning, so you can find buttons and settings easily.

---

## What is this tool?

**Pop Toggle Generator** automatically builds the following effect on a VRChat avatar:

1. When the toggle is turned on from the Expression menu, **the pants (Clothing) slide down** (with an optional fade-out),
2. in sync with that, the hidden **Body Part pops out from scale 0** and settles with overshoot, bounce and a rotation kick,
3. once it has appeared, the tool's layer steps back on its own, so **the avatar's existing gimmicks (size adjust, erection, SPS, etc.) keep working as before**.

Just pick the avatar and press **「딸깍! 자동 감지 + 생성」 (One click! Auto-detect + Generate)**. FX layers, animation clips, Expression parameters, menus, sound and PhysBone are all created at once.
Generating again does not create duplicates; it updates the previous result.

## Features

| Feature | Description |
|---|---|
| ⚡ One-click generation | Creates FX layers, clips, parameters, menus and sound at once. Regenerating keeps the asset GUIDs and only refreshes the contents |
| 🔍 Auto-detect checklist | Finds the Body Part mesh and root bone, mesh state, existing PhysBones, pants removal method, Hips, sound, Modular Avatar and previous output, and shows them as an icon checklist |
| 🛡️ Keeps existing gimmicks | After the pop, the layer weight drops to 0 so it never overrides existing MA gimmicks (size adjust, erection, SPS toggles...). Existing PhysBones are never animated |
| 🎚️ Feel presets | Choose Soft / Default / Bouncy. Fine-tune in the advanced settings |
| ✋ Pull-down by others (Contact) | Only when you allow it, another player can grab your waistband and pull the pants down by hand |
| 🔊 Sound / Jiggle | The pop sound and PhysBone jiggle can be toggled separately from the menu. If no sound clip is set, only the sound part is skipped |
| 👕 Lift the shirt hem | For avatars whose top covers the pants. Moves blendshapes on other meshes while undressing, and if there is no suitable blendshape, generates a hem-lift blendshape (`PT_HemLift`) for you (straight / center arch, scene preview, separate meshes like buttons included) |
| 🔀 Alternate mesh versions | If the avatar has alternate versions switched by a menu (e.g. `uped` / `downed`), they are detected automatically so only one is visible, following the original gimmick's toggle |

## Requirements

| Item | Version |
|---|---|
| Unity | 2022.3 LTS |
| VRChat SDK | Avatars 3.5.0 or later (VCC resolves this automatically) |
| Modular Avatar | Optional. Detected automatically and used for non-destructive integration |
| Synced parameters | Uses 13 bits |

## Installation

### VCC / ALCOM (recommended)

1. On the [install page](https://nt-vrc.github.io/PopToggle/), press **"Add to VCC / ALCOM"**, then press **I Understand, Add Repository** in the VCC window.
   - If the button does nothing, copy the URL below and paste it into VCC **Settings > Packages > Add Repository**.
     ```
     https://nt-vrc.github.io/PopToggle/index.json
     ```
2. In VCC, open **Manage Project** for your avatar project and press **＋** next to **Pop Toggle Generator**.
3. When an update is released, just raise the version on the same screen.

### .unitypackage

If you don't use VCC, download the `.unitypackage` from [Releases](https://github.com/NT-vrc/PopToggle/releases/latest) and import it into your project.
Files from an older install under `Assets/AvatarTools` are cleaned up automatically when you install through VCC.

## How to use

1. Open **Tools > Avatar Pop Toggle Generator** from the Unity menu bar.
2. Put an avatar with a VRC Avatar Descriptor into the **아바타 (Avatar)** field. (Clicking the avatar in the Hierarchy fills it in and runs detection.)
3. Check in the detection checklist that **Body Part** and **Clothing (바지 / pants)** were found correctly. If not, set them yourself.
   - Body Part can be either a mesh or a bone. If you give a mesh, the tool reads its weights and finds the root bone.
4. Pick a **feel preset** and press **「딸깍! 자동 감지 + 생성」**.
5. Check the success and validation results in the result panel inside the window, then upload.

After changing settings, press **「현재 설정으로 생성 / 갱신」 (Generate / Update with current settings)** to overwrite and refresh the previous output.

## Advanced settings

The **고급 설정 (Advanced settings)** section is collapsed by default and contains:

- **메뉴 · 파라미터 · 아이콘 (Menu, parameters, icons)**: parameter name (default `BodyPop`), whether the undressed state is saved, install location (root menu / a specific menu asset / under an existing MA menu), grouping into a submenu, name and icon of each toggle
- **바지 퇴장 (Pants exit)**: slide distance, fade-out, transition time when re-dressing (Transform or blendshape mode chosen automatically)
- **타이밍 / 바운스 (Timing / Bounce)**: total length, pants exit ratio, pop start point, release time after pop, overshoot, bounce strength and count, rotation kick
- **PhysBone (출렁임 / Jiggle)**: a dedicated PhysBone is created only when none exists, with its Pull, Spring, Stiffness, Immobile and other values
- **사운드 (Sound)**: clip, volume, max distance
- **다른 사람 잡아내리기 (Pull-down by others, Contact)**: waistband height and radius, pull detection range, pull amount that fully removes the pants, and more
- **벗을 때 다른 메쉬 셰이프키 같이 조절 (Adjust other meshes' blendshapes while undressing)**: shirt hem lift, blendshape auto-generation and removal, scene preview
- **출력 / 통합 (Output / Integration)**: output folder (default `Assets/AvatarPopToggle`), use Modular Avatar, Write Defaults

## What gets generated

### Expression parameters (`P` = the parameter name you entered)

| Parameter | Purpose | Type | Synced | Saved | Default |
|---|---|---|---|---|---|
| `P` | Remove pants / show Body Part | Bool | Yes | Optional | false |
| `P_GrabOn` | Allow others to pull down | Bool | Yes | No | false |
| `P_Sound` | Pop sound | Bool | Yes | Yes | true |
| `P_Jiggle` | PhysBone jiggle | Bool | Yes | Yes | true |
| `P_Grabbing` | Being grabbed | Bool | Yes | No | false |
| `P_Pull` | Pull amount | Float | Yes | No | 0 |
| `P_Touch` | Waistband touch (local) | Bool | No | No | false |

### FX layers

| Layer | Role |
|---|---|
| `P_Cloth` | Controls only the pants (worn / pulling / dropping / off) |
| `P_Body` | Controls only the Body Part (hidden / pop / released). Weight drops to 0 after the pop |
| `P_Visibility` | Keeps the Body Part visible while undressed |
| `P_Jiggle` | Turns only this tool's own PhysBone on and off |
| `P_Sound` | Pop sound |
| `P_GrabLogic` | Pull-down contact logic (local only) |

With Modular Avatar, everything is merged non-destructively through MA Merge Animator / Parameters / Menu Item. Without it, the tool registers directly into Expression Parameters / Menu (FX layer merging is then manual).

## FAQ

<details>
<summary>I installed an older version with a .unitypackage. What should I do?</summary>

Just add it through VCC. VCC cleans up the files in the old location (`Assets/AvatarTools`) automatically.
</details>

<details>
<summary>Nothing happens when I press "Add to VCC".</summary>

VCC or ALCOM is not installed, or its link handler is not registered. Copy `https://nt-vrc.github.io/PopToggle/index.json` and paste it into **Settings > Packages > Add Repository** manually.
</details>

<details>
<summary>The tool does not appear in the Unity menu.</summary>

If there are red errors in the Unity Console, scripts cannot compile. Please report the error in [Issues](https://github.com/NT-vrc/PopToggle/issues).
</details>

<details>
<summary>Will it break my existing size / erection / SPS gimmicks?</summary>

No. After the pop animation finishes, the tool lowers its own layer weight to 0 and steps back, and it never touches existing PhysBones. Your existing gimmicks take priority after the pop.
</details>

<details>
<summary>Two Body Parts (e.g. uped / downed) show at the same time.</summary>

Open **감지 상세 · 보조 옵션 (Detection details / extra options)**, check the detected alternate versions, add any missing mesh with **「+ 숨길 다른 버전 직접 추가」 (+ Add another version to hide)**, and generate again.
</details>

<details>
<summary>What should I send when something goes wrong?</summary>

Send the text copied with **「진단 로그 복사」 (Copy diagnostic log)** in the window or **「전체 검증 로그 복사」 (Copy full validation log)** in the result panel. It makes the problem much faster to find.
</details>

## Notes

- The editor UI is in Korean.
- Output is saved under `Assets/AvatarPopToggle`. Original FBX files are never modified (blendshape auto-generation works on a copied mesh asset).

## License

[MIT](https://opensource.org/licenses/MIT) © NT
