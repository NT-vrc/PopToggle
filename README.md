<div align="center">

# Pop Toggle Generator

**한국어** · [English](README.en.md) · [日本語](README.ja.md) · [简体中文](README.zh-CN.md)

VRChat 아바타용 **"팝 토글"을 버튼 한 번으로 만들어 주는 Unity 에디터 툴**입니다.
바지가 내려가면 그 아래 숨어 있던 파츠가 톡 튀어나오는 애니메이션을, 애니메이터를 직접 만지지 않고 생성합니다.

[![VCC에 추가](https://img.shields.io/badge/VCC%20%2F%20ALCOM-추가하기-f05fa0)](https://nt-vrc.github.io/PopToggle/)
[![Release](https://img.shields.io/github/v/release/NT-vrc/PopToggle?label=release)](https://github.com/NT-vrc/PopToggle/releases/latest)
![Unity](https://img.shields.io/badge/Unity-2022.3-black)
![License](https://img.shields.io/badge/license-MIT-blue)

</div>

> [!WARNING]
> 이 툴은 **성인 전용(18+) 아바타 기믹**을 만들기 위한 툴입니다. 공개 인스턴스에서는 사용하지 마세요.
> 생성되는 메인 토글은 기본 OFF이고, "다른 사람 잡아내리기 허용"은 접속할 때마다 OFF로 시작합니다.

---

## 이 툴은 무엇인가요?

**Pop Toggle Generator**는 VRChat 아바타에 다음과 같은 연출을 자동으로 만들어 주는 툴입니다.

1. Expression 메뉴에서 토글을 켜면 **바지(Clothing)가 아래로 미끄러지며 내려가고**(필요하면 페이드 아웃),
2. 그 타이밍에 맞춰 숨어 있던 **파츠(Body Part)가 스케일 0에서 톡 튀어나오며**, 오버슈트 · 바운스 · 회전 킥으로 탄력 있게 자리 잡고,
3. 등장이 끝나면 이 툴의 레이어가 스스로 물러나서, **원래 아바타에 있던 크기 조절 · 발기 · SPS 같은 기존 기믹이 그대로 동작**합니다.

아바타만 지정하고 **「딸깍! 자동 감지 + 생성」** 버튼을 누르면 FX 레이어, 애니메이션 클립, Expression 파라미터, 메뉴, 사운드, PhysBone까지 한 번에 만들어집니다.
다시 생성해도 중복되지 않고 기존 결과물을 갱신합니다.

## 주요 기능

| 기능 | 설명 |
|---|---|
| ⚡ 원클릭 생성 | FX 레이어 · 클립 · 파라미터 · 메뉴 · 사운드를 한 번에 생성. 재생성 시 GUID를 유지한 채 내용만 갱신 |
| 🔍 자동 감지 체크리스트 | Body Part 메쉬와 루트 본, 메쉬 상태, 기존 PhysBone, 바지 내리는 방식, Hips, 사운드, Modular Avatar, 기존 생성물을 찾아 아이콘으로 표시 |
| 🛡️ 기존 기믹 보존 | 등장 후 레이어 Weight를 0으로 내려 기존 MA 기믹(크기 조절, 발기, SPS 토글 등)을 덮어쓰지 않음. 기존 PhysBone은 절대 애니메이션하지 않음 |
| 🎚️ 느낌 프리셋 | 부드럽게 / 기본 / 탱탱하게 중 선택. 세부 값은 고급 설정에서 조절 |
| ✋ 잡아내리기 (Contact) | 허락한 경우에만 다른 사람이 손으로 허리춤을 잡아 당겨서 바지를 내릴 수 있음 |
| 🔊 사운드 / 출렁임 | 등장 사운드와 PhysBone 출렁임을 메뉴에서 따로 켜고 끌 수 있음. 사운드 클립이 없으면 사운드만 건너뜀 |
| 👕 상의 밑단 걷어 올리기 | 상의가 바지 위를 덮는 아바타용. 벗을 때 다른 메쉬의 셰이프키를 같이 움직이고, 셰이프키가 없으면 걷어 올림 셰이프키(`PT_HemLift`)를 자동으로 만들어 줌 (일자 / 가운데 아치, 씬 미리보기, 단추 등 따로 된 메쉬도 함께) |
| 🔀 다른 버전 메쉬 처리 | `uped` / `downed`처럼 메뉴로 바뀌는 다른 버전 메쉬가 있으면 자동 감지해서 하나만 보이게 하고, 원래 기믹의 전환 토글을 따라감 |

## 필요한 환경

| 항목 | 버전 |
|---|---|
| Unity | 2022.3 LTS |
| VRChat SDK | Avatars 3.5.0 이상 (VCC가 자동으로 맞춰 줌) |
| Modular Avatar | 선택. 설치되어 있으면 자동 감지해서 비파괴 방식으로 통합 |
| 동기화 파라미터 | 13 bit 사용 |

## 설치

### VCC / ALCOM (권장)

1. [설치 페이지](https://nt-vrc.github.io/PopToggle/)에서 **「VCC / ALCOM에 추가하기」**를 누르고, VCC 창이 뜨면 **I Understand, Add Repository**를 누릅니다.
   - 버튼이 반응하지 않으면 아래 주소를 복사해 VCC의 **Settings > Packages > Add Repository**에 붙여 넣으세요.
     ```
     https://nt-vrc.github.io/PopToggle/index.json
     ```
2. VCC에서 아바타 프로젝트의 **Manage Project**를 열고, 목록의 **Pop Toggle Generator** 옆 **＋** 버튼을 누릅니다.
3. 업데이트가 나오면 같은 화면에서 버전만 올리면 됩니다.

### .unitypackage

VCC를 쓰지 않는다면 [Releases](https://github.com/NT-vrc/PopToggle/releases/latest)에서 `.unitypackage`를 받아 프로젝트에 가져오세요.
예전에 `Assets/AvatarTools`에 설치했던 파일은 VCC로 설치하면 자동으로 정리됩니다.

## 사용 방법

1. Unity 상단 메뉴 **Tools > Avatar Pop Toggle Generator**를 엽니다.
2. **아바타** 칸에 VRC Avatar Descriptor가 붙은 아바타를 넣습니다. (Hierarchy에서 아바타를 클릭하면 자동으로 지정되고 감지됩니다.)
3. 감지 체크리스트에서 **Body Part**와 **Clothing (바지)** 가 맞게 잡혔는지 확인합니다. 틀렸다면 직접 지정하세요.
   - Body Part에는 메쉬나 본 어느 쪽을 넣어도 됩니다. 메쉬를 넣으면 웨이트를 읽어 루트 본을 자동으로 찾습니다.
4. 원하는 **느낌 프리셋**을 고르고 **「딸깍! 자동 감지 + 생성」**을 누릅니다.
5. 창 안의 결과 패널에서 성공 여부와 검증 결과를 확인한 뒤 업로드합니다.

설정을 바꾼 뒤에는 **「현재 설정으로 생성 / 갱신」**을 누르면 기존 결과물을 덮어써서 갱신합니다.

## 고급 설정

고급 설정은 기본으로 접혀 있으며, 다음 항목을 조절할 수 있습니다.

- **메뉴 · 파라미터 · 아이콘**: 파라미터 이름(기본 `BodyPop`), 벗은 상태 저장 여부, 설치 위치(루트 메뉴 / 특정 메뉴 에셋 / 기존 MA 메뉴 아래), 하위 메뉴로 묶기, 각 토글의 이름과 아이콘
- **바지 퇴장**: 슬라이드 거리, 페이드 아웃, 다시 입을 때 전환 시간 (Transform 방식 또는 셰이프키 방식 자동 선택)
- **타이밍 / 바운스**: 전체 길이, 바지 퇴장 비율, 등장 시작 시점, 등장 후 제어 해제 시간, 오버슈트, 바운스 강도 · 횟수, 회전 킥
- **PhysBone (출렁임)**: 기존 PhysBone이 없을 때만 전용 PhysBone을 만들고 그 값(Pull, Spring, Stiffness, Immobile 등)을 조절
- **사운드**: 클립, 볼륨, 최대 거리
- **다른 사람 잡아내리기 (Contact)**: 허리춤 높이 · 반경, 당김 판정 범위, 완전히 벗겨지는 당김 값 등
- **벗을 때 다른 메쉬 셰이프키 같이 조절**: 상의 밑단 걷어 올리기, 셰이프키 자동 생성 및 삭제, 씬 미리보기
- **출력 / 통합**: 출력 폴더(기본 `Assets/AvatarPopToggle`), Modular Avatar 사용 여부, Write Defaults

## 생성되는 것

### Expression 파라미터 (`P` = 입력한 파라미터 이름)

| 파라미터 | 용도 | 타입 | 동기화 | 저장 | 기본값 |
|---|---|---|---|---|---|
| `P` | 바지 벗기기 / Body Part 등장 | Bool | O | 옵션 | false |
| `P_GrabOn` | 다른 사람 잡아내리기 허용 | Bool | O | X | false |
| `P_Sound` | 등장 사운드 | Bool | O | O | true |
| `P_Jiggle` | PhysBone 출렁임 | Bool | O | O | true |
| `P_Grabbing` | 잡힌 상태 | Bool | O | X | false |
| `P_Pull` | 당긴 양 | Float | O | X | 0 |
| `P_Touch` | 허리춤 접촉 (로컬) | Bool | X | X | false |

### FX 레이어

| 레이어 | 역할 |
|---|---|
| `P_Cloth` | 바지만 제어 (입음 / 당기는 중 / 내려감 / 벗음) |
| `P_Body` | Body Part만 제어 (숨김 / 등장 / 해제). 등장이 끝나면 Weight를 0으로 내림 |
| `P_Visibility` | 벗은 동안 Body Part가 반드시 보이도록 유지 |
| `P_Jiggle` | 이 툴이 만든 PhysBone만 켜고 끔 |
| `P_Sound` | 등장 사운드 |
| `P_GrabLogic` | 잡아내리기 접촉 판정 (로컬 전용) |

Modular Avatar가 있으면 MA Merge Animator / Parameters / Menu Item으로 비파괴 통합되고, 없으면 Expression Parameters / Menu에 직접 등록합니다. (이 경우 FX 레이어 병합은 수동입니다.)

## 자주 묻는 질문

<details>
<summary>예전에 .unitypackage로 설치했는데 어떻게 하나요?</summary>

그냥 VCC로 추가하세요. 예전 위치(`Assets/AvatarTools`)의 파일은 VCC가 자동으로 정리합니다.
</details>

<details>
<summary>"VCC에 추가하기" 버튼을 눌러도 아무 일도 없어요.</summary>

VCC나 ALCOM이 설치되어 있지 않거나 링크 연결이 등록되지 않은 경우입니다. `https://nt-vrc.github.io/PopToggle/index.json`을 복사해서 **Settings > Packages > Add Repository**에 직접 붙여 넣으세요.
</details>

<details>
<summary>Unity 메뉴에 툴이 보이지 않아요.</summary>

Unity Console에 빨간 에러가 있으면 스크립트가 컴파일되지 않습니다. 에러 내용을 [Issues](https://github.com/NT-vrc/PopToggle/issues)에 알려 주세요.
</details>

<details>
<summary>기존 크기 조절 / 발기 / SPS 기믹이 망가지지 않나요?</summary>

이 툴은 등장 연출이 끝나면 자기 레이어의 Weight를 0으로 내려 물러나고, 기존 PhysBone은 건드리지 않습니다. 그래서 등장 이후에는 기존 기믹이 우선합니다.
</details>

<details>
<summary>Body Part가 두 개(예: uped / downed) 동시에 보여요.</summary>

**감지 상세 · 보조 옵션**에서 감지된 다른 버전을 확인하고, 빠진 메쉬가 있으면 **「+ 숨길 다른 버전 직접 추가」**로 넣은 뒤 다시 생성하세요.
</details>

<details>
<summary>문제가 생겼을 때 무엇을 보내면 되나요?</summary>

창의 **「진단 로그 복사」** 또는 결과 패널의 **「전체 검증 로그 복사」**로 복사한 내용을 함께 보내 주시면 빠르게 확인할 수 있습니다.
</details>

## 참고

- 툴의 에디터 UI는 한국어로 되어 있습니다.
- 생성물은 `Assets/AvatarPopToggle` 아래에 저장됩니다. 원본 FBX는 수정하지 않습니다. (셰이프키 자동 생성은 복사한 메쉬 에셋에 적용됩니다.)

## 라이선스

[MIT](https://opensource.org/licenses/MIT) © NT
