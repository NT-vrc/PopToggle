// =====================================================================================
//  Pop Toggle Generator  v7.11  (VRChat Avatar / Unity Editor Tool)
// -------------------------------------------------------------------------------------
//  배치 : 반드시 "Editor" 폴더 안.  예) Assets/AvatarTools/PopToggle/Editor/PopToggleGeneratorWindow.cs
//  메뉴 : Tools > Avatar Pop Toggle Generator
//  환경 : Unity 2022.3 LTS / VRChat SDK3 Avatars / Modular Avatar(선택, 리플렉션으로 감지)
//
// =====================================================================================
//  v7 추가 기능 (v6 대비) — 코드 안에서는 [v7] 주석으로 표시
//  ※ 기존 클립/레이어 구조/Weight, PhysBone, BodyPart 등장, MA 보존 로직은 v6 그대로
// =====================================================================================
//  1. 고급 설정 > "벗을 때 다른 메쉬 셰이프키 같이 조절"
//     · 목록: SkinnedMeshRenderer + 셰이프키 + 벗었을 때 값 + 입었을 때 값
//       예) 상의 밑단 들어올림 키를 벗을 때 100 → 겹친 상의가 살짝 올라가 BodyPart가 가려지지 않음
//     · 기존 Cloth 레이어 클립(Worn/Pull/Drop/Off)에 커브만 추가 → 새 레이어/파라미터 없음
//       Worn = 입었을 때 값, Drop = 바지가 내려가는 앞부분에서 벗었을 때 값으로 부드럽게 이동,
//       Off = 벗었을 때 값, Pull = 당긴 양만큼 비례
//     · 목록이 비어 있으면 생성물은 v6와 완전히 같음
//     · 주의: 같은 셰이프키를 다른 토글도 제어하면 이 툴의 Cloth 레이어가 덮어쓸 수 있음
//  2. (7.1) 셰이프키가 없는 상의용 "걷어 올림 셰이프키 자동 생성" 버튼
//     · 지금 씬 자세 기준으로 메쉬의 가장 낮은 부분(밑단)부터 '범위' 높이까지를 위로 걷어 올리는 키(PT_HemLift) 생성
//     · 원본 FBX는 그대로 두고, 복사한 메쉬 에셋(출력 폴더/Meshes)에 키를 넣어 Renderer에 연결 (Ctrl+Z로 되돌리기 가능)
//     · 다시 누르면 같은 에셋의 PT_HemLift만 새로 만듦 (다른 셰이프키는 유지)
//  4. (7.3) 올릴 높이 최대 80cm / 범위 최대 100cm, 직선 감쇠로 많이 올려도 접힘 없음, 바깥 밀기 최대 2cm
//  5. (7.4) 걷어 올림 방식 변경: 새 밑단선 아래 천만 접어 올리고 위쪽은 그대로 (7.3의 상의 전체가 올라가는 문제 수정)
//          "만든 셰이프키 삭제" 버튼: 원래 메쉬로 되돌림
//  7. (7.6) BodyPart에 같은 본을 쓰는 다른 버전 메쉬(예: uped/downed)가 있으면,
//          등장할 때 그 버전의 오브젝트/Renderer를 강제로 켜지 않음 → 두 개가 동시에 보이던 문제 수정
//          (공통 상위 오브젝트는 계속 켬. 어느 버전을 보일지는 기존 기믹이 결정)
//  8. (7.7) 걷어 올림 모양: 일자 / 가운데 아치(폭 조절), 앞쪽만, 앞으로 걷히는 정도
//  9. (7.8) 앞/좌우 방향을 아바타 루트 회전 대신 Humanoid 다리 본으로 계산 (한쪽 절반만 올라가던 문제 수정)
// 10. (7.9) 다른 버전 감지 확장: 본이 따로여도 같은 상위 오브젝트 아래 나란히 있는 메쉬(uped/downed)는 강제로 켜지 않음
// 11. (7.10) 이름 짝(uped↔downed 등) 자동 감지 + 직접 지정 목록.
// 12. (7.11) 원래 기믹의 버전 전환 토글(예: 작은 버전)을 자동으로 찾아, 벗은 동안에도 그 토글대로 보일 쪽을 바꿈
// 11b. (7.10) 다른 버전이 있으면 기본으로 "벗은 동안 다른 버전 숨김": 지정한 메쉬만 켜고 나머지 버전은 꺼서 하나만 보이게
//  6. (7.5) "같이 올릴 메쉬 (단추 등)": 상의와 따로 된 메쉬도 같은 밑단선으로 함께 접어 올림 (자동 찾기: 상의 하위 + 이름에 button/단추)
//          켜져 있는 다른 셰이프키를 반영한 실제 모습 기준으로 계산
//  3. (7.2) "씬에서 미리보기" 토글: 켜면 씬의 메쉬에 '벗었을 때 값'을 바로 적용해 모양 확인
//     · 미리보기 중 올릴 높이/범위를 바꾸면 마우스를 놓을 때 PT_HemLift를 자동으로 다시 만듦
//     · 미리보기를 끄거나, 생성 버튼을 누르거나, 창을 닫으면 원래 값으로 되돌림
//
// =====================================================================================
//  v6 UI/UX 개선 (v5 대비) — 코드 안에서는 [v6] 주석으로 표시
//  ※ 기능 로직(클립 생성, 레이어 구조/Weight, PhysBone 처리, BodyPart 등장, MA 보존)은 v5 그대로
// =====================================================================================
//  1. 사운드 클립이 비어 있어도 생성 가능 → 사운드 관련 부분만 건너뜀 (SoundActive = 사용 체크 && 클립 있음)
//     · 사운드를 끈 경우와 완전히 같은 경로를 탐 (SFX 오브젝트/레이어/메뉴 생략)
//  2. 생성 결과를 창 안 결과 패널에 표시 (성공/실패, 검증 결과, 레이어·메뉴·파라미터 요약, 로그 복사)
//  3. 생성 버튼을 창 상단(기본 설정 바로 아래)으로 이동, 다음 틱에 실행해 GUI 레이아웃 오류 방지
//  4. 기본 설정 / 고급 설정(접힘) 분리. 고급은 메뉴·바지·타이밍·PhysBone·사운드·Contact·출력 하위 섹션
//  5. 등장 느낌 프리셋: 부드럽게 / 기본(v5 기본값) / 탱탱하게. 슬라이더는 고급에 그대로
//  6. 자동 감지 결과를 아이콘 체크리스트로 표시 (Body Part, 메쉬 상태, 기존 PhysBone, 바지 방식, Hips, 사운드, MA, 기존 생성물)
//  7. 영어 라벨 한국어화(원문은 괄호/툴팁), 공개 인스턴스 안내 문구 추가
//
// =====================================================================================
//  v5 회귀 수정 (v4 대비) — 코드 안에서는 [v5] 주석으로 표시
// =====================================================================================
//  문제 1) SPS/다른 토글로 BodyPart를 미리 켜 두지 않으면 바지를 내려도 안 보임
//     원인: v4는 기존 토글 존중을 위해 Renderer/GameObject를 건드리지 않았다.
//           꺼져 있는 메쉬는 스케일을 아무리 키워도 보이지 않는다.
//     수정: "P_Visibility" 레이어를 새로 추가.
//      - 벗은 동안(P = true) : BodyPart 메쉬의 Renderer Enabled = 1,
//                              메쉬 GameObject와 그 상위 오브젝트(SPS 루트 등) Active = 1 을 강제 유지
//                              (Renderer는 등장 시작 시점에 켜짐 → 스케일 0인 동안 뿌리가 늘어나 보이는 것 방지)
//      - 입은 동안(P = false): 레이어 Weight 0 → 기존 SPS/토글이 그대로 제어
//                              ("숨김 중 Renderer 끄기" 옵션을 켠 경우에만 Weight 1로 Renderer를 끔)
//      - 스케일/회전/PhysBone은 v4처럼 등장 후 Body 레이어가 물러남 (크기/발기 기믹 보존)
//      → "등장할 때 무조건 보임" + "등장 후 크기/발기 기믹은 기존 시스템이 제어"
//
//  문제 2) 출렁임 OFF 시 기존 발기/크기 기믹이 작동하지 않음
//     원인: v4는 "기존 PhysBone 사용" 모드에서 출렁임 OFF 시 기존 PhysBone의 Enabled를 0으로 고정했다.
//           발기 등 기믹이 그 PhysBone에 의존하면 같이 멈춘다. 숨김~등장 중에도 기존 PhysBone을 껐다 켰다.
//     수정:
//      - 기존 PhysBone은 어떤 경우에도 애니메이션하지 않음 (Enabled 키 0개)
//      - 이 툴은 자기 PhysBone을 "전용 오브젝트(P_Jiggle)" 에 따로 만들고, 그것만 제어
//        (오브젝트 이름으로 자기 것을 구분 → 기존 PhysBone과 절대 섞이지 않음)
//      - 기존 PhysBone이 이미 있으면 기본적으로 자기 PhysBone을 만들지 않음 → 출렁임 메뉴/레이어도 생성 안 함
//      - 출렁임 토글 = 이 툴 PhysBone 한 개의 Enabled만 제어
//      - v3/v4가 본에 직접 추가했던 PhysBone을 지우는 버튼 제공 (사용자가 확인 후 실행)
//
// =====================================================================================
//  v4 변경 사항 (v3 대비)  — 코드 안에서는 [v4] 주석으로 표시
// =====================================================================================
//  1. 메뉴 단순화
//     - 살짝/중간 단계, useStages, StageLight/StageMid, Light/Mid 클립·상태 전부 삭제
//     - 메인 파라미터를 Int(P_Stage) → Bool(P) 로 변경. true = 바지 벗김 + BodyPart 등장
//
//  2. 기존 Modular Avatar 기능(발기, 크기 조절 등) 보존  ★ 가장 큰 변경
//     v3의 문제: 메인 레이어가 "모든 상태에서" BodyPart 본의 Scale/Rotation, Renderer Enabled,
//               GameObject Active를 계속 써 넣었다. FX에서 뒤쪽 레이어가 이기므로
//               이 툴의 레이어가 다른 MA 레이어(크기 조절, 발기 회전 등)를 항상 덮어썼다.
//     v4의 해결:
//      a) BodyPart 제어를 별도 레이어(P_Body)로 분리하고,
//         등장이 끝나면 VRC Animator Layer Control로 그 레이어의 Weight를 0으로 내린다.
//         → Weight 0인 레이어는 아무 값도 덮어쓰지 않으므로, 등장 이후에는 기존 MA 기능이 100% 우선.
//         → Write Defaults가 On이든 Off든 동일하게 동작 (WD On의 "기본값 덮어쓰기"도 Weight 0이면 무효)
//         → Weight를 releaseBlendTime 동안 부드럽게 내려서, 기존 크기 조절 값으로 자연스럽게 넘어감
//      b) Hidden에서 GameObject를 끄지 않는다. 기본은 "스케일 0만" 사용.
//         Renderer를 끄는 보조 옵션은 남겼지만 기본 OFF.
//         GameObject Active 키는 완전히 제거 (자식의 MA 컴포넌트/PhysBone까지 꺼지는 문제 방지)
//      c) PhysBone은 "기존 것이 있으면 그대로 사용(설정 변경 없음), 없을 때만 추가"가 기본.
//         기존 PhysBone은 Hidden~등장 중에만 Enabled를 잠깐 제어하고, 등장 후엔 레이어가 물러남.
//         출렁임 OFF일 때만 Jiggle 레이어가 개입 (ON이면 Weight 0으로 완전히 손 뗌)
//      d) BodyPart 본에 MA Scale Adjuster 등 기존 MA 컴포넌트가 있으면 검증 로그에 표시 (수정하지 않음)
//
//  3. 메뉴 위치 / 이름
//     - 설치 위치 선택: 루트 메뉴 / 특정 Expression Menu 에셋 / 기존 MA 메뉴 오브젝트 아래
//     - 하위 메뉴로 묶을지 선택 (안 묶으면 MA Menu Group으로 토글만 바로 설치)
//     - Hierarchy 오브젝트 이름 = 메뉴 이름 그대로 ("Menu_0 ..." 같은 접두사/번호 제거)
//     - 컨테이너는 이름이 아니라 "이 툴의 FX 컨트롤러를 가진 MA Merge Animator"로 찾음
//       → 메뉴 이름을 바꿔도 재생성 시 중복 생성되지 않음
//     - 컨트롤러 에셋도 삭제/재생성하지 않고 내용만 비우고 다시 채움 (GUID 유지 → 참조 안 끊김)
//
//  4. 메뉴 디자인
//     - 하위 메뉴와 각 토글에 아이콘(Texture2D) 지정 가능 (비워 두면 아이콘 없음)
//     - 토글 순서 고정: 메인 → 잡아내리기 → 사운드 → 출렁임
//
// =====================================================================================
//  BodyPart가 안 나타나던 문제 (v3에서 해결, v4에서도 유지)
// =====================================================================================
//   - 스킨드 메쉬 오브젝트에 스케일을 걸면 화면에 반영되지 않음 → 메쉬를 넣어도 웨이트를 읽어 루트 본을 자동으로 찾음
//   - 씬 스케일이 0으로 저장돼 있으면 기준을 (1,1,1)로 보정
//   - 생성 직후 클립을 다시 읽어 스케일 키/경로/충돌을 Console에 검증 로그로 출력
//
// =====================================================================================
//  파라미터 (P = 입력한 이름)                      타입   동기화 저장  기본
//   P           바지 벗기기 / BodyPart 등장         Bool   O      옵션  false
//   P_GrabOn    다른 사람 잡아내리기 허용           Bool   O      X     false ← 접속할 때마다 OFF
//   P_Sound     등장 사운드                         Bool   O      O     true
//   P_Jiggle    PhysBone 출렁임                     Bool   O      O     true
//   P_Grabbing  잡힌 상태 (로컬 로직이 Driver로)    Bool   O      X     false
//   P_Pull      당긴 양 (Proximity Receiver)        Float  O      X     0
//   P_Touch     허리춤 접촉 (Constant Receiver)     Bool   X      X     false
//   → 동기화 비트: Bool 5 + Float 8 = 13 bit
//
//  FX 레이어 (아래쪽이 우선)
//   0. P_Cloth     : Worn / Pulling / Drop / Off            (바지만 제어)
//   1. P_Body      : Hidden / Pop / Released                (BodyPart만 제어, Released에서 Weight → 0)
//   2. P_Jiggle    : On(Weight 0, 개입 안 함) / Off(PhysBone 끔)
//   3. P_Sound     : Off / On
//   4. P_GrabLogic : 로컬 전용 접촉 판정 + Parameter Driver
// =====================================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using VRC.Dynamics;
using VRC.SDK3.Avatars.Components;
using VRC.SDK3.Avatars.ScriptableObjects;
using VRC.SDK3.Dynamics.Contact.Components;
using VRC.SDK3.Dynamics.PhysBone.Components;
using VRC.SDKBase;
using Object = UnityEngine.Object;

namespace AvatarTools.PopToggle
{
    public class PopToggleGeneratorWindow : EditorWindow
    {
        // =============================================================================
        // 상수
        // =============================================================================

        private const float FrameRate = 60f;
        private const float HiddenScale = 0.001f;      // 완전한 0은 PhysBone/바운딩 문제 → 아주 작은 값
        private const float MinValidBaseScale = 0.01f; // 이보다 작으면 "씬에서 0으로 만들어 둔 것"으로 판단

        private const string MA_MergeAnimator = "nadena.dev.modular_avatar.core.ModularAvatarMergeAnimator";
        private const string MA_Parameters = "nadena.dev.modular_avatar.core.ModularAvatarParameters";
        private const string MA_ParameterConfig = "nadena.dev.modular_avatar.core.ParameterConfig";
        private const string MA_MenuInstaller = "nadena.dev.modular_avatar.core.ModularAvatarMenuInstaller";
        private const string MA_MenuItem = "nadena.dev.modular_avatar.core.ModularAvatarMenuItem";
        private const string MA_MenuGroup = "nadena.dev.modular_avatar.core.ModularAvatarMenuGroup";   // [v4]
        private const string MA_ScaleAdjuster = "nadena.dev.modular_avatar.core.ModularAvatarScaleAdjuster"; // [v4] 검사용

        // 파라미터 이름  [v4] P_Stage(Int) → P(Bool)
        private string P => parameterName;
        private string PGrabOn => parameterName + "_GrabOn";
        private string PSound => parameterName + "_Sound";
        private string PJiggle => parameterName + "_Jiggle";
        private string PGrabbing => parameterName + "_Grabbing";
        private string PPull => parameterName + "_Pull";
        private string PTouch => parameterName + "_Touch";
        private const string PIsLocal = "IsLocal";

        // [v4] 이전 버전에서 쓰던 파라미터 (재생성 시 정리용)
        private IEnumerable<string> LegacyParams => new[] { parameterName + "_Stage", parameterName + "_Anim" };

        // =============================================================================
        // 설정 필드
        // =============================================================================

        // ---- 대상 ----
        [SerializeField] private VRCAvatarDescriptor avatar;
        [SerializeField] private Transform bodyPart;
        [SerializeField] private string bodyHideBlendShape = "";
        [SerializeField] private bool hideRendererWhileHidden = false; // 기본 OFF: 입은 동안은 기존 토글에 맡김
        [SerializeField] private bool forceVisibleWhileRevealed = true; // [v5] 벗은 동안 메쉬를 강제로 표시
        [SerializeField] private bool hideOtherVariants = true;         // [v7.10] 다른 버전(uped/downed 등)은 벗은 동안 끔
        [SerializeField] private List<Transform> manualVariants = new List<Transform>();   // [v7.10] 직접 지정한 다른 버전 오브젝트
        [SerializeField] private bool followVariantToggle = true;       // [v7.11] 벗은 동안에도 원래 기믹의 버전 전환 토글을 따라감
        [SerializeField] private string variantParamOverride = "";      // [v7.11] 직접 지정한 전환 파라미터 (비우면 자동 감지)
        [SerializeField] private Transform variantAltOverride;          // [v7.11] 그 파라미터가 켜졌을 때 보일 쪽 (비우면 자동 감지)
        [SerializeField] private Transform clothing;
        [SerializeField] private string clothBlendShape = "";
        [SerializeField] private Transform clothingSlideTarget;

        // ---- 파라미터 ----
        [SerializeField] private string parameterName = "BodyPop";
        [SerializeField] private bool mainSaved = false;

        // ---- [v4] 메뉴 설치 / 디자인 ----
        private enum MenuInstallMode { RootMenu, ExpressionMenuAsset, UnderMAMenuObject }
        [SerializeField] private MenuInstallMode installMode = MenuInstallMode.RootMenu;
        [SerializeField] private VRCExpressionsMenu installTargetMenu;
        [SerializeField] private Transform installParentObject;     // 기존 MA 메뉴(SubMenu) 오브젝트
        [SerializeField] private bool groupInSubmenu = true;
        [SerializeField] private string submenuLabel = "Pop Toggle";
        [SerializeField] private Texture2D submenuIcon;
        [SerializeField] private string mainLabel = "바지 벗기기";
        [SerializeField] private Texture2D mainIcon;
        [SerializeField] private string grabLabel = "잡아내리기 허용";
        [SerializeField] private Texture2D grabIcon;
        [SerializeField] private string soundLabel = "등장 사운드";
        [SerializeField] private Texture2D soundIcon;
        [SerializeField] private string jiggleLabel = "출렁임";
        [SerializeField] private Texture2D jiggleIcon;

        // ---- 바지 퇴장 ----
        [SerializeField] private float slideDistance = 0.45f;
        [SerializeField] private bool useFade = true;
        [SerializeField] private float fadeStartRatio = 0.45f;
        [SerializeField] private string colorProperty = "_Color";
        [SerializeField] private float clothReturnBlend = 0.25f;    // 다시 입을 때/잡기를 놓을 때 전환 시간

        // ---- 타이밍 ----
        [SerializeField] private float totalDuration = 1.1f;
        [SerializeField] private float clothingPortion = 0.6f;
        [SerializeField] private float popStartNormalized = 0.45f;
        [SerializeField] private float releaseBlendTime = 0.3f;     // [v4] 등장 후 레이어 Weight를 0으로 내리는 시간

        // ---- 바운스 ----
        [SerializeField] private float overshoot = 0.18f;
        [SerializeField] private float bounceStrength = 0.45f;
        [SerializeField] private int bounceCount = 3;
        [SerializeField] private float kickAngle = 8f;

        // ---- PhysBone ----  [v5] 기존 PhysBone은 절대 제어하지 않음. 이 툴 전용 PhysBone만 다룸
        private enum PhysBoneMode { SkipIfExisting, AlwaysAdd, None }
        [SerializeField] private PhysBoneMode physBoneMode = PhysBoneMode.SkipIfExisting;
        private string JiggleHolderName => parameterName + "_Jiggle";   // [v5] 이 툴 PhysBone 전용 오브젝트
        [SerializeField] private float pbPull = 0.15f;
        [SerializeField] private float pbSpring = 0.7f;
        [SerializeField] private float pbStiffness = 0.15f;
        [SerializeField] private float pbImmobile = 0.4f;
        [SerializeField] private float pbMaxAngle = 30f;
        [SerializeField] private float pbEndpointLength = 0.05f;
        [SerializeField] private float pbEnableNormalized = 0.35f;

        // ---- 사운드 ----
        [SerializeField] private bool useSound = true;
        [SerializeField] private AudioClip soundClip;
        [SerializeField] private float soundVolume = 0.6f;
        [SerializeField] private float soundMaxDistance = 5f;

        // ---- 잡아 내리기 ----
        [SerializeField] private bool buildGrab = true;
        [SerializeField] private float waistOffsetUp = 0.08f;
        [SerializeField] private float waistRadius = 0.16f;
        [SerializeField] private float pullZoneOffsetDown = 0.45f;
        [SerializeField] private float pullZoneRadius = 0.45f;
        [SerializeField] private float pullMaxRatio = 0.7f;
        [SerializeField] private float dropThreshold = 0.8f;
        [SerializeField] private float releaseThreshold = 0.05f;
        [SerializeField] private bool allowSelfContact = false;

        // ---- [v7] 벗을 때 다른 메쉬 셰이프키 같이 조절 ----
        [Serializable]
        private class ShapeSyncEntry
        {
            public SkinnedMeshRenderer renderer;
            public string shape = "";
            public float onValue = 100f;    // 벗었을 때 (메인 토글 ON)
            public float offValue = 0f;     // 입었을 때 (메인 토글 OFF)
            public float liftCm = 10f;      // [v7.1] 자동 생성: 걷어 올릴 높이
            public float bandCm = 25f;      // [v7.1] (7.4부터 사용 안 함, 저장값 호환용)
            public float rollCm = 3f;       // [v7.4] 접혀 올라간 부분 두께
            public int hemShape = 1;        // [v7.7] 0 = 일자, 1 = 가운데 아치
            public float archWidthCm = 28f; // [v7.7] 아치 폭 (전체)
            public bool frontOnly = true;   // [v7.7] 앞쪽만 걷어 올림
            public float forwardCm = 3f;    // [v7.7] 걷힌 천이 앞으로 나오는 정도
            public Mesh originalMesh;       // [v7.4] 되돌리기용 원래 메쉬
            public List<SkinnedMeshRenderer> extras = new List<SkinnedMeshRenderer>();   // [v7.5] 같이 올릴 메쉬 (단추 등)
            public bool extrasSearched;     // [v7.5] 자동 찾기를 한 번 했는지
            public bool showGen = false;    // [v7.1] UI 접힘 상태
            [NonSerialized] public bool preview;          // [v7.2] 씬 미리보기 중
            [NonSerialized] public float previewRestore;  // [v7.2] 미리보기 전 값
            [NonSerialized] public string previewShape;   // [v7.2] 미리보기 중인 셰이프키
            [NonSerialized] public bool regenPending;     // [v7.2] 슬라이더 놓으면 다시 만들기
        }
        private const string HemLiftShape = "PT_HemLift";   // [v7.1]
        [SerializeField] private List<ShapeSyncEntry> shapeSyncs = new List<ShapeSyncEntry>();

        // ---- 출력 ----
        [SerializeField] private string outputRoot = "Assets/AvatarPopToggle";
        [SerializeField] private bool writeDefaults = false;
        [SerializeField] private bool maMatchWriteDefaults = true;
        [SerializeField] private bool useModularAvatar = true;

        // ---- 런타임 상태 ----
        private Vector2 scroll;
        private readonly List<Transform> bodyCandidates = new List<Transform>();
        private readonly List<Transform> clothCandidates = new List<Transform>();
        private string detectReport;
        private BodyResolve bodyInfo;
        private ClothResolve clothInfo;
        private Transform lastResolvedBody, lastResolvedCloth;

        // =============================================================================
        // 윈도우 / 자동 지정
        // =============================================================================

        [MenuItem("Tools/Avatar Pop Toggle Generator")]
        public static void Open()
        {
            var w = GetWindow<PopToggleGeneratorWindow>("Pop Toggle");
            w.minSize = new Vector2(440, 480);   // [v6] 기본 화면이 짧아져 최소 높이 축소
        }

        private void OnEnable()
        {
            if (avatar == null) TryPickAvatar();
        }

        private void OnDisable() => StopAllPreviews();   // [v7.2] 창을 닫으면 미리보기 값 되돌림

        // ---- [v7.2] 씬 미리보기 ----
        private static int ShapeIndex(SkinnedMeshRenderer r, string shape)
            => r != null && r.sharedMesh != null && !string.IsNullOrEmpty(shape) ? r.sharedMesh.GetBlendShapeIndex(shape) : -1;

        private void StartPreview(ShapeSyncEntry e)
        {
            int i = ShapeIndex(e.renderer, e.shape);
            if (i < 0) { e.preview = false; return; }
            e.previewRestore = e.renderer.GetBlendShapeWeight(i);
            e.previewShape = e.shape;
            e.preview = true;
            ApplyPreview(e);
        }

        private void ApplyPreview(ShapeSyncEntry e)
        {
            if (!e.preview) return;
            if (e.shape != e.previewShape) { StopPreview(e); StartPreview(e); return; }
            int i = ShapeIndex(e.renderer, e.shape);
            if (i < 0) { e.preview = false; return; }
            if (!Mathf.Approximately(e.renderer.GetBlendShapeWeight(i), e.onValue))
            {
                e.renderer.SetBlendShapeWeight(i, e.onValue);
                SceneView.RepaintAll();
            }
            if (e.shape == HemLiftShape && e.extras != null)   // [v7.5] 같이 올린 메쉬도 미리보기
                foreach (var x in e.extras)
                {
                    int xi = ShapeIndex(x, HemLiftShape);
                    if (xi >= 0 && !Mathf.Approximately(x.GetBlendShapeWeight(xi), e.onValue)) { x.SetBlendShapeWeight(xi, e.onValue); SceneView.RepaintAll(); }
                }
        }

        private void StopPreview(ShapeSyncEntry e)
        {
            if (!e.preview) return;
            e.preview = false;
            int i = ShapeIndex(e.renderer, e.previewShape);
            if (i >= 0) { e.renderer.SetBlendShapeWeight(i, e.previewRestore); SceneView.RepaintAll(); }
            if (e.previewShape == HemLiftShape && e.extras != null)   // [v7.5]
                foreach (var x in e.extras)
                {
                    int xi = ShapeIndex(x, HemLiftShape);
                    if (xi >= 0) x.SetBlendShapeWeight(xi, e.offValue);
                }
        }

        private void StopAllPreviews()
        {
            if (shapeSyncs == null) return;
            foreach (var e in shapeSyncs) if (e != null) StopPreview(e);
        }

        private void OnSelectionChange()
        {
            var go = Selection.activeGameObject;
            if (go == null) return;
            var d = go.GetComponentInParent<VRCAvatarDescriptor>();
            if (d != null && d != avatar)
            {
                avatar = d;
                AutoDetect(overwrite: true);
                Repaint();
            }
        }

        private void TryPickAvatar()
        {
            VRCAvatarDescriptor found = null;
            if (Selection.activeGameObject != null) found = Selection.activeGameObject.GetComponentInParent<VRCAvatarDescriptor>();
            if (found == null)
            {
                var all = FindObjectsByType<VRCAvatarDescriptor>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                if (all.Length == 1) found = all[0];
            }
            if (found != null) { avatar = found; AutoDetect(overwrite: true); }
        }

        // =============================================================================
        // [v6] UI 상태 (기능 로직과 무관, 창 표시 전용)
        // =============================================================================

        [SerializeField] private bool foldDetectDetail = false;   // [v6] 감지 상세 · 보조 옵션
        [SerializeField] private bool foldAdvanced = false;       // [v6] 고급 설정 전체
        [SerializeField] private bool foldMenu = true;            // [v6] 고급 > 메뉴
        [SerializeField] private bool foldCloth = false;          // [v6] 고급 > 바지 퇴장
        [SerializeField] private bool foldTiming = false;         // [v6] 고급 > 타이밍 / 바운스
        [SerializeField] private bool foldPhysBone = false;       // [v6] 고급 > PhysBone
        [SerializeField] private bool foldSound = false;          // [v6] 고급 > 사운드
        [SerializeField] private bool foldGrab = false;           // [v6] 고급 > 잡아내리기
        [SerializeField] private bool foldShapeSync = false;      // [v7] 고급 > 다른 메쉬 셰이프키
        [SerializeField] private bool foldOutput = false;         // [v6] 고급 > 출력 / 통합

        // [v6] 마지막 생성 결과 (창 안 결과 패널용)
        private enum ResultKind { None, Success, Warning, Failure }
        private ResultKind lastResult = ResultKind.None;
        private string lastResultTitle = "";
        private readonly List<string> lastResultLines = new List<string>();
        private string lastResultTime = "";
        private string lastVerifyLog = "";
        private bool lastVerifyOk = true;
        private AnimatorController lastController;

        /// <summary>[v6] 사운드를 실제로 만들지 여부. 체크 해제 또는 클립이 비어 있으면 사운드 관련 부분만 건너뜀</summary>
        private bool SoundActive => useSound && soundClip != null;

        // ---- [v6] 타이밍/바운스 프리셋 ----
        private struct FeelPreset
        {
            public string name;
            public float totalDuration, clothingPortion, popStartNormalized, releaseBlendTime;
            public float overshoot, bounceStrength, kickAngle;
            public int bounceCount;
        }

        private static readonly FeelPreset[] FeelPresets =
        {
            new FeelPreset { name = "부드럽게", totalDuration = 1.4f, clothingPortion = 0.6f, popStartNormalized = 0.45f, releaseBlendTime = 0.4f,
                             overshoot = 0.08f, bounceStrength = 0.3f, bounceCount = 2, kickAngle = 4f },
            new FeelPreset { name = "기본",     totalDuration = 1.1f, clothingPortion = 0.6f, popStartNormalized = 0.45f, releaseBlendTime = 0.3f,
                             overshoot = 0.18f, bounceStrength = 0.45f, bounceCount = 3, kickAngle = 8f },   // v5 기본값과 동일
            new FeelPreset { name = "탱탱하게", totalDuration = 1.0f, clothingPortion = 0.55f, popStartNormalized = 0.4f, releaseBlendTime = 0.3f,
                             overshoot = 0.3f, bounceStrength = 0.6f, bounceCount = 4, kickAngle = 14f },
        };

        private void ApplyPreset(FeelPreset p)
        {
            Undo.RecordObject(this, "Pop Toggle Preset");
            totalDuration = p.totalDuration;
            clothingPortion = p.clothingPortion;
            popStartNormalized = p.popStartNormalized;
            releaseBlendTime = p.releaseBlendTime;
            overshoot = p.overshoot;
            bounceStrength = p.bounceStrength;
            bounceCount = p.bounceCount;
            kickAngle = p.kickAngle;
        }

        private bool MatchesPreset(FeelPreset p)
        {
            bool Eq(float a, float b) => Mathf.Abs(a - b) < 0.0005f;
            return Eq(totalDuration, p.totalDuration) && Eq(clothingPortion, p.clothingPortion) &&
                   Eq(popStartNormalized, p.popStartNormalized) && Eq(releaseBlendTime, p.releaseBlendTime) &&
                   Eq(overshoot, p.overshoot) && Eq(bounceStrength, p.bounceStrength) &&
                   bounceCount == p.bounceCount && Eq(kickAngle, p.kickAngle);
        }

        // ---- [v6] 아이콘 (Unity 내장 아이콘, 한 번만 로드) ----
        private enum CheckState { Ok, Info, Warn, Error }
        private static GUIContent iconOk, iconInfo, iconWarn, iconError;
        private static GUIStyle wrapLabel, titleStyle;

        private static void EnsureStyles()
        {
            if (iconOk == null)
            {
                iconOk = EditorGUIUtility.IconContent("TestPassed");
                iconInfo = EditorGUIUtility.IconContent("console.infoicon.sml");
                iconWarn = EditorGUIUtility.IconContent("console.warnicon.sml");
                iconError = EditorGUIUtility.IconContent("console.erroricon.sml");
            }
            if (wrapLabel == null) wrapLabel = new GUIStyle(EditorStyles.label) { wordWrap = true, richText = true };
            if (titleStyle == null) titleStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 13 };
        }

        private static GUIContent IconOf(CheckState s)
        {
            switch (s)
            {
                case CheckState.Ok: return iconOk;
                case CheckState.Warn: return iconWarn;
                case CheckState.Error: return iconError;
                default: return iconInfo;
            }
        }

        /// <summary>[v6] 체크리스트 한 줄: [아이콘] 제목  설명</summary>
        private static void CheckRow(CheckState state, string title, string detail = null)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label(IconOf(state), GUILayout.Width(18), GUILayout.Height(18));
                string text = string.IsNullOrEmpty(detail) ? $"<b>{title}</b>" : $"<b>{title}</b>  <color=#888888>{detail}</color>";
                GUILayout.Label(text, wrapLabel);
            }
        }

        // =============================================================================
        // GUI   [v6] 기본 설정 / 고급 설정 구조로 재배치. 각 필드가 바꾸는 값과 기능 로직은 v5와 동일
        // =============================================================================

        private void OnGUI()
        {
            EnsureStyles();
            scroll = EditorGUILayout.BeginScrollView(scroll);

            EditorGUILayout.LabelField("Pop Toggle Generator  v7.11", titleStyle);   // [v7]
            EditorGUILayout.Space(2);

            // =============== [v6] 기본 설정 ===============
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField("기본 설정", EditorStyles.boldLabel);

                EditorGUI.BeginChangeCheck();
                avatar = (VRCAvatarDescriptor)EditorGUILayout.ObjectField(new GUIContent("아바타", "Hierarchy에서 아바타를 클릭하면 자동으로 지정되고 감지됩니다."), avatar, typeof(VRCAvatarDescriptor), true);
                if (EditorGUI.EndChangeCheck() && avatar != null) AutoDetect(overwrite: true);

                bodyPart = (Transform)EditorGUILayout.ObjectField(new GUIContent("Body Part", "메쉬 또는 본. 메쉬를 넣으면 웨이트를 읽어 루트 본을 자동으로 찾습니다."), bodyPart, typeof(Transform), true);
                CandidatePopup(bodyCandidates, ref bodyPart);

                clothing = (Transform)EditorGUILayout.ObjectField(new GUIContent("Clothing (바지)", "바지 (Renderer가 있는 오브젝트)"), clothing, typeof(Transform), true);
                CandidatePopup(clothCandidates, ref clothing);
                RefreshResolveIfNeeded();

                if (avatar == null && bodyPart != null) avatar = bodyPart.GetComponentInParent<VRCAvatarDescriptor>();

                mainLabel = EditorGUILayout.TextField(new GUIContent("메인 토글 이름", "Expression 메뉴에 보이는 이름. Hierarchy 오브젝트 이름도 같아집니다."), mainLabel);

                using (new EditorGUILayout.HorizontalScope())
                using (new EditorGUI.DisabledScope(avatar == null))
                {
                    if (GUILayout.Button("다시 감지")) AutoDetect(overwrite: true);
                    if (GUILayout.Button("진단 로그 복사")) DumpDiagnostics();
                }
            }

            // =============== [v6] 생성 버튼 (상단) ===============
            DrawGenerateButtons();

            // =============== [v6] 감지 결과 체크리스트 ===============
            DrawDetectChecklist();

            // =============== [v6] 동작 느낌 프리셋 ===============
            DrawPresetRow();

            // =============== [v6] 생성 결과 패널 ===============
            DrawResultPanel();

            // =============== [v6] 감지 상세 · 보조 옵션 (v5의 정보 박스 / 셰이프키 선택 등) ===============
            foldDetectDetail = EditorGUILayout.Foldout(foldDetectDetail, "감지 상세 · 보조 옵션 (셰이프키, Slide Target, 강제 표시)", true);
            if (foldDetectDetail)
            {
                using (new EditorGUI.IndentLevelScope())
                {
                    EditorGUILayout.LabelField("Body Part", EditorStyles.miniBoldLabel);
                    DrawBodyInfo();
                    EditorGUILayout.LabelField("Clothing", EditorStyles.miniBoldLabel);
                    DrawClothInfo();
                    if (!string.IsNullOrEmpty(detectReport)) EditorGUILayout.HelpBox(detectReport, MessageType.None);
                }
            }

            EditorGUILayout.Space(6);

            // =============== [v6] 고급 설정 (접힘) ===============
            foldAdvanced = EditorGUILayout.Foldout(foldAdvanced, "고급 설정", true, EditorStyles.foldoutHeader);
            if (foldAdvanced)
            {
                using (new EditorGUI.IndentLevelScope())
                {
                    DrawAdvancedMenu();
                    DrawAdvancedCloth();
                    DrawAdvancedTiming();
                    DrawAdvancedPhysBone();
                    DrawAdvancedSound();
                    DrawAdvancedGrab();
                    DrawAdvancedShapeSync();   // [v7]
                    DrawAdvancedOutput();
                }
            }

            EditorGUILayout.Space(6);
            EditorGUILayout.HelpBox("공개 인스턴스에서는 사용하지 마세요. 메인 토글은 기본 OFF, 잡아내리기 허용은 접속할 때마다 OFF로 시작합니다.", MessageType.None);

            EditorGUILayout.EndScrollView();
        }

        // -----------------------------------------------------------------------------
        // [v6] 생성 버튼
        // -----------------------------------------------------------------------------
        private void DrawGenerateButtons()
        {
            EditorGUILayout.Space(4);
            bool can = CanGenerate(out var reason);

            var prevBg = GUI.backgroundColor;
            using (new EditorGUI.DisabledScope(avatar == null))
            {
                GUI.backgroundColor = new Color(0.55f, 0.85f, 0.6f);
                if (GUILayout.Button(new GUIContent("딸깍! 자동 감지 + 생성", "비어 있는 대상만 자동으로 채우고 바로 생성합니다."), GUILayout.Height(40)))
                {
                    // [v6] GUI 이벤트 도중 레이아웃이 바뀌지 않도록 다음 틱에 실행 (동작은 v5와 동일)
                    EditorApplication.delayCall += () =>
                    {
                        if (this == null) return;
                        AutoDetect(overwrite: false);
                        RefreshResolve();
                        if (CanGenerate(out var why)) Generate();
                        else SetResultFailure("생성할 수 없습니다", why);
                        Repaint();
                    };
                }
            }
            GUI.backgroundColor = prevBg;

            using (new EditorGUI.DisabledScope(!can))
            {
                if (GUILayout.Button("현재 설정으로 생성 / 갱신", GUILayout.Height(24)))
                {
                    EditorApplication.delayCall += () =>
                    {
                        if (this == null) return;
                        Generate();
                        Repaint();
                    };
                }
            }
            if (!can) EditorGUILayout.HelpBox(reason, MessageType.Warning);
        }

        // -----------------------------------------------------------------------------
        // [v6] 감지 결과 체크리스트
        // -----------------------------------------------------------------------------
        private void DrawDetectChecklist()
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField("감지 결과", EditorStyles.boldLabel);

                // 아바타
                if (avatar == null) { CheckRow(CheckState.Error, "아바타 없음", "Hierarchy에서 아바타를 클릭하세요"); return; }
                CheckRow(CheckState.Ok, "아바타", avatar.name);

                // Body Part
                if (bodyPart == null)
                    CheckRow(CheckState.Error, "Body Part 못 찾음", "직접 지정하거나 '진단 로그 복사'");
                else if (bodyInfo == null)
                    CheckRow(CheckState.Info, "Body Part", bodyPart.name);
                else if (!string.IsNullOrEmpty(bodyInfo.error))
                    CheckRow(CheckState.Error, "Body Part 해석 실패", bodyInfo.error);
                else
                {
                    string cov = bodyInfo.coverage >= 0f ? $", 웨이트 {bodyInfo.coverage * 100f:0}%" : "";
                    string kind = bodyInfo.renderer != null ? (bodyInfo.separate ? ", 별도 메쉬" : ", 본체 일체형") : "";
                    string cand = bodyCandidates.Count > 1 ? $"  (후보 {bodyCandidates.Count}개)" : "";
                    CheckRow(bodyInfo.warnings.Count > 0 ? CheckState.Warn : CheckState.Ok, "Body Part 찾음",
                        $"{bodyPart.name} → 본 {string.Join(", ", bodyInfo.bones.Select(b => b.name))}{cov}{kind}{cand}");
                    foreach (var w in bodyInfo.warnings) CheckRow(CheckState.Warn, "주의", w);

                    // 메쉬 표시 상태
                    var rend = bodyInfo.renderer;
                    if (rend == null)
                        CheckRow(CheckState.Warn, "구동 메쉬 못 찾음", "스케일만 적용됩니다");
                    else if (!rend.enabled || !rend.gameObject.activeInHierarchy)
                        CheckRow(forceVisibleWhileRevealed ? CheckState.Info : CheckState.Warn, "메쉬가 지금 꺼져 있음",
                            forceVisibleWhileRevealed ? "벗을 때 자동으로 켜집니다 (강제 표시 ON)" : "강제 표시가 OFF라 등장해도 안 보일 수 있습니다");

                    // 기존 PhysBone
                    var existing = FindRelatedPhysBones(bodyInfo.bones[0]);
                    bool willAdd = WillAddOwnPhysBone(existing);
                    if (existing.Count > 0)
                        CheckRow(CheckState.Info, $"기존 PhysBone {existing.Count}개 있음",
                            "건드리지 않음" + (willAdd ? " · 전용 출렁임 PhysBone 추가" : " · 출렁임 메뉴 생성 안 함"));
                    else
                        CheckRow(CheckState.Info, "기존 PhysBone 없음", willAdd ? "전용 출렁임 PhysBone을 만듭니다" : "PhysBone을 만들지 않습니다");
                }

                // Clothing
                if (clothing == null)
                    CheckRow(CheckState.Error, "Clothing 못 찾음", "직접 지정하거나 '진단 로그 복사'");
                else if (clothInfo == null || clothInfo.renderer == null)
                    CheckRow(CheckState.Error, "Clothing에 Renderer 없음", clothing.name);
                else
                {
                    string cand = clothCandidates.Count > 1 ? $"  (후보 {clothCandidates.Count}개)" : "";
                    CheckRow(CheckState.Ok, "Clothing 찾음", clothing.name + cand);
                    switch (clothInfo.mode)
                    {
                        case SlideMode.BlendShape: CheckRow(CheckState.Ok, "바지 내림 셰이프키", $"'{clothBlendShape}' 사용 (가장 자연스러움)"); break;
                        case SlideMode.Transform: CheckRow(CheckState.Ok, "바지 내림 방식", "Transform 슬라이드" + (clothInfo.slideTransform != null ? $" ({clothInfo.slideTransform.name})" : "")); break;
                        case SlideMode.FadeOnly: CheckRow(CheckState.Info, "바지 내림 방식", "Fade만 사용"); break;
                        default: CheckRow(CheckState.Warn, "바지 내림 방식", "셰이프키/Slide Target 없음 → Fade만 동작 ('감지 상세'에서 지정 가능)"); break;
                    }
                }

                // 잡아내리기 (Hips)
                if (buildGrab)
                {
                    GetHumanoidBones(out var hips);
                    if (hips != null) CheckRow(CheckState.Ok, "잡아내리기", $"Hips 찾음 ({hips.name})");
                    else CheckRow(CheckState.Error, "잡아내리기: Hips 없음", "Humanoid 아바타가 필요합니다. 고급 설정에서 기능을 끌 수 있습니다");
                }

                // 사운드
                if (!useSound) CheckRow(CheckState.Info, "사운드", "사용 안 함");
                else if (soundClip == null) CheckRow(CheckState.Info, "사운드 클립 없음", "사운드만 건너뛰고 생성합니다");
                else CheckRow(CheckState.Ok, "사운드", soundClip.name);

                // MA
                bool maInstalled = FindType(MA_MergeAnimator) != null;
                if (maInstalled && useModularAvatar) CheckRow(CheckState.Ok, "Modular Avatar 감지", "비파괴 통합");
                else if (maInstalled) CheckRow(CheckState.Warn, "Modular Avatar 사용 안 함", "Expression 메뉴/파라미터에 직접 등록합니다");
                else CheckRow(CheckState.Warn, "Modular Avatar 미설치", "직접 등록 · FX 병합과 Layer Control 인덱스는 수동");

                // 이미 생성됨?
                if (!string.IsNullOrWhiteSpace(parameterName) && outputRoot.StartsWith("Assets"))
                {
                    string ctrlPath = $"{outputRoot.TrimEnd('/')}/{Sanitize(avatar.name)}_{Sanitize(parameterName)}/{parameterName}_FX.controller";
                    if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrlPath) != null)
                        CheckRow(CheckState.Info, "이미 생성된 적 있음", "생성 버튼을 누르면 기존 것을 갱신합니다");
                }
            }
        }

        // -----------------------------------------------------------------------------
        // [v6] 동작 느낌 프리셋
        // -----------------------------------------------------------------------------
        private void DrawPresetRow()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.PrefixLabel(new GUIContent("등장 느낌", "타이밍/바운스 값을 한 번에 바꿉니다. 세부값은 고급 설정 > 타이밍 / 바운스"));
                foreach (var p in FeelPresets)
                {
                    bool on = MatchesPreset(p);
                    bool clicked = GUILayout.Toggle(on, p.name, EditorStyles.miniButton);
                    if (clicked && !on) ApplyPreset(p);
                }
            }
            if (!FeelPresets.Any(MatchesPreset))
                EditorGUILayout.LabelField(" ", "사용자 지정 값 (고급 설정에서 조절됨)", EditorStyles.miniLabel);
        }

        // -----------------------------------------------------------------------------
        // [v6] 생성 결과 패널
        // -----------------------------------------------------------------------------
        private void DrawResultPanel()
        {
            if (lastResult == ResultKind.None) return;

            var type = lastResult == ResultKind.Success ? MessageType.Info
                     : lastResult == ResultKind.Warning ? MessageType.Warning
                     : MessageType.Error;
            var sb = new StringBuilder();
            sb.AppendLine($"{lastResultTitle}   ({lastResultTime})");
            foreach (var l in lastResultLines) sb.AppendLine("· " + l);
            EditorGUILayout.HelpBox(sb.ToString().TrimEnd(), type);

            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(lastVerifyLog)))
                    if (GUILayout.Button("전체 검증 로그 복사", EditorStyles.miniButton))
                        EditorGUIUtility.systemCopyBuffer = lastVerifyLog;
                if (GUILayout.Button("Console 열기", EditorStyles.miniButton))
                    EditorApplication.ExecuteMenuItem("Window/General/Console");
                using (new EditorGUI.DisabledScope(lastController == null))
                    if (GUILayout.Button("FX 컨트롤러 보기", EditorStyles.miniButton))
                    {
                        Selection.activeObject = lastController;
                        EditorGUIUtility.PingObject(lastController);
                    }
                if (GUILayout.Button("닫기", EditorStyles.miniButton, GUILayout.Width(44)))
                    lastResult = ResultKind.None;
            }
        }

        private void SetResultFailure(string title, string detail)
        {
            lastResult = ResultKind.Failure;
            lastResultTitle = title;
            lastResultLines.Clear();
            if (!string.IsNullOrEmpty(detail)) lastResultLines.Add(detail);
            lastResultTime = DateTime.Now.ToString("HH:mm:ss");
            lastVerifyLog = "";
            lastController = null;
        }

        /// <summary>[v6] Generate 성공 후 요약 작성 (읽기만 함, 생성물은 변경하지 않음)</summary>
        private void SetResultSuccess(Ctx ctx, AnimatorController controller, string folder, bool usedMA)
        {
            lastResult = lastVerifyOk ? ResultKind.Success : ResultKind.Warning;
            lastResultTitle = lastVerifyOk ? "생성 완료 · 검증 정상" : "생성 완료 · 검증에서 문제 발견 (로그 확인)";
            lastResultLines.Clear();
            lastResultTime = DateTime.Now.ToString("HH:mm:ss");
            lastController = controller;

            if (controller != null)
                lastResultLines.Add($"FX 레이어 {controller.layers.Length}개: {string.Join(", ", controller.layers.Select(l => l.name))}");
            var toggles = GetMenuToggles(ctx.pbPaths.Count > 0);
            lastResultLines.Add($"메뉴 토글 {toggles.Count}개: {string.Join(", ", toggles.Select(t => t.label))}");
            var defs = GetParamDefs();
            int bits = defs.Sum(d => d.sync == SyncKind.Bool ? 1 : d.sync == SyncKind.NotSynced ? 0 : 8);
            lastResultLines.Add($"파라미터 {defs.Count}개 (동기화 {bits} bit)");
            lastResultLines.Add($"바지 퇴장: {ctx.slideMode}" + (ctx.slideMode == SlideMode.BlendShape ? $" ('{ctx.blendShape}')" : ""));
            lastResultLines.Add("사운드: " + (SoundActive ? soundClip.name : useSound ? "클립 없음 → 건너뜀" : "사용 안 함"));
            lastResultLines.Add("잡아내리기: " + (buildGrab ? "생성" : "사용 안 함"));
            if (ctx.variantHidePaths.Count > 0)   // [v7.11]
                lastResultLines.Add(ctx.alt != null
                    ? $"다른 버전: 원래 기믹 전환 따라감 ('{ctx.alt.param}' → {ctx.alt.altObject.name}, {ctx.alt.source})"
                    : $"다른 버전: 벗은 동안 숨김 ({string.Join(", ", ctx.variantHidePaths.Select(x => x.Split('/').Last()))}) · 전환 토글은 못 찾음");
            if (ctx.shapeSyncs.Count > 0)   // [v7]
                lastResultLines.Add("같이 조절할 셰이프키: " + string.Join(", ", ctx.shapeSyncs.Select(x => $"{x.path.Split('/').Last()}.{x.shape} ({x.off:0}→{x.on:0})")));
            lastResultLines.Add(usedMA ? "통합: Modular Avatar (비파괴)" : "통합: 직접 등록 → FX 레이어 수동 병합 필요 (Console 참고)");
            lastResultLines.Add($"출력 폴더: {folder}");
        }

        // -----------------------------------------------------------------------------
        // [v6] 고급 설정 하위 섹션 (내용은 v5 필드 그대로, 위치만 이동)
        // -----------------------------------------------------------------------------
        private void DrawAdvancedMenu()
        {
            foldMenu = EditorGUILayout.Foldout(foldMenu, "메뉴 · 파라미터 · 아이콘", true);
            if (!foldMenu) return;
            using (new EditorGUI.IndentLevelScope())
            {
                parameterName = EditorGUILayout.TextField(new GUIContent("파라미터 이름", "Expression Parameter 이름의 접두사 (기본 BodyPop)"), parameterName);
                mainSaved = EditorGUILayout.Toggle(new GUIContent("벗은 상태 저장", "켜면 아바타를 다시 불러와도 메인 토글 상태가 유지됩니다. 기본 OFF"), mainSaved);

                installMode = (MenuInstallMode)EditorGUILayout.Popup("설치 위치", (int)installMode,
                    new[] { "루트 메뉴", "Expression Menu 에셋 지정", "기존 MA 메뉴 오브젝트 아래" });
                if (installMode == MenuInstallMode.ExpressionMenuAsset)
                    installTargetMenu = (VRCExpressionsMenu)EditorGUILayout.ObjectField("    대상 메뉴 에셋", installTargetMenu, typeof(VRCExpressionsMenu), false);
                if (installMode == MenuInstallMode.UnderMAMenuObject)
                    installParentObject = (Transform)EditorGUILayout.ObjectField(new GUIContent("    대상 MA 메뉴 오브젝트", "MA Menu Item(SubMenu, Children) 이 붙은 오브젝트"), installParentObject, typeof(Transform), true);

                groupInSubmenu = EditorGUILayout.Toggle("하위 메뉴로 묶기", groupInSubmenu);
                if (groupInSubmenu) LabelIconRow("하위 메뉴", ref submenuLabel, ref submenuIcon);

                EditorGUILayout.LabelField("토글 이름 / 아이콘", EditorStyles.miniBoldLabel);
                LabelIconRow("메인", ref mainLabel, ref mainIcon);
                using (new EditorGUI.DisabledScope(!buildGrab)) LabelIconRow("잡아내리기", ref grabLabel, ref grabIcon);
                using (new EditorGUI.DisabledScope(!SoundActive)) LabelIconRow("사운드", ref soundLabel, ref soundIcon);
                LabelIconRow("출렁임", ref jiggleLabel, ref jiggleIcon);
            }
        }

        private void DrawAdvancedCloth()
        {
            foldCloth = EditorGUILayout.Foldout(foldCloth, "바지 퇴장", true);
            if (!foldCloth) return;
            using (new EditorGUI.IndentLevelScope())
            {
                slideDistance = EditorGUILayout.Slider(new GUIContent("슬라이드 거리 (m)", "Transform 모드에서 완전히 내렸을 때 이동 거리. 셰이프키 모드에서는 100%"), slideDistance, 0f, 1.5f);
                useFade = EditorGUILayout.Toggle("페이드 아웃", useFade);
                using (new EditorGUI.DisabledScope(!useFade))
                {
                    fadeStartRatio = EditorGUILayout.Slider("페이드 시작 지점", fadeStartRatio, 0f, 0.95f);
                    colorProperty = EditorGUILayout.TextField(new GUIContent("색상 속성 이름", "머티리얼의 Color 속성 (Color Property). 보통 _Color"), colorProperty);
                }
                clothReturnBlend = EditorGUILayout.Slider("다시 입을 때 전환 (초)", clothReturnBlend, 0f, 1f);
            }
        }

        private void DrawAdvancedTiming()
        {
            foldTiming = EditorGUILayout.Foldout(foldTiming, "타이밍 / 바운스", true);
            if (!foldTiming) return;
            using (new EditorGUI.IndentLevelScope())
            {
                EditorGUILayout.LabelField("타이밍", EditorStyles.miniBoldLabel);
                totalDuration = EditorGUILayout.Slider("전체 길이 (초)", totalDuration, 0.3f, 3f);
                clothingPortion = EditorGUILayout.Slider("바지 퇴장 비율", clothingPortion, 0.1f, 0.9f);
                popStartNormalized = EditorGUILayout.Slider("등장 시작 시점", popStartNormalized, 0f, 0.9f);
                releaseBlendTime = EditorGUILayout.Slider(new GUIContent("등장 후 제어 해제 (초)", "등장이 끝난 뒤 이 툴의 레이어가 물러나는 시간. 이후엔 기존 MA 기능(크기/발기 등)이 우선"), releaseBlendTime, 0f, 1f);

                EditorGUILayout.LabelField("바운스", EditorStyles.miniBoldLabel);
                overshoot = EditorGUILayout.Slider("오버슈트", overshoot, 0f, 0.6f);
                bounceStrength = EditorGUILayout.Slider("바운스 강도 (감쇠)", bounceStrength, 0f, 0.9f);
                bounceCount = EditorGUILayout.IntSlider("바운스 횟수", bounceCount, 1, 6);
                kickAngle = EditorGUILayout.Slider("회전 킥 (도)", kickAngle, 0f, 30f);
            }
        }

        private void DrawAdvancedPhysBone()
        {
            foldPhysBone = EditorGUILayout.Foldout(foldPhysBone, "PhysBone (출렁임)", true);
            if (!foldPhysBone) return;
            using (new EditorGUI.IndentLevelScope())
            {
                physBoneMode = (PhysBoneMode)EditorGUILayout.Popup("이 툴 PhysBone", (int)physBoneMode,
                    new[] { "기존 PhysBone 있으면 추가 안 함 (권장)", "항상 추가 (기존과 별개)", "추가 안 함" });
                if (bodyInfo != null && string.IsNullOrEmpty(bodyInfo.error))
                {
                    // [v5] 기존 PhysBone은 표시만 하고 절대 제어하지 않음
                    var existing = FindRelatedPhysBones(bodyInfo.bones[0]);
                    bool willAdd = WillAddOwnPhysBone(existing);
                    EditorGUILayout.HelpBox(
                        (existing.Count > 0 ? $"기존 PhysBone {existing.Count}개: {string.Join(", ", existing.Select(p => p.name))}\n→ 이 툴은 기존 PhysBone을 건드리지 않습니다 (출렁임 토글과 무관하게 항상 동작).\n" : "기존 PhysBone 없음\n") +
                        (willAdd ? $"→ 이 툴 전용 PhysBone을 '{JiggleHolderName}' 오브젝트에 만들고, 출렁임 토글은 그것만 제어합니다."
                                 : "→ 이 툴 PhysBone을 만들지 않습니다. 출렁임 메뉴도 생성하지 않습니다."),
                        MessageType.None);

                    // [v5] v3/v4가 본에 직접 추가했던 PhysBone 정리 버튼
                    var onBone = bodyInfo.bones[0].GetComponent<VRCPhysBone>();
                    if (onBone != null && GUILayout.Button($"'{bodyInfo.bones[0].name}'에 직접 붙은 PhysBone 제거 (v3/v4가 추가한 경우)"))
                    {
                        if (EditorUtility.DisplayDialog("PhysBone 제거",
                            $"'{bodyInfo.bones[0].name}' 오브젝트에 붙은 VRCPhysBone을 제거합니다.\n원래 아바타/에셋에 있던 PhysBone이라면 제거하지 마세요.", "제거", "취소"))
                            Undo.DestroyObjectImmediate(onBone);
                        GUIUtility.ExitGUI();   // [v6] 다이얼로그 후 레이아웃 오류 방지
                    }
                }
                bool pbSettingsUsed = physBoneMode != PhysBoneMode.None;
                using (new EditorGUI.DisabledScope(!pbSettingsUsed))
                {
                    pbPull = EditorGUILayout.Slider(new GUIContent("당김 (Pull)"), pbPull, 0f, 1f);
                    pbSpring = EditorGUILayout.Slider(new GUIContent("탄성 (Spring / Momentum)"), pbSpring, 0f, 1f);
                    pbStiffness = EditorGUILayout.Slider(new GUIContent("강성 (Stiffness)"), pbStiffness, 0f, 1f);
                    pbImmobile = EditorGUILayout.Slider(new GUIContent("이동 둔감 (Immobile)", "아바타가 걸을 때 덜 흔들리게"), pbImmobile, 0f, 1f);
                    pbMaxAngle = EditorGUILayout.Slider(new GUIContent("최대 각도 (Max Angle)"), pbMaxAngle, 0f, 180f);
                    pbEndpointLength = EditorGUILayout.Slider(new GUIContent("끝점 길이 (Endpoint)"), pbEndpointLength, 0f, 0.3f);
                }
                pbEnableNormalized = EditorGUILayout.Slider("활성 시점 (등장 구간 대비)", pbEnableNormalized, 0f, 1f);
            }
        }

        private void DrawAdvancedSound()
        {
            foldSound = EditorGUILayout.Foldout(foldSound, "사운드", true);
            if (!foldSound) return;
            using (new EditorGUI.IndentLevelScope())
            {
                useSound = EditorGUILayout.Toggle("사운드 사용", useSound);
                using (new EditorGUI.DisabledScope(!useSound))
                {
                    soundClip = (AudioClip)EditorGUILayout.ObjectField(new GUIContent("클립", "비워 두면 사운드만 건너뛰고 생성합니다."), soundClip, typeof(AudioClip), false);
                    soundVolume = EditorGUILayout.Slider("볼륨", soundVolume, 0f, 1f);
                    soundMaxDistance = EditorGUILayout.Slider("최대 거리 (m)", soundMaxDistance, 0.5f, 20f);
                }
            }
        }

        private void DrawAdvancedGrab()
        {
            foldGrab = EditorGUILayout.Foldout(foldGrab, "다른 사람 잡아내리기 (Contact)", true);
            if (!foldGrab) return;
            using (new EditorGUI.IndentLevelScope())
            {
                buildGrab = EditorGUILayout.Toggle("기능 생성", buildGrab);
                using (new EditorGUI.DisabledScope(!buildGrab))
                {
                    waistOffsetUp = EditorGUILayout.Slider("허리춤 높이 (Hips 위, m)", waistOffsetUp, -0.1f, 0.3f);
                    waistRadius = EditorGUILayout.Slider("허리춤 접촉 반경 (m)", waistRadius, 0.05f, 0.4f);
                    pullZoneOffsetDown = EditorGUILayout.Slider("당김 목표 (Hips 아래, m)", pullZoneOffsetDown, 0.1f, 1f);
                    pullZoneRadius = EditorGUILayout.Slider("당김 판정 반경 (m)", pullZoneRadius, 0.1f, 1f);
                    pullMaxRatio = EditorGUILayout.Slider("당길 때 최대 내림 비율", pullMaxRatio, 0.1f, 1f);
                    dropThreshold = EditorGUILayout.Slider("완전히 벗겨지는 당김 값", dropThreshold, 0.3f, 1f);
                    releaseThreshold = EditorGUILayout.Slider("놓았다고 판단하는 당김 값", releaseThreshold, 0f, 0.3f);
                    allowSelfContact = EditorGUILayout.Toggle("본인 손 허용 (테스트용)", allowSelfContact);
                    EditorGUILayout.HelpBox("런타임에서 메뉴의 잡아내리기 토글을 켜야 동작합니다. 저장되지 않아 접속할 때마다 OFF로 시작합니다.", MessageType.None);
                }
            }
        }

        // [v7] 벗을 때 다른 메쉬 셰이프키 같이 조절
        private void DrawAdvancedShapeSync()
        {
            if (shapeSyncs == null) shapeSyncs = new List<ShapeSyncEntry>();
            string title = "벗을 때 다른 메쉬 셰이프키 같이 조절" + (shapeSyncs.Count > 0 ? $" ({shapeSyncs.Count})" : "");
            foldShapeSync = EditorGUILayout.Foldout(foldShapeSync, title, true);
            if (!foldShapeSync) return;
            using (new EditorGUI.IndentLevelScope())
            {
                EditorGUILayout.HelpBox("예) 상의가 바지 위를 덮을 때, 상의의 밑단 들어올림 셰이프키를 벗을 때만 올립니다.\n바지가 내려가는 동안 부드럽게 바뀌고, 다시 입으면 '입었을 때 값'으로 돌아옵니다.", MessageType.None);
                int remove = -1;
                for (int i = 0; i < shapeSyncs.Count; i++)
                {
                    var e = shapeSyncs[i];
                    using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                    {
                        using (new EditorGUILayout.HorizontalScope())
                        {
                            e.renderer = (SkinnedMeshRenderer)EditorGUILayout.ObjectField(new GUIContent($"메쉬 {i + 1}", "셰이프키를 바꿀 메쉬 (예: 상의)"), e.renderer, typeof(SkinnedMeshRenderer), true);
                            if (GUILayout.Button("삭제", EditorStyles.miniButton, GUILayout.Width(44))) remove = i;
                        }
                        if (e.renderer == null) continue;
                        if (avatar != null && !e.renderer.transform.IsChildOf(avatar.transform))
                            EditorGUILayout.HelpBox("아바타 하위의 메쉬가 아니라서 생성 시 건너뜁니다.", MessageType.Warning);
                        // [v7.1] 셰이프키 자동 생성
                        bool noShapes = e.renderer.sharedMesh == null || e.renderer.sharedMesh.blendShapeCount == 0;
                        if (noShapes) e.showGen = true;
                        e.showGen = EditorGUILayout.Foldout(e.showGen, "걷어 올림 셰이프키 자동 생성" + (noShapes ? " (셰이프키 없음)" : ""), true);
                        if (e.showGen)
                        {
                            using (new EditorGUI.IndentLevelScope())
                            {
                                EditorGUI.BeginChangeCheck();
                                // [v7.4] 밑단만 접어 올림: 올릴 높이 아래 천만 움직이고 위쪽은 그대로
                                e.liftCm = EditorGUILayout.Slider(new GUIContent("올릴 높이 (cm)", "밑단을 이만큼 위로 접어 올립니다. 그 위쪽 상의는 움직이지 않습니다"), e.liftCm, 1f, 50f);
                                e.rollCm = EditorGUILayout.Slider(new GUIContent("접힌 부분 두께 (cm)", "접혀 올라간 천이 모이는 폭"), e.rollCm, 0.5f, 10f);
                                if (e.rollCm > e.liftCm) e.rollCm = e.liftCm;
                                // [v7.7] 모양
                                e.hemShape = EditorGUILayout.Popup(new GUIContent("모양", "일자: 밑단 전체를 같은 높이로 / 가운데 아치: 가운데만 둥글게 걷어 올림"), e.hemShape, new[] { new GUIContent("일자"), new GUIContent("가운데 아치") });
                                if (e.hemShape == 1) e.archWidthCm = EditorGUILayout.Slider(new GUIContent("아치 폭 (cm)", "걷어 올라가는 부분의 전체 폭. 양옆 바깥은 그대로"), e.archWidthCm, 8f, 70f);
                                e.frontOnly = EditorGUILayout.Toggle(new GUIContent("앞쪽만", "켜면 뒤쪽 밑단은 그대로 둡니다"), e.frontOnly);
                                e.forwardCm = EditorGUILayout.Slider(new GUIContent("앞으로 걷히는 정도 (cm)", "걷힌 천이 몸 앞쪽으로 들리는 정도"), e.forwardCm, 0f, 10f);
                                // [v7.2] 미리보기 중이면 슬라이더를 놓을 때 다시 만들기
                                if (EditorGUI.EndChangeCheck() && e.preview && e.shape == HemLiftShape) e.regenPending = true;
                                if (e.regenPending && GUIUtility.hotControl == 0)
                                {
                                    e.regenPending = false;
                                    StopPreview(e);
                                    if (CreateHemLiftShape(e, quiet: true)) StartPreview(e);
                                    GUIUtility.ExitGUI();
                                }
                                // [v7.5] 같이 올릴 메쉬 (단추 등 따로 된 메쉬)
                                if (e.extras == null) e.extras = new List<SkinnedMeshRenderer>();
                                EditorGUILayout.LabelField(new GUIContent("같이 올릴 메쉬 (단추 등)", "상의와 따로 된 단추·장식 메쉬. 상의와 같은 선으로 함께 접혀 올라갑니다. 처음 만들 때 자동으로 찾아 채웁니다"), EditorStyles.miniBoldLabel);
                                int xRemove = -1;
                                for (int xi = 0; xi < e.extras.Count; xi++)
                                    using (new EditorGUILayout.HorizontalScope())
                                    {
                                        e.extras[xi] = (SkinnedMeshRenderer)EditorGUILayout.ObjectField(e.extras[xi], typeof(SkinnedMeshRenderer), true);
                                        if (GUILayout.Button("빼기", EditorStyles.miniButton, GUILayout.Width(40))) xRemove = xi;
                                    }
                                if (xRemove >= 0) e.extras.RemoveAt(xRemove);
                                using (new EditorGUILayout.HorizontalScope())
                                {
                                    if (GUILayout.Button("+ 추가", EditorStyles.miniButton)) e.extras.Add(null);
                                    if (GUILayout.Button("자동 찾기", EditorStyles.miniButton))
                                        foreach (var c in FindCompanionMeshes(e.renderer)) if (!e.extras.Contains(c)) e.extras.Add(c);
                                }
                                using (new EditorGUI.DisabledScope(e.renderer.sharedMesh == null || avatar == null))
                                    if (GUILayout.Button(new GUIContent("셰이프키 만들기", "원본 FBX는 그대로 두고 복사한 메쉬에 PT_HemLift 키를 만듭니다")))
                                    {
                                        StopPreview(e);   // [v7.2]
                                        if (CreateHemLiftShape(e)) { e.shape = HemLiftShape; e.onValue = 100f; e.offValue = 0f; StartPreview(e); }   // [v7.2] 만든 뒤 바로 미리보기
                                        GUIUtility.ExitGUI();
                                    }
                                // [v7.4] 만든 셰이프키 삭제 (원래 메쉬로 되돌리기)
                                var origMesh = FindOriginalMesh(e.renderer, e.originalMesh);
                                bool anyExtraPT = e.extras != null && e.extras.Any(x => ShapeIndex(x, HemLiftShape) >= 0);   // [v7.5]
                                using (new EditorGUI.DisabledScope(origMesh == null && !anyExtraPT))
                                    if (GUILayout.Button(new GUIContent("만든 셰이프키 삭제 (원래 메쉬로)", origMesh == null ? "이 툴이 만든 셰이프키가 없습니다" : $"원래 메쉬 '{origMesh.name}'로 되돌립니다")))
                                    {
                                        StopPreview(e);
                                        RevertHemLift(e, origMesh);
                                        GUIUtility.ExitGUI();
                                    }
                            }
                        }
                        if (e.renderer.sharedMesh == null || e.renderer.sharedMesh.blendShapeCount == 0) continue;
                        EditorGUI.BeginChangeCheck();
                        e.shape = BlendShapePopup("셰이프키", e.renderer, e.shape);
                        if (EditorGUI.EndChangeCheck() && !string.IsNullOrEmpty(e.shape))
                        {
                            int bi = e.renderer.sharedMesh.GetBlendShapeIndex(e.shape);
                            if (bi >= 0) e.offValue = e.renderer.GetBlendShapeWeight(bi);   // 지금 씬 값을 입었을 때 값으로
                        }
                        e.onValue = EditorGUILayout.Slider("벗었을 때 값", e.onValue, 0f, 100f);
                        e.offValue = EditorGUILayout.Slider("입었을 때 값", e.offValue, 0f, 100f);
                        // [v7.2] 씬 미리보기
                        bool pv = EditorGUILayout.Toggle(new GUIContent("씬에서 미리보기", "켜면 씬에서 벗었을 때 모양을 보여 줍니다. 끄면 원래 값으로 돌아갑니다."), e.preview);
                        if (pv && !e.preview) StartPreview(e);
                        else if (!pv && e.preview) StopPreview(e);
                        else ApplyPreview(e);
                    }
                }
                if (remove >= 0) { StopPreview(shapeSyncs[remove]); shapeSyncs.RemoveAt(remove); }   // [v7.2]
                if (GUILayout.Button("+ 메쉬 추가")) shapeSyncs.Add(new ShapeSyncEntry());
                if (shapeSyncs.Count > 0)
                    EditorGUILayout.HelpBox("같은 셰이프키를 다른 토글도 움직이면 이 설정이 그 값을 덮어쓸 수 있습니다.", MessageType.None);
            }
        }

        /// <summary>
        /// [v7.5] 메쉬 하나의 현재 모습(켜져 있는 셰이프키 포함, PT_HemLift 제외)을 월드 좌표로 계산.
        ///  toWorld = 정점별 스키닝 행렬 (메쉬 공간 → 월드). 델타를 메쉬 공간으로 되돌릴 때 사용
        /// </summary>
        private static bool SampleMesh(SkinnedMeshRenderer smr, out Vector3[] world, out Matrix4x4[] toWorld)
        {
            world = null; toWorld = null;
            var src = smr.sharedMesh;
            if (src == null) return false;
            Vector3[] verts;
            try { verts = src.vertices; }
            catch (Exception ex)
            {
                EditorUtility.DisplayDialog("Pop Toggle", $"'{smr.name}' 메쉬 정점을 읽을 수 없습니다. FBX 설정에서 Read/Write를 켜고 다시 시도하세요.\n" + ex.Message, "확인");
                return false;
            }
            int n = verts.Length;
            if (n == 0) return false;

            // [v7.5] 지금 켜져 있는 다른 셰이프키도 반영 (씬에 보이는 모습 기준)
            var dv = new Vector3[n]; var dnTmp = new Vector3[n]; var dtTmp = new Vector3[n];
            for (int si = 0; si < src.blendShapeCount; si++)
            {
                if (src.GetBlendShapeName(si) == HemLiftShape) continue;
                float wgt = smr.GetBlendShapeWeight(si);
                if (Mathf.Abs(wgt) < 0.01f) continue;
                int last = src.GetBlendShapeFrameCount(si) - 1;
                float fw = src.GetBlendShapeFrameWeight(si, last);
                if (Mathf.Abs(fw) < 0.0001f) continue;
                src.GetBlendShapeFrameVertices(si, last, dv, dnTmp, dtTmp);
                float k = wgt / fw;
                for (int i = 0; i < n; i++) verts[i] += dv[i] * k;
            }

            var bones = smr.bones;
            var binds = src.bindposes;
            var bw = src.boneWeights;
            bool skinned = bones != null && bones.Length > 0 && binds != null && binds.Length == bones.Length && bw != null && bw.Length == n;
            Matrix4x4[] boneMats = null;
            if (skinned)
            {
                boneMats = new Matrix4x4[bones.Length];
                for (int i = 0; i < bones.Length; i++)
                    boneMats[i] = bones[i] != null ? bones[i].localToWorldMatrix * binds[i] : smr.transform.localToWorldMatrix;
            }
            Matrix4x4 Add(Matrix4x4 a, Matrix4x4 b, float wt)
            {
                for (int k = 0; k < 16; k++) a[k] += b[k] * wt;
                return a;
            }
            toWorld = new Matrix4x4[n];
            world = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                Matrix4x4 m;
                if (skinned)
                {
                    var w = bw[i];
                    m = new Matrix4x4();
                    if (w.weight0 > 0) m = Add(m, boneMats[w.boneIndex0], w.weight0);
                    if (w.weight1 > 0) m = Add(m, boneMats[w.boneIndex1], w.weight1);
                    if (w.weight2 > 0) m = Add(m, boneMats[w.boneIndex2], w.weight2);
                    if (w.weight3 > 0) m = Add(m, boneMats[w.boneIndex3], w.weight3);
                    if (w.weight0 + w.weight1 + w.weight2 + w.weight3 <= 0f) m = smr.transform.localToWorldMatrix;
                }
                else m = smr.transform.localToWorldMatrix;
                toWorld[i] = m;
                world[i] = m.MultiplyPoint3x4(verts[i]);
            }
            return true;
        }

        /// <summary>
        /// [v7.4] 접어 올리기: 새 밑단선(bottom + lift) 아래의 정점만 새 밑단선 바로 아래 roll 폭으로 모음. 위쪽은 그대로.
        /// [v7.5] 기준 밑단(bottom)을 바깥에서 받음 → 상의와 단추 등 여러 메쉬에 같은 선을 적용
        /// </summary>
        private bool ApplyHemLift(ShapeSyncEntry e, SkinnedMeshRenderer smr, Vector3[] world, Matrix4x4[] toWorld, float bottom, float lift, float roll, Vector3 center, out int moved)   // [v7.7] e: 모양 설정
        {
            var src = smr.sharedMesh;
            int n = world.Length;
            var deltas = new Vector3[n];
            moved = 0;
            // [v7.7] 아바타 기준 좌우/앞 방향
            GetBodyAxes(smr, out var right, out var fwd);   // [v7.8] 루트 회전 대신 다리 본으로 방향 계산
            float halfArch = Mathf.Max(0.01f, e.archWidthCm / 200f);
            for (int i = 0; i < n; i++)
            {
                // [v7.7] 정점 위치(좌우·앞뒤)에 따라 이 자리의 올림 높이 결정
                var local = world[i] - center;
                float xr = Vector3.Dot(local, right), zf = Vector3.Dot(local, fwd);
                float colLift = lift;
                if (e.hemShape == 1)
                {
                    float u = Mathf.Abs(xr) / halfArch;
                    colLift *= u >= 1f ? 0f : Mathf.Sqrt(1f - u * u);   // 반원형 아치: 가운데 최대, 양옆 0
                }
                if (e.frontOnly) colLift *= Mathf.Clamp01((zf + 0.02f) / 0.06f);   // 앞쪽만 (옆선 근처에서 부드럽게)
                if (colLift < 0.003f) continue;
                float colRoll = Mathf.Min(roll, colLift);

                float h = world[i].y - bottom;
                if (h >= colLift) continue;
                if (h < 0f) h = 0f;   // 기준 밑단보다 더 아래 있는 정점(단추 끝 등)도 같이 모음
                float fold = 1f - h / colLift;   // 0(새 밑단선) ~ 1(원래 밑단)
                float newH = colLift - colRoll * fold;
                float up = (bottom + newH) - world[i].y;
                var outDir = new Vector3(world[i].x - center.x, 0f, world[i].z - center.z);
                float t = 1f - Mathf.Clamp01((outDir.magnitude - 0.35f) / 0.15f);   // 소매(팔)는 움직이지 않게
                if (t <= 0f) continue;
                outDir = outDir.sqrMagnitude > 1e-8f ? outDir.normalized : Vector3.zero;
                // [v7.7] 앞으로 걷어 올린 느낌: 접힌 천을 몸 앞쪽으로 들어 줌 (올림 비율만큼)
                float fwdPush = e.forwardCm / 100f * fold * (colLift / Mathf.Max(lift, 1e-4f)) * Mathf.Clamp01(zf / 0.05f + 0.5f);
                var dWorld = Vector3.up * (up * t) + outDir * (0.01f * t) + fwd * (fwdPush * t);
                deltas[i] = toWorld[i].inverse.MultiplyVector(dWorld);
                moved++;
            }

            // 복사본 메쉬: 기존 셰이프키는 유지, PT_HemLift만 새로 (움직일 정점이 없어도 0 키를 만들어 둠)
            var mesh = Object.Instantiate(src);
            mesh.name = src.name.EndsWith("_PT") ? src.name : src.name + "_PT";
            mesh.ClearBlendShapes();
            var dv = new Vector3[n]; var dn = new Vector3[n]; var dt = new Vector3[n];
            for (int si = 0; si < src.blendShapeCount; si++)
            {
                string name = src.GetBlendShapeName(si);
                if (name == HemLiftShape) continue;
                for (int f = 0; f < src.GetBlendShapeFrameCount(si); f++)
                {
                    src.GetBlendShapeFrameVertices(si, f, dv, dn, dt);
                    mesh.AddBlendShapeFrame(name, src.GetBlendShapeFrameWeight(si, f), dv, dn, dt);
                }
            }
            mesh.AddBlendShapeFrame(HemLiftShape, 100f, deltas, null, null);

            string folder = EnsureFolder($"{outputRoot.TrimEnd('/')}/Meshes");
            string path = $"{folder}/{Sanitize(avatar.name)}_{Sanitize(smr.name)}_PT.asset";
            var saved = SaveAsset(mesh, path);

            var oldWeights = new Dictionary<string, float>();
            for (int si = 0; si < src.blendShapeCount; si++) oldWeights[src.GetBlendShapeName(si)] = smr.GetBlendShapeWeight(si);
            Undo.RecordObject(smr, "PopToggle HemLift");
            smr.sharedMesh = saved;
            for (int si = 0; si < saved.blendShapeCount; si++)
            {
                string name = saved.GetBlendShapeName(si);
                smr.SetBlendShapeWeight(si, name != HemLiftShape && oldWeights.TryGetValue(name, out var w0) ? w0 : 0f);
            }
            EditorUtility.SetDirty(smr);
            Debug.Log($"[PopToggle] '{smr.name}'에 {HemLiftShape} 생성 (정점 {moved}개) → {path}", saved);
            return true;
        }

        /// <summary>
        /// [v7.8] 아바타의 좌우(right)/앞(fwd) 방향. 루트 오브젝트 회전은 FBX에 따라 틀어져 있을 수 있어
        ///  Humanoid 왼다리→오른다리(없으면 어깨) 방향으로 계산. 실패하면 아바타 루트 방향
        /// </summary>
        private void GetBodyAxes(SkinnedMeshRenderer fallback, out Vector3 right, out Vector3 fwd)
        {
            right = Vector3.zero;
            var anim = avatar != null ? avatar.GetComponent<Animator>() : null;
            if (anim != null && anim.isHuman)
            {
                var l = anim.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
                var r = anim.GetBoneTransform(HumanBodyBones.RightUpperLeg);
                if (l == null || r == null) { l = anim.GetBoneTransform(HumanBodyBones.LeftUpperArm); r = anim.GetBoneTransform(HumanBodyBones.RightUpperArm); }
                if (l != null && r != null) right = Vector3.ProjectOnPlane(r.position - l.position, Vector3.up);
            }
            if (right.sqrMagnitude < 1e-6f)
            {
                var root = avatar != null ? avatar.transform : fallback.transform;
                right = Vector3.ProjectOnPlane(root.right, Vector3.up);
                if (right.sqrMagnitude < 1e-6f) right = Vector3.right;
            }
            right.Normalize();
            fwd = Vector3.Cross(right, Vector3.up).normalized;   // Unity: right × up = forward
        }

        /// <summary>[v7.5] 단추 등 같이 올릴 메쉬 후보: 상의 하위 메쉬 + 이름에 button/단추가 들어간 메쉬 (바지·BodyPart 제외)</summary>
        private List<SkinnedMeshRenderer> FindCompanionMeshes(SkinnedMeshRenderer main)
        {
            var list = new List<SkinnedMeshRenderer>();
            if (avatar == null || main == null) return list;
            var keys = new[] { "button", "btn", "botan", "단추", "ボタン" };
            foreach (var r in avatar.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (r == main || r.sharedMesh == null) continue;
                if (clothing != null && (r.transform == clothing || r.transform.IsChildOf(clothing))) continue;
                if (bodyInfo != null && bodyInfo.renderer == r) continue;
                string nm = r.name.ToLowerInvariant();
                if (r.transform.IsChildOf(main.transform) || keys.Any(k => nm.Contains(k))) list.Add(r);
            }
            return list;
        }

        /// <summary>[v7.1~7.5] 상의(+ 같이 올릴 메쉬)에 걷어 올림 셰이프키 생성</summary>
        private bool CreateHemLiftShape(ShapeSyncEntry e, bool quiet = false)   // [v7.2] quiet: 미리보기 자동 재생성 시 대화상자 생략
        {
            var smr = e.renderer;
            if (!SampleMesh(smr, out var world, out var toWorld)) return false;

            float bottom = world.Min(v => v.y);
            float lift = e.liftCm / 100f, roll = Mathf.Min(e.rollCm, e.liftCm) / 100f;
            GetHumanoidBones(out var hips);
            Vector3 center = hips != null ? hips.position : world.Aggregate(Vector3.zero, (a, v) => a + v) / world.Length;
            // [v7.4] 안전장치: 새 밑단선이 Hips보다 20cm 이상 올라가지 않게
            if (hips != null)
            {
                float maxLift = hips.position.y + 0.20f - bottom;
                if (maxLift > 0.01f && lift > maxLift)
                {
                    Debug.LogWarning($"[PopToggle] 올릴 높이 {lift * 100f:0}cm → {maxLift * 100f:0}cm로 제한 (Hips + 20cm까지)", smr);
                    lift = maxLift; roll = Mathf.Min(roll, lift);
                }
            }

            // [v7.5] 같이 올릴 메쉬: 처음이면 자동으로 찾아 채움
            if (e.extras == null) e.extras = new List<SkinnedMeshRenderer>();
            if (e.extras.Count == 0 && !e.extrasSearched) { e.extras.AddRange(FindCompanionMeshes(smr)); e.extrasSearched = true; }

            if (e.originalMesh == null && !smr.sharedMesh.name.EndsWith("_PT")) e.originalMesh = smr.sharedMesh;   // [v7.4] 되돌리기용
            ApplyHemLift(e, smr, world, toWorld, bottom, lift, roll, center, out int moved);
            var extraNames = new List<string>();
            foreach (var x in e.extras)
            {
                if (x == null || x == smr || x.sharedMesh == null || (avatar != null && !x.transform.IsChildOf(avatar.transform))) continue;
                if (!SampleMesh(x, out var xw, out var xt)) continue;
                ApplyHemLift(e, x, xw, xt, bottom, lift, roll, center, out int xm);
                extraNames.Add($"{x.name}({xm})");
            }
            AssetDatabase.SaveAssets();

            if (moved == 0) { EditorUtility.DisplayDialog("Pop Toggle", "움직일 정점을 찾지 못했습니다.", "확인"); return false; }
            if (!quiet) EditorUtility.DisplayDialog("Pop Toggle",
                $"'{smr.name}'에 {HemLiftShape} 셰이프키를 만들었습니다." +
                (extraNames.Count > 0 ? $"\n같이 올린 메쉬: {string.Join(", ", extraNames)}" : "") +
                "\n씬에 미리보기로 바로 보여 드립니다. 단추 등이 안 따라오면 '같이 올릴 메쉬'에 추가하고 다시 누르세요.\n(원래대로: '만든 셰이프키 삭제')", "확인");
            return true;
        }

        /// <summary>[v7.4] 이 툴이 만든 복사본 메쉬를 쓰고 있으면 원래 메쉬를 찾음 (없으면 null)</summary>
        private static Mesh FindOriginalMesh(SkinnedMeshRenderer r, Mesh remembered)
        {
            var cur = r != null ? r.sharedMesh : null;
            if (cur == null || cur.GetBlendShapeIndex(HemLiftShape) < 0) return null;
            if (remembered != null && remembered != cur) return remembered;
            var srcR = PrefabUtility.GetCorrespondingObjectFromOriginalSource(r);
            if (srcR != null && srcR.sharedMesh != null && srcR.sharedMesh != cur) return srcR.sharedMesh;
            string baseName = cur.name.EndsWith("_PT") ? cur.name.Substring(0, cur.name.Length - 3) : cur.name;
            foreach (var guid in AssetDatabase.FindAssets(baseName + " t:Mesh"))
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(guid)))
                    if (o is Mesh m && m.name == baseName && m != cur && m.GetBlendShapeIndex(HemLiftShape) < 0 && m.vertexCount == cur.vertexCount) return m;
            return null;
        }

        private static void RevertMesh(SkinnedMeshRenderer smr, Mesh orig)
        {
            var cur = smr.sharedMesh;
            var weights = new Dictionary<string, float>();
            for (int i = 0; i < cur.blendShapeCount; i++) weights[cur.GetBlendShapeName(i)] = smr.GetBlendShapeWeight(i);
            Undo.RecordObject(smr, "PopToggle HemLift 삭제");
            smr.sharedMesh = orig;
            for (int i = 0; i < orig.blendShapeCount; i++)
                if (weights.TryGetValue(orig.GetBlendShapeName(i), out var w)) smr.SetBlendShapeWeight(i, w);
            EditorUtility.SetDirty(smr);
        }

        /// <summary>[v7.4] 원래 메쉬로 되돌림 ([v7.5] 같이 올린 메쉬도 함께)</summary>
        private void RevertHemLift(ShapeSyncEntry e, Mesh orig)
        {
            if (orig != null) RevertMesh(e.renderer, orig);
            if (e.extras != null)
                foreach (var x in e.extras)
                {
                    var xo = FindOriginalMesh(x, null);
                    if (xo != null) RevertMesh(x, xo);
                }
            if (e.shape == HemLiftShape) e.shape = "";
            Debug.Log($"[PopToggle] '{e.renderer.name}'(+같이 올린 메쉬)을 원래 메쉬로 되돌렸습니다. (복사본 에셋은 {outputRoot}/Meshes에 남아 있으니 필요 없으면 지우세요)", e.renderer);
            SceneView.RepaintAll();
        }

        private void DrawAdvancedOutput()
        {
            foldOutput = EditorGUILayout.Foldout(foldOutput, "출력 / 통합", true);
            if (!foldOutput) return;
            using (new EditorGUI.IndentLevelScope())
            {
                outputRoot = EditorGUILayout.TextField(new GUIContent("출력 폴더", "Assets/ 로 시작해야 합니다"), outputRoot);
                bool maInstalled = FindType(MA_MergeAnimator) != null;
                using (new EditorGUI.DisabledScope(!maInstalled))
                {
                    useModularAvatar = EditorGUILayout.Toggle("Modular Avatar 사용", useModularAvatar && maInstalled);
                    using (new EditorGUI.DisabledScope(!useModularAvatar))
                        maMatchWriteDefaults = EditorGUILayout.Toggle(new GUIContent("MA: 아바타 WD에 자동 맞춤", "켜면 아래 Write Defaults 값 대신 아바타 설정을 따릅니다"), maMatchWriteDefaults);
                }
                writeDefaults = EditorGUILayout.Toggle(new GUIContent("Write Defaults", "애니메이터 상태의 Write Defaults 값"), writeDefaults);
                EditorGUILayout.HelpBox(maInstalled
                    ? "Modular Avatar 감지됨: Merge Animator / Parameters / Menu Item으로 비파괴 통합합니다."
                    : "Modular Avatar 미설치: Expression Parameters/Menu에 직접 등록합니다. FX 레이어 병합은 수동이며, Layer Control 인덱스를 직접 맞춰야 합니다.",
                    MessageType.Info);
            }
        }

        private static void Header(string label)
        {
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
        }

        /// <summary>[v4] "이름 [텍스트] [아이콘]" 한 줄</summary>
        private static void LabelIconRow(string caption, ref string label, ref Texture2D icon)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.PrefixLabel(caption);
                label = EditorGUILayout.TextField(label);
                icon = (Texture2D)EditorGUILayout.ObjectField(icon, typeof(Texture2D), false, GUILayout.Width(110));
            }
        }

        private void CandidatePopup(List<Transform> candidates, ref Transform current)
        {
            candidates.RemoveAll(t => t == null);
            if (avatar == null || candidates.Count < 2) return;
            var labels = candidates.Select(t => PathOf(t, avatar.transform).Replace("/", " › ")).ToArray();
            int idx = Mathf.Max(0, candidates.IndexOf(current));
            int next = EditorGUILayout.Popup("    다른 후보", idx, labels);
            if (next != idx || current == null) current = candidates[next];
        }

        private void DrawBodyInfo()
        {
            if (bodyInfo == null) return;
            if (!string.IsNullOrEmpty(bodyInfo.error)) { EditorGUILayout.HelpBox(bodyInfo.error, MessageType.Error); return; }

            var sb = new StringBuilder();
            sb.AppendLine("스케일 대상 본: " + string.Join(", ", bodyInfo.bones.Select(b => b.name)));
            sb.AppendLine(bodyInfo.renderer != null ? $"구동 메쉬: {bodyInfo.renderer.name} ({(bodyInfo.separate ? "별도 메쉬" : "본체 일체형")})" : "구동 메쉬: 찾지 못함");
            if (bodyInfo.coverage >= 0f) sb.Append($"웨이트 커버리지: {bodyInfo.coverage * 100f:0}%");
            EditorGUILayout.HelpBox(sb.ToString().TrimEnd(), bodyInfo.warnings.Count > 0 ? MessageType.Warning : MessageType.Info);
            foreach (var w in bodyInfo.warnings) EditorGUILayout.HelpBox(w, MessageType.Warning);

            // [v4] 보조 숨김 수단은 전부 선택 사항 (기본: 스케일만)
            if (bodyInfo.renderer is SkinnedMeshRenderer smr && !bodyInfo.separate)
                bodyHideBlendShape = BlendShapePopup("보조: 숨김 셰이프키", smr, bodyHideBlendShape);
            if (bodyInfo.renderer != null && bodyInfo.separate)
                hideRendererWhileHidden = EditorGUILayout.Toggle(new GUIContent("보조: 입은 동안 Renderer 끄기", "기본 OFF. 켜면 바지를 입은 동안 Renderer를 끔. 등장할 때는 항상 켜짐"), hideRendererWhileHidden);
            // [v7.10] 다른 버전(uped/downed 등) 처리
            if (bodyInfo.renderer != null && bodyInfo.separate && avatar != null)
            {
                var names = FindBodyVariants(avatar.transform).Select(v => v.name).Concat(ManualAndPairedVariants().Select(v => v.name)).Distinct().ToList();
                EditorGUILayout.HelpBox((names.Count > 0 ? $"다른 버전 감지: {string.Join(", ", names)}" : "다른 버전 없음 (uped/downed처럼 두 개가 같이 보이면 아래에 직접 넣으세요)") +
                                        $"\n등장할 때 보일 쪽: {bodyInfo.renderer.name}", names.Count > 0 ? MessageType.Info : MessageType.None);
                hideOtherVariants = EditorGUILayout.Toggle(new GUIContent("벗은 동안 다른 버전 숨김 (권장)", "켜면 등장할 때 지정한 메쉬만 보이고 다른 버전은 꺼집니다. 다시 입으면 원래 메뉴 상태로 돌아갑니다"), hideOtherVariants);
                // [v7.11] 원래 기믹의 버전 전환 따라가기
                using (new EditorGUI.DisabledScope(!hideOtherVariants))
                {
                    followVariantToggle = EditorGUILayout.Toggle(new GUIContent("원래 기믹 전환 따라가기", "벗은 동안에도 원래 메뉴 토글(예: 작은 버전)로 보일 쪽을 바꿀 수 있게 합니다. 전환 파라미터는 자동으로 찾습니다"), followVariantToggle);
                    if (followVariantToggle)
                    {
                        variantParamOverride = EditorGUILayout.TextField(new GUIContent("    전환 파라미터 (선택)", "자동으로 못 찾을 때만: 원래 기믹의 Bool 파라미터 이름. 켜졌을 때 아래 오브젝트가 보입니다"), variantParamOverride);
                        variantAltOverride = (Transform)EditorGUILayout.ObjectField(new GUIContent("    켜졌을 때 보일 쪽 (선택)", "비우면 자동"), variantAltOverride, typeof(Transform), true);
                    }
                }
                if (manualVariants == null) manualVariants = new List<Transform>();
                int rm = -1;
                for (int i = 0; i < manualVariants.Count; i++)
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        manualVariants[i] = (Transform)EditorGUILayout.ObjectField(new GUIContent($"숨길 다른 버전 {i + 1}"), manualVariants[i], typeof(Transform), true);
                        if (GUILayout.Button("빼기", EditorStyles.miniButton, GUILayout.Width(40))) rm = i;
                    }
                if (rm >= 0) manualVariants.RemoveAt(rm);
                if (GUILayout.Button("+ 숨길 다른 버전 직접 추가", EditorStyles.miniButton)) manualVariants.Add(null);
            }
            if (bodyInfo.renderer != null)
                forceVisibleWhileRevealed = EditorGUILayout.Toggle(new GUIContent("벗은 동안 메쉬 강제 표시 (권장)", "[v5] SPS/다른 토글로 꺼져 있어도 등장 시 Renderer와 상위 오브젝트를 켜고, 바지를 다시 입을 때까지 유지"), forceVisibleWhileRevealed);
        }

        private void DrawClothInfo()
        {
            if (clothInfo == null) return;
            if (clothInfo.renderer is SkinnedMeshRenderer smr)
            {
                EditorGUI.BeginChangeCheck();
                clothBlendShape = BlendShapePopup("내림 셰이프키", smr, clothBlendShape);
                if (EditorGUI.EndChangeCheck()) RefreshResolve();
            }
            if (string.IsNullOrEmpty(clothBlendShape))
            {
                EditorGUI.BeginChangeCheck();
                clothingSlideTarget = (Transform)EditorGUILayout.ObjectField(new GUIContent("Slide Target", "셰이프키가 없을 때 이동시킬 Transform"), clothingSlideTarget, typeof(Transform), true);
                if (EditorGUI.EndChangeCheck()) RefreshResolve();
            }
            EditorGUILayout.HelpBox(clothInfo.summary, clothInfo.mode == SlideMode.Warning ? MessageType.Warning : MessageType.Info);
        }

        private static string BlendShapePopup(string label, SkinnedMeshRenderer smr, string current)
        {
            var mesh = smr.sharedMesh;
            if (mesh == null || mesh.blendShapeCount == 0) return "";
            var names = new List<string> { "(없음)" };
            for (int i = 0; i < mesh.blendShapeCount; i++) names.Add(mesh.GetBlendShapeName(i));
            int idx = Mathf.Max(0, names.IndexOf(current));
            int next = EditorGUILayout.Popup(label, idx, names.Select(n => n.Replace("/", "∕")).ToArray());
            return next == 0 ? "" : names[next];
        }

        private void RefreshResolveIfNeeded()
        {
            if (bodyPart != lastResolvedBody || clothing != lastResolvedCloth) RefreshResolve();
        }

        private void RefreshResolve()
        {
            lastResolvedBody = bodyPart;
            lastResolvedCloth = clothing;
            bodyInfo = (avatar != null && bodyPart != null) ? ResolveBodyPart(bodyPart) : null;
            if (avatar != null && clothing != null)
            {
                var smr = clothing.GetComponent<SkinnedMeshRenderer>();
                if (smr != null && (string.IsNullOrEmpty(clothBlendShape) ||
                    (smr.sharedMesh != null && smr.sharedMesh.GetBlendShapeIndex(clothBlendShape) < 0)))
                    clothBlendShape = FindSlideBlendShape(smr);
                clothInfo = ResolveClothing(clothing);
            }
            else clothInfo = null;
        }

        // =============================================================================
        // BodyPart 해석 (v3 유지)
        // =============================================================================

        private class BodyResolve
        {
            public List<Transform> bones = new List<Transform>();
            public Renderer renderer;
            public bool separate;
            public float coverage = -1f;
            public string error;
            public readonly List<string> warnings = new List<string>();
        }

        /// <summary>
        /// 입력이 무엇이든 "실제로 스케일이 먹는 본"을 찾는다.
        ///  · SkinnedMeshRenderer → 웨이트가 있는 비-Humanoid 본들의 최상위 조상
        ///  · MeshRenderer        → 오브젝트 자신
        ///  · 본                  → 그대로 + 구동 메쉬 역추적
        /// </summary>
        private BodyResolve ResolveBodyPart(Transform input)
        {
            var r = new BodyResolve();
            var humanoid = GetHumanoidBones(out _);
            var root = avatar.transform;
            if (input == root) { r.error = "아바타 루트는 지정할 수 없습니다."; return r; }

            var smrIn = input.GetComponent<SkinnedMeshRenderer>();
            var mrIn = input.GetComponent<MeshRenderer>();

            if (smrIn != null)
            {
                r.renderer = smrIn;
                var weights = ReadWeights(smrIn);
                if (weights == null) { r.error = $"'{smrIn.name}'의 메쉬/웨이트를 읽을 수 없습니다."; return r; }

                var weighted = new HashSet<Transform>();
                foreach (var v in weights)
                    foreach (var (bi, w) in v)
                        if (w > 0.001f && bi < smrIn.bones.Length && smrIn.bones[bi] != null) weighted.Add(smrIn.bones[bi]);

                var tops = new HashSet<Transform>();
                foreach (var b in weighted)
                {
                    if (humanoid.Contains(b) || IsStructuralName(b.name)) continue;
                    tops.Add(ClimbToTop(b, humanoid, root));
                }
                r.bones = tops.Where(t => !tops.Any(o => o != t && t.IsChildOf(o))).OrderBy(t => t.name).ToList();
                if (r.bones.Count == 0)
                {
                    r.error = $"'{smrIn.name}'은 Humanoid 본에만 웨이트가 있어 스케일할 본이 없습니다. 전용 본이 있는 메쉬를 지정하세요.";
                    return r;
                }
            }
            else if (mrIn != null)
            {
                r.renderer = mrIn;
                r.bones.Add(input);
                r.separate = true;
                return r;
            }
            else
            {
                if (humanoid.Contains(input)) { r.error = $"'{input.name}'은 Humanoid 본입니다. 해당 부위 전용 본을 지정하세요."; return r; }
                r.bones.Add(input);
                int best = 0;
                foreach (var cand in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    var w = ReadWeights(cand);
                    if (w == null) continue;
                    int count = w.Count(vv => vv.Any(x => x.w > 0.001f && x.bone < cand.bones.Length && cand.bones[x.bone] != null && cand.bones[x.bone].IsChildOf(input)));
                    if (count > best) { best = count; r.renderer = cand; }
                }
                if (r.renderer == null) r.warnings.Add($"'{input.name}' 본을 구동하는 메쉬를 찾지 못했습니다.");
            }

            if (r.renderer is SkinnedMeshRenderer s)
            {
                var weights = ReadWeights(s);
                if (weights != null && weights.Length > 0)
                {
                    bool InTargets(int bi) => bi < s.bones.Length && s.bones[bi] != null && r.bones.Any(t => s.bones[bi].IsChildOf(t));
                    bool IsHuman(int bi) => bi < s.bones.Length && s.bones[bi] != null && humanoid.Contains(s.bones[bi]);

                    int humanDominant = 0, touched = 0, full = 0;
                    foreach (var v in weights)
                    {
                        if (v.Count == 0) continue;
                        if (IsHuman(v.OrderByDescending(x => x.w).First().bone)) humanDominant++;
                        float onTarget = v.Where(x => InTargets(x.bone)).Sum(x => x.w);
                        if (onTarget > 0.001f) { touched++; if (onTarget >= 0.99f) full++; }
                    }
                    r.separate = humanDominant < weights.Length * 0.5f && !s.name.Equals("Body", StringComparison.OrdinalIgnoreCase);
                    r.coverage = touched > 0 ? (float)full / touched : 0f;
                    if (r.coverage < 0.6f)
                        r.warnings.Add("웨이트 커버리지가 낮습니다. 뿌리 부분이 Hips에도 웨이트가 있어 숨김 상태에서 늘어나 보일 수 있습니다. 보조 숨김 수단(셰이프키/Renderer)을 고려하세요.");
                }
            }

            foreach (var b in r.bones)
                if (MinAbs(b.localScale) < MinValidBaseScale)
                    r.warnings.Add($"'{b.name}'의 씬 스케일이 {b.localScale}입니다. 생성 시 (1,1,1)을 기준으로 사용합니다.");

            // [v4] 렌더러가 꺼져 있어도 강제로 켜지 않음 → 기존 토글을 존중. 안내만.
            if (r.renderer != null && (!r.renderer.enabled || !r.renderer.gameObject.activeInHierarchy))
                r.warnings.Add($"'{r.renderer.name}'이 씬에서 꺼져 있습니다. '벗은 동안 메쉬 강제 표시'가 켜져 있으면 등장 시 자동으로 켭니다.");

            return r;
        }

        private static Transform ClimbToTop(Transform b, HashSet<Transform> humanoid, Transform root)
        {
            var top = b;
            while (top.parent != null && top.parent != root && !humanoid.Contains(top.parent) &&
                   !IsStructuralName(top.parent.name) && top.parent.GetComponent<Renderer>() == null &&
                   top.parent.GetComponent<VRCAvatarDescriptor>() == null)
                top = top.parent;
            return top;
        }

        private static List<(int bone, float w)>[] ReadWeights(SkinnedMeshRenderer smr)
        {
            var mesh = smr != null ? smr.sharedMesh : null;
            if (mesh == null) return null;
            try
            {
                var perVertex = mesh.GetBonesPerVertex();
                var all = mesh.GetAllBoneWeights();
                var result = new List<(int, float)>[perVertex.Length];
                int idx = 0;
                for (int v = 0; v < perVertex.Length; v++)
                {
                    int n = perVertex[v];
                    var list = new List<(int, float)>(n);
                    for (int k = 0; k < n; k++) { var bw = all[idx++]; list.Add((bw.boneIndex, bw.weight)); }
                    result[v] = list;
                }
                return result;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[PopToggle] '{smr.name}' 웨이트 읽기 실패: {e.Message}");
                return null;
            }
        }

        private static float MinAbs(Vector3 v) => Mathf.Min(Mathf.Abs(v.x), Mathf.Min(Mathf.Abs(v.y), Mathf.Abs(v.z)));

        // =============================================================================
        // Clothing 해석 (v3 유지)
        // =============================================================================

        private enum SlideMode { BlendShape, Transform, FadeOnly, Warning }

        private class ClothResolve
        {
            public Renderer renderer;
            public SlideMode mode;
            public Transform slideTransform;
            public string summary;
        }

        private static readonly string[] SlideShapeKeywords =
        {
            "zurashi", "ずらし", "ズラシ", "ずれ", "ズレ", "下げ", "下ろし", "おろし", "脱",
            "pulldown", "pull_down", "pull down", "down", "lower", "slide", "내림", "내리기",
        };

        private static string FindSlideBlendShape(SkinnedMeshRenderer smr)
        {
            var mesh = smr.sharedMesh;
            if (mesh == null) return "";
            foreach (var kw in SlideShapeKeywords)
                for (int i = 0; i < mesh.blendShapeCount; i++)
                    if (mesh.GetBlendShapeName(i).ToLowerInvariant().Contains(kw.ToLowerInvariant()))
                        return mesh.GetBlendShapeName(i);
            return "";
        }

        private ClothResolve ResolveClothing(Transform input)
        {
            var c = new ClothResolve { renderer = input.GetComponent<Renderer>() };
            if (c.renderer == null) { c.mode = SlideMode.Warning; c.summary = "Clothing에 Renderer가 없습니다."; return c; }

            if (c.renderer is SkinnedMeshRenderer && !string.IsNullOrEmpty(clothBlendShape))
            {
                c.mode = SlideMode.BlendShape;
                c.summary = $"내림 방식: 셰이프키 '{clothBlendShape}'";
            }
            else if (clothingSlideTarget != null)
            {
                c.mode = SlideMode.Transform;
                c.slideTransform = clothingSlideTarget;
                c.summary = $"내림 방식: '{clothingSlideTarget.name}' 이동 (로컬 -Y)";
            }
            else if (c.renderer is MeshRenderer)
            {
                c.mode = SlideMode.Transform;
                c.slideTransform = input;
                c.summary = "내림 방식: 일반 메쉬 오브젝트 이동 (로컬 -Y)";
            }
            else
            {
                c.mode = SlideMode.Warning;
                c.summary = "스킨드 바지에 내림 셰이프키도 Slide Target도 없습니다 → Fade만 동작합니다.\n" +
                            "바지 전용 본을 Slide Target에 넣거나 내림 셰이프키를 선택하세요.";
            }
            return c;
        }

        // =============================================================================
        // 자동 감지 (v3 유지)
        // =============================================================================

        private static readonly string[] BodyPartKeywords =
        {
            "penis", "genital", "anatomy", "dick", "cock", "chinko", "chinchin", "phallus",
            "ちんこ", "ちんちん", "ペニス", "男性器", "성기",
        };

        private static readonly Regex AuxBoneRegex =
            new Regex(@"(^|[^a-z])(tama|testic|scrotum|balls?)([^a-z]|$)|玉|睾丸|고환", RegexOptions.IgnoreCase);

        private static readonly string[] ClothingKeywords =
        {
            "pants", "pant", "trouser", "shorts", "skirt", "bottom", "jeans", "slacks", "hakama", "leggings",
            "ズボン", "パンツ", "スカート", "ボトム", "スラックス", "하의", "바지", "치마", "반바지",
        };

        private static readonly string[] UpperBodyBoneWords = { "head", "neck", "chest", "shoulder", "arm", "hand", "breast" };
        private static readonly string[] ThighBoneWords = { "upperleg", "upper_leg", "upper leg", "thigh", "leg_l", "leg_r", "leg.l", "leg.r" };

        private HashSet<Transform> GetHumanoidBones(out Transform hips)
        {
            var set = new HashSet<Transform>();
            hips = null;
            var anim = avatar != null ? avatar.GetComponent<Animator>() : null;
            if (anim == null || !anim.isHuman) return set;
            hips = anim.GetBoneTransform(HumanBodyBones.Hips);
            foreach (HumanBodyBones b in Enum.GetValues(typeof(HumanBodyBones)))
            {
                if (b == HumanBodyBones.LastBone) continue;
                var t = anim.GetBoneTransform(b);
                if (t != null) set.Add(t);
            }
            return set;
        }

        private void AutoDetect(bool overwrite)
        {
            bodyCandidates.Clear();
            clothCandidates.Clear();
            detectReport = null;
            if (avatar == null) return;

            var root = avatar.transform;
            var humanoid = GetHumanoidBones(out _);

            bodyCandidates.AddRange(FindBodyPartCandidates(root, humanoid));
            if ((overwrite || bodyPart == null) && bodyCandidates.Count > 0) bodyPart = bodyCandidates[0];

            clothCandidates.AddRange(FindClothingCandidates(root));
            if ((overwrite || clothing == null) && clothCandidates.Count > 0)
            {
                if (clothing != clothCandidates[0]) clothBlendShape = "";
                clothing = clothCandidates[0];
            }

            RefreshResolve();
            detectReport =
                (bodyPart != null ? $"Body Part: {bodyPart.name}  (후보 {bodyCandidates.Count}개)" : "Body Part: 찾지 못함 → 직접 지정하거나 '진단 로그 복사'") + "\n" +
                (clothing != null ? $"Clothing: {clothing.name}  (후보 {clothCandidates.Count}개)" : "Clothing: 찾지 못함 → 직접 지정하거나 '진단 로그 복사'");
        }

        private static bool MatchAny(string name, string[] keywords)
        {
            string n = name.ToLowerInvariant();
            return keywords.Any(k => n.Contains(k.ToLowerInvariant()));
        }

        private static bool IsStructuralName(string name)
        {
            string n = name.ToLowerInvariant();
            return n == "hips" || n.EndsWith("hips") || n.Contains("armature") || n == "root" || n == "pelvis" || n.Contains("spine");
        }

        private static int Depth(Transform t, Transform scope)
        {
            int d = 0;
            for (var p = t; p != null && p != scope; p = p.parent) d++;
            return d;
        }

        private List<Transform> FindBodyPartCandidates(Transform scope, HashSet<Transform> humanoidBones)
        {
            bool IsPhysBoneHolder(Transform t)
            {
                var pb = t.GetComponent<VRCPhysBone>();
                return pb != null && pb.rootTransform != null && pb.rootTransform != t;
            }

            var all = scope.GetComponentsInChildren<Transform>(true)
                .Where(t => t != scope && !humanoidBones.Contains(t) && t.GetComponent<Renderer>() == null && !IsPhysBoneHolder(t))
                .ToList();

            var auxFromPb = new HashSet<Transform>();
            var directFromPb = new HashSet<Transform>();
            foreach (var pb in avatar.GetComponentsInChildren<VRCPhysBone>(true))
            {
                var r = pb.rootTransform != null ? pb.rootTransform : pb.transform;
                bool named = AuxBoneRegex.IsMatch(pb.name) || MatchAny(pb.name, BodyPartKeywords);
                if (!named || !r.IsChildOf(scope) || r == scope || humanoidBones.Contains(r)) continue;
                if (!all.Contains(r)) all.Add(r);
                if (AuxBoneRegex.IsMatch(pb.name)) auxFromPb.Add(r); else directFromPb.Add(r);
            }

            var skinBones = new HashSet<Transform>(avatar.GetComponentsInChildren<SkinnedMeshRenderer>(true).SelectMany(r => r.bones).Where(b => b != null));

            var direct = all.Where(t => MatchAny(t.name, BodyPartKeywords) || directFromPb.Contains(t)).ToList();
            if (direct.Any(skinBones.Contains)) direct = direct.Where(t => skinBones.Contains(t) || directFromPb.Contains(t)).ToList();
            var result = direct.Where(t => !direct.Any(o => o != t && t.IsChildOf(o))).ToList();

            if (result.Count == 0)
            {
                var aux = all.Where(t => AuxBoneRegex.IsMatch(t.name) || auxFromPb.Contains(t)).ToList();
                result = aux.Select(t => t.parent)
                    .Where(p => p != null && p != scope && !humanoidBones.Contains(p) && !IsStructuralName(p.name))
                    .Distinct()
                    .Where(p => !aux.Contains(p) || aux.Count(a => a.parent == p) >= 2)
                    .ToList();
            }

            if (result.Count == 0)
                result = avatar.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(r => MatchAny(r.name, BodyPartKeywords)).Select(r => r.transform).ToList();

            return result.OrderBy(t => Depth(t, scope)).ThenBy(t => t.name).ToList();
        }

        private List<Transform> FindClothingCandidates(Transform root)
        {
            var scored = new List<(Transform t, int score)>();
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (!(r is SkinnedMeshRenderer || r is MeshRenderer)) continue;
                var smr = r as SkinnedMeshRenderer;
                var boneNames = smr != null ? smr.bones.Where(b => b != null).Select(b => b.name.ToLowerInvariant()).ToList() : new List<string>();

                if (bodyPart != null && (r.transform == bodyPart || (smr != null && smr.bones.Any(b => b != null && b.IsChildOf(bodyPart)) && !MatchAny(r.name, ClothingKeywords))))
                    continue;
                if (MatchAny(r.name, BodyPartKeywords)) continue;

                bool isBody = r.name.Equals("Body", StringComparison.OrdinalIgnoreCase) ||
                              (boneNames.Any(n => n.Contains("head")) && boneNames.Any(n => ThighBoneWords.Any(n.Contains)));
                if (isBody) continue;

                int score = 0;
                if (MatchAny(r.name, ClothingKeywords) || (r.transform.parent != null && MatchAny(r.transform.parent.name, ClothingKeywords))) score = 2;
                else if (smr != null && boneNames.Any(n => ThighBoneWords.Any(n.Contains)) && !boneNames.Any(n => UpperBodyBoneWords.Any(n.Contains))) score = 1;
                if (score > 0) scored.Add((r.transform, score));
            }
            return scored.OrderByDescending(s => s.score).ThenByDescending(s => s.t.gameObject.activeInHierarchy).ThenBy(s => s.t.name).Select(s => s.t).ToList();
        }

        private void DumpDiagnostics()
        {
            if (avatar == null) return;
            var root = avatar.transform;
            var humanoid = GetHumanoidBones(out _);
            var sb = new StringBuilder();
            sb.AppendLine($"[PopToggle 진단] Avatar: {avatar.name} / Humanoid: {humanoid.Count > 0}");
            sb.AppendLine("--- PhysBone ---");
            foreach (var pb in avatar.GetComponentsInChildren<VRCPhysBone>(true))
            {
                var r = pb.rootTransform != null ? pb.rootTransform : pb.transform;
                sb.AppendLine($"{PathOf(pb.transform, root)}  →  root: {PathOf(r, root)}");
            }
            sb.AppendLine("--- Renderer ---");
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                string shapes = r is SkinnedMeshRenderer s && s.sharedMesh != null && s.sharedMesh.blendShapeCount > 0 ? $" shapes={s.sharedMesh.blendShapeCount}" : "";
                sb.AppendLine($"{PathOf(r.transform, root)}  ({r.GetType().Name}, active={r.gameObject.activeInHierarchy}{shapes})");
            }
            sb.AppendLine("--- Humanoid 아닌 본 ---");
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t == root || humanoid.Contains(t) || t.GetComponent<Renderer>() != null) continue;
                if (t.parent != null && (humanoid.Contains(t.parent) || IsStructuralName(t.parent.name) || IsStructuralName(t.name)))
                    sb.AppendLine(PathOf(t, root));
            }
            Debug.Log(sb.ToString());
            EditorGUIUtility.systemCopyBuffer = sb.ToString();
            EditorUtility.DisplayDialog("Pop Toggle", "진단 결과를 Console에 출력하고 클립보드에 복사했습니다.", "확인");
        }

        // =============================================================================
        // 검증
        // =============================================================================

        private bool CanGenerate(out string reason)
        {
            reason = null;
            if (avatar == null) { reason = "Avatar를 지정하세요."; return false; }
            if (bodyPart == null || clothing == null) { reason = "Body Part와 Clothing을 모두 지정하세요."; return false; }
            var root = avatar.transform;
            if (!bodyPart.IsChildOf(root) || !clothing.IsChildOf(root)) { reason = "Body Part와 Clothing은 지정한 아바타의 하위여야 합니다."; return false; }
            if (bodyPart == clothing) { reason = "Body Part와 Clothing이 같습니다."; return false; }
            if (bodyInfo == null || !string.IsNullOrEmpty(bodyInfo.error)) { reason = bodyInfo?.error ?? "Body Part를 해석하지 못했습니다."; return false; }
            if (bodyInfo.bones.Any(b => b.IsChildOf(clothing))) { reason = "Body Part 본이 Clothing 하위에 있으면 바지를 끌 때 함께 꺼집니다."; return false; }
            if (clothInfo == null || clothInfo.renderer == null) { reason = "Clothing에 Renderer가 없습니다."; return false; }
            if (clothingSlideTarget != null && !clothingSlideTarget.IsChildOf(root)) { reason = "Slide Target은 아바타 하위여야 합니다."; return false; }
            if (string.IsNullOrWhiteSpace(parameterName)) { reason = "파라미터 이름을 입력하세요."; return false; }
            if (!outputRoot.StartsWith("Assets")) { reason = "Output Folder는 Assets/ 로 시작해야 합니다."; return false; }
            // [v6] 사운드 클립이 비어 있어도 생성 가능 (사운드만 건너뜀 → SoundActive)
            if (buildGrab) { GetHumanoidBones(out var hips); if (hips == null) { reason = "잡아 내리기: Hips를 찾지 못했습니다 (Humanoid 아바타 필요)."; return false; } }
            // [v4] 메뉴 설치 위치 검증
            if (installMode == MenuInstallMode.ExpressionMenuAsset && installTargetMenu == null) { reason = "설치할 Expression Menu 에셋을 지정하세요."; return false; }
            if (installMode == MenuInstallMode.UnderMAMenuObject)
            {
                if (installParentObject == null || !installParentObject.IsChildOf(root)) { reason = "설치할 MA 메뉴 오브젝트(아바타 하위)를 지정하세요."; return false; }
                var tItem = FindType(MA_MenuItem);
                if (tItem == null || installParentObject.GetComponent(tItem) == null) { reason = "지정한 오브젝트에 MA Menu Item(SubMenu)이 없습니다."; return false; }
            }
            return true;
        }

        // =============================================================================
        // 생성 메인
        // =============================================================================

        private void Generate()
        {
            StopAllPreviews();   // [v7.2] 미리보기 값이 씬 기본값으로 남지 않게
            RefreshResolve();
            if (!CanGenerate(out var reason)) { Debug.LogWarning("[PopToggle] " + reason); SetResultFailure("생성할 수 없습니다", reason); return; }   // [v6] 창에도 표시

            Undo.SetCurrentGroupName("Pop Toggle Generate");
            int undoGroup = Undo.GetCurrentGroup();

            try
            {
                var ctx = BuildContext();

                // 1) 씬 구성요소
                // [v5] 기존 PhysBone은 목록에 넣지 않음. 이 툴 전용 PhysBone(있으면)만 제어 대상
                var ownPb = SetupOwnPhysBone();
                if (ownPb != null) { ctx.physBones.Add(ownPb); ctx.pbPaths.Add(PathOf(ownPb.transform, ctx.root)); }
                ctx.sfx = SoundActive ? SetupSound() : null;   // [v6] useSound → SoundActive (클립 없으면 건너뜀)
                if (ctx.sfx != null) ctx.sfxPath = PathOf(ctx.sfx.transform, ctx.root);
                if (!SoundActive) RemoveChildIfExists(bodyInfo.bones[0].parent, $"{parameterName}_SFX");   // [v6]
                if (buildGrab) SetupContacts();
                else { GetHumanoidBones(out var hips); if (hips != null) RemoveChildIfExists(hips, $"{parameterName}_Contacts"); }

                // 2) 클립
                string folder = EnsureFolder($"{outputRoot.TrimEnd('/')}/{Sanitize(avatar.name)}_{Sanitize(parameterName)}");
                var written = new HashSet<string>();
                AnimationClip Save(AnimationClip clip, string suffix)
                {
                    string path = $"{folder}/{parameterName}_{suffix}.anim";
                    written.Add(path);
                    return SaveAsset(clip, path);
                }

                var clips = new Clips
                {
                    clothWorn = Save(BuildClothWorn(ctx), "Cloth_Worn"),
                    clothPull = buildGrab ? Save(BuildClothPull(ctx), "Cloth_Pull") : null,
                    clothDrop = Save(BuildClothDrop(ctx), "Cloth_Drop"),
                    clothOff = Save(BuildClothOff(ctx), "Cloth_Off"),
                    bodyHidden = Save(BuildBodyHidden(ctx), "Body_Hidden"),
                    bodyPop = Save(BuildBodyPop(ctx), "Body_Pop"),
                };
                if (ctx.sfx != null)
                {
                    clips.sfxOff = Save(ConstClip(ctx.sfxPath, typeof(GameObject), "m_IsActive", 0f, "SfxOff"), "SfxOff");
                    clips.sfxPlay = Save(DelayedOnClip(ctx, ctx.sfxPath, typeof(GameObject), "m_IsActive", ctx.popStart, "SfxPlay"), "SfxPlay");
                }
                if (ctx.pbPaths.Count > 0)
                    clips.jiggleOff = Save(BuildJiggleOff(ctx), "Jiggle_Off");
                // [v5] 가시성 레이어 클립
                if (ctx.bodyRendererPath != null && (forceVisibleWhileRevealed || ctx.hideRenderer))
                {
                    clips.visShow = forceVisibleWhileRevealed ? Save(BuildVisShow(ctx), "Vis_Show") : null;
                    if (clips.visShow != null && ctx.alt != null)   // [v7.11]
                    {
                        clips.visShowAlt = Save(BuildVisShowAlt(ctx), "Vis_ShowAlt");
                        clips.alt = ctx.alt;
                    }
                    clips.visHide = ctx.hideRenderer ? Save(BuildVisHide(ctx), "Vis_Hide") : null;
                }

                // 이번에 쓰지 않은 이전 클립 정리 (v3의 Light/Mid/Worn/Shown 등)
                foreach (var guid in AssetDatabase.FindAssets("t:AnimationClip", new[] { folder }))
                {
                    var p = AssetDatabase.GUIDToAssetPath(guid);
                    if (!written.Contains(p) && System.IO.Path.GetFileName(p).StartsWith(parameterName + "_")) AssetDatabase.DeleteAsset(p);
                }

                // 3) 컨트롤러 (GUID 유지)
                var controller = BuildController($"{folder}/{parameterName}_FX.controller", clips, out var layerIndex);

                // 4) 통합
                bool usedMA = useModularAvatar && FindType(MA_MergeAnimator) != null;   // [v6] 결과 패널용으로 변수화 (조건 동일)
                if (usedMA) IntegrateModularAvatar(controller);
                else IntegrateDescriptorFallback(folder, controller, layerIndex);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                // 5) 검증 로그
                VerifyAndLog(ctx, clips, controller);
                EditorGUIUtility.PingObject(controller);
                SetResultSuccess(ctx, controller, folder, usedMA);   // [v6] 창 안 결과 패널
            }
            catch (Exception e)
            {
                Debug.LogError($"[PopToggle] 생성 실패: {e}");
                SetResultFailure("생성 실패", e.Message + "\n(자세한 내용은 Console)");   // [v6]
            }
            finally
            {
                Undo.CollapseUndoOperations(undoGroup);
            }
        }

        // =============================================================================
        // 컨텍스트
        // =============================================================================

        private class Ctx
        {
            public Transform root;

            public List<string> bodyPaths = new List<string>();
            public List<Vector3> bodyScales = new List<Vector3>();
            public List<Vector3> bodyEulers = new List<Vector3>();
            public string bodyRendererPath;
            public Type bodyRendererType;
            public bool bodySeparate;
            public bool hideRenderer;      // [v4] 옵션일 때만
            public string bodyHideShape;

            public string clothPath;
            public Type clothType;
            public SlideMode slideMode;
            public string slidePath;
            public Vector3 slidePos;
            public string blendShape;
            public bool canFade;
            public Color baseColor = Color.white;

            public List<VRCPhysBone> physBones = new List<VRCPhysBone>();   // [v5] 이 툴 전용 PhysBone만 (0~1개)
            public List<string> pbPaths = new List<string>();
            public List<string> visActivePaths = new List<string>();       // [v5] 등장 시 Active = 1로 만들 오브젝트들
            public List<string> variantHidePaths = new List<string>();     // [v7.10] 벗은 동안 끌 다른 버전 오브젝트
            public VariantToggle alt;                                      // [v7.11] 원래 기믹의 버전 전환 (없으면 null)
            public string altShowPath, chosenOwnPath;                      // [v7.11] 전환 시 켤 쪽 / 끌 쪽(지정한 메쉬)
            public bool respectVariants;                                   // [v7.10] true면 다른 버전 전환을 기존 기믹에 맡김
            public List<string> variantNames = new List<string>();         // [v7.6] 같은 본을 쓰는 다른 버전 메쉬 (있으면 Renderer/자기 오브젝트 강제 표시 안 함)
            public GameObject sfx;
            public string sfxPath;

            public float duration, clothEnd, popStart, pbOn;
            public List<(string path, string shape, float on, float off)> shapeSyncs = new List<(string, string, float, float)>();   // [v7]
        }

        private class Clips
        {
            public AnimationClip clothWorn, clothPull, clothDrop, clothOff;   // [v4] 바지 전용
            public AnimationClip bodyHidden, bodyPop;                         // [v4] BodyPart 전용
            public AnimationClip jiggleOff, sfxOff, sfxPlay;
            public AnimationClip visShow, visHide;                            // [v5] 가시성 레이어
            public AnimationClip visShowAlt;                                  // [v7.11] 원래 기믹이 다른 버전을 고른 동안
            public VariantToggle alt;                                         // [v7.11]
        }

        /// <summary>[v7.11] 원래 기믹의 버전 전환: 이 조건이면 altObject가 켜짐</summary>
        private class VariantToggle
        {
            public string param;
            public AnimatorControllerParameterType type;
            public AnimatorConditionMode mode;
            public float threshold;
            public Transform altObject;
            public string source;
        }

        private static AnimatorConditionMode Negate(AnimatorConditionMode m)
        {
            switch (m)
            {
                case AnimatorConditionMode.If: return AnimatorConditionMode.IfNot;
                case AnimatorConditionMode.IfNot: return AnimatorConditionMode.If;
                case AnimatorConditionMode.Equals: return AnimatorConditionMode.NotEqual;
                case AnimatorConditionMode.NotEqual: return AnimatorConditionMode.Equals;
                case AnimatorConditionMode.Greater: return AnimatorConditionMode.Less;
                default: return AnimatorConditionMode.Greater;
            }
        }

        private static IEnumerable<AnimatorState> AllStates(AnimatorStateMachine sm)
        {
            foreach (var cs in sm.states) yield return cs.state;
            foreach (var sub in sm.stateMachines)
                foreach (var st in AllStates(sub.stateMachine)) yield return st;
        }

        private static IEnumerable<AnimatorStateTransition> AllTransitions(AnimatorStateMachine sm)
        {
            foreach (var t in sm.anyStateTransitions) yield return t;
            foreach (var st in AllStates(sm))
                foreach (var t in st.transitions) yield return t;
        }

        /// <summary>
        /// [v7.11] 다른 컨트롤러(아바타 FX, MA Merge Animator)에서 "다른 버전 오브젝트를 켜는 상태"와
        ///  그 상태로 들어가는 전환 조건(Bool/Int 파라미터)을 찾음. 직접 지정값이 있으면 그것을 사용
        /// </summary>
        private VariantToggle DetectVariantToggle(Ctx c)
        {
            var candidates = c.variantHidePaths.Select(pth => c.root.Find(pth)).Where(t => t != null).ToList();
            if (variantAltOverride != null && variantAltOverride.IsChildOf(c.root)) candidates = new List<Transform> { variantAltOverride };
            if (candidates.Count == 0) return null;

            if (!string.IsNullOrWhiteSpace(variantParamOverride))
                return new VariantToggle { param = variantParamOverride.Trim(), type = AnimatorControllerParameterType.Bool, mode = AnimatorConditionMode.If, altObject = candidates[0], source = "직접 지정" };

            foreach (var (owner, rc) in OtherControllers(null))
            {
                if (!(rc is AnimatorController ac)) continue;
                if (ac.layers.Any(l => l.name.StartsWith(parameterName + "_"))) continue;   // 이 툴이 만든 컨트롤러는 제외
                var ptypes = ac.parameters.ToDictionary(x => x.name, x => x.type);
                foreach (var layer in ac.layers)
                {
                    if (layer.stateMachine == null) continue;
                    foreach (var st in AllStates(layer.stateMachine))
                    {
                        if (!(st.motion is AnimationClip clip)) continue;
                        Transform hit = null;
                        foreach (var b in AnimationUtility.GetCurveBindings(clip))
                        {
                            if (b.type != typeof(GameObject) || b.propertyName != "m_IsActive") continue;
                            var curve = AnimationUtility.GetEditorCurve(clip, b);
                            if (curve == null || curve.length == 0 || curve.keys[0].value < 0.5f) continue;
                            string last = b.path.Split('/').Last();
                            hit = candidates.FirstOrDefault(t => PathOf(t, c.root) == b.path || t.name == last);
                            if (hit != null) break;
                        }
                        if (hit == null) continue;
                        foreach (var tr in AllTransitions(layer.stateMachine))
                        {
                            if (tr.destinationState != st) continue;
                            foreach (var cond in tr.conditions)
                            {
                                if (!ptypes.TryGetValue(cond.parameter, out var ty)) continue;
                                if (cond.parameter == P || cond.parameter == PIsLocal || cond.parameter.StartsWith(parameterName + "_")) continue;
                                bool okMode = ty == AnimatorControllerParameterType.Bool ? (cond.mode == AnimatorConditionMode.If || cond.mode == AnimatorConditionMode.IfNot)
                                            : ty == AnimatorControllerParameterType.Int ? (cond.mode == AnimatorConditionMode.Equals || cond.mode == AnimatorConditionMode.NotEqual)
                                            : (cond.mode == AnimatorConditionMode.Greater || cond.mode == AnimatorConditionMode.Less);
                                if (!okMode) continue;
                                return new VariantToggle { param = cond.parameter, type = ty, mode = cond.mode, threshold = cond.threshold, altObject = hit, source = $"{owner} / {layer.name} / {st.name}" };
                            }
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// [v7.6] BodyPart와 같은 본(스케일 대상)을 쓰는 다른 메쉬 = 다른 버전(uped/downed 등).
        ///  아바타 본체(Viseme 메쉬)와 바지는 제외
        /// </summary>
        private List<SkinnedMeshRenderer> FindBodyVariants(Transform root)
        {
            var result = new List<SkinnedMeshRenderer>();
            if (bodyInfo == null || bodyInfo.renderer == null || bodyInfo.bones == null || bodyInfo.bones.Count == 0 || !bodyInfo.separate) return result;
            var popBones = new HashSet<Transform>(bodyInfo.bones);
            var body = avatar != null ? avatar.VisemeSkinnedMesh : null;
            foreach (var r in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (r == bodyInfo.renderer || r == body || r.sharedMesh == null) continue;
                if (clothing != null && (r.transform == clothing || r.transform.IsChildOf(clothing))) continue;
                if (r.bones != null && r.bones.Any(b => b != null && popBones.Contains(b))) { result.Add(r); continue; }
                // [v7.9] 본이 따로여도, 같은 상위 오브젝트 아래 나란히 있는 메쉬(예: uped / downed 를 메뉴 토글로 전환)는 다른 버전으로 봄
                //        (상위가 아바타 루트나 Humanoid 본이면 제외 → 일반 의상 메쉬를 잘못 잡지 않음)
                if (SharesVariantParent(bodyInfo.renderer.transform, r.transform, root)) result.Add(r);
            }
            return result;
        }

        /// <summary>
        /// [v7.10] 직접 지정한 다른 버전 + 이름 짝으로 찾은 것.
        ///  지정한 메쉬의 상위(아바타 루트 바로 아래까지) 이름에 up/down, on/off 등 짝이 있으면 같은 부모 아래의 짝 이름 오브젝트
        /// </summary>
        private List<Transform> ManualAndPairedVariants()
        {
            var list = new List<Transform>();
            if (manualVariants != null) list.AddRange(manualVariants.Where(t => t != null));
            if (avatar == null || bodyInfo == null || bodyInfo.renderer == null) return list;
            var pairs = new[] { ("uped", "downed"), ("up", "down"), ("erect", "flaccid"), ("hard", "soft"), ("on", "off") };
            for (var t = bodyInfo.renderer.transform; t != null && t != avatar.transform && t.parent != null; t = t.parent)
            {
                string nm = t.name.ToLowerInvariant();
                foreach (var (a, b) in pairs)
                {
                    string other = nm.Contains(a) ? nm.Replace(a, b) : nm.Contains(b) ? nm.Replace(b, a) : null;
                    if (other == null) continue;
                    foreach (Transform sib in t.parent)
                        if (sib != t && sib.name.ToLowerInvariant() == other && !list.Contains(sib)) list.Add(sib);
                }
            }
            return list;
        }

        /// <summary>[v7.9] a와 b가 아바타 루트/Humanoid 본이 아닌 같은 상위 오브젝트(2단계 이내) 아래에 있는지</summary>
        private bool SharesVariantParent(Transform a, Transform b, Transform root)
        {
            var humanoid = GetHumanoidBones(out _);
            var p = a.parent;
            for (int depth = 0; depth < 2 && p != null && p != root && !humanoid.Contains(p); depth++, p = p.parent)
                if (b.IsChildOf(p)) return true;
            return false;
        }

        private Ctx BuildContext()
        {
            var c = new Ctx { root = avatar.transform };

            foreach (var b in bodyInfo.bones)
            {
                c.bodyPaths.Add(PathOf(b, c.root));
                var s = b.localScale;
                if (MinAbs(s) < MinValidBaseScale)
                {
                    Debug.LogWarning($"[PopToggle] '{b.name}' 기준 스케일 {s} → (1,1,1)로 보정", b);
                    s = Vector3.one;
                }
                c.bodyScales.Add(s);
                c.bodyEulers.Add(b.localEulerAngles);
            }
            if (bodyInfo.renderer != null)
            {
                c.bodyRendererPath = PathOf(bodyInfo.renderer.transform, c.root);
                c.bodyRendererType = bodyInfo.renderer.GetType();
                c.bodySeparate = bodyInfo.separate;
            }
            c.hideRenderer = c.bodySeparate && hideRendererWhileHidden;

            // [v5] 등장 시 켤 GameObject 목록: 메쉬 오브젝트 + 그 상위(아바타 루트·Humanoid 본 제외)
            //      SPS 루트처럼 상위 오브젝트가 꺼져 있어도 확실히 보이게 함
            if (bodyInfo.renderer != null)
            {
                var humanoid = GetHumanoidBones(out _);
                // [v7.6] 같은 본을 쓰는 다른 버전 메쉬(예: uped / downed) 감지 → 기존 전환 기믹을 존중
                var variants = FindBodyVariants(c.root);
                c.variantNames = variants.Select(x => x.name).ToList();
                c.respectVariants = variants.Count > 0 && !hideOtherVariants;   // [v7.10]
                // [v7.10] 숨김 모드: 각 다른 버전에서, 지정한 메쉬와 갈라지는 지점의 오브젝트를 벗은 동안 끔
                if (hideOtherVariants)
                    foreach (var vr in variants)
                    {
                        var vt = vr.transform;
                        while (vt.parent != null && vt.parent != c.root && !bodyInfo.renderer.transform.IsChildOf(vt.parent)) vt = vt.parent;
                        if (bodyInfo.renderer.transform.IsChildOf(vt)) continue;   // 안전장치: 지정한 메쉬를 포함하면 끄지 않음
                        string vp = PathOf(vt, c.root);
                        if (!c.variantHidePaths.Contains(vp)) c.variantHidePaths.Add(vp);
                    }
                // [v7.10] 직접 지정 + 이름 짝(uped↔downed 등)으로 찾은 다른 버전도 끔
                if (hideOtherVariants)
                    foreach (var mt in ManualAndPairedVariants())
                    {
                        if (mt == null || !mt.IsChildOf(c.root) || mt == c.root || bodyInfo.renderer.transform.IsChildOf(mt)) continue;
                        string mp = PathOf(mt, c.root);
                        if (!c.variantHidePaths.Contains(mp)) { c.variantHidePaths.Add(mp); c.variantNames.Add(mt.name); }
                    }
                // [v7.11] 원래 기믹의 버전 전환 토글 찾기 → 벗은 동안에도 그 토글을 따라 보일 쪽을 바꿈
                if (hideOtherVariants && followVariantToggle && c.variantHidePaths.Count > 0)
                {
                    c.alt = DetectVariantToggle(c);
                    if (c.alt != null)
                    {
                        c.altShowPath = PathOf(c.alt.altObject, c.root);
                        var own = bodyInfo.renderer.transform;
                        while (own.parent != null && own.parent != c.root && !c.alt.altObject.IsChildOf(own.parent)) own = own.parent;
                        c.chosenOwnPath = own.IsChildOf(c.alt.altObject) || c.alt.altObject.IsChildOf(own) ? null : PathOf(own, c.root);
                    }
                }
                for (var t = bodyInfo.renderer.transform; t != null && t != c.root; t = t.parent)
                {
                    if (humanoid.Contains(t)) break;
                    if (clothing != null && clothing.IsChildOf(t) && t != bodyInfo.renderer.transform) continue; // 바지까지 포함하는 상위는 이미 켜져 있음
                    // [v7.6] 다른 버전을 포함하지 않는 오브젝트(= 이 버전만의 오브젝트)는 강제로 켜지 않음
                    //        → 기존 기믹이 끈 버전이 같이 튀어나오는 문제 방지. 공통 상위(SPS 루트 등)는 계속 켬
                    if (!hideOtherVariants && variants.Count > 0 && !variants.Any(v => v.transform.IsChildOf(t))) continue;   // [v7.10] 숨김 모드면 지정한 쪽은 강제로 켬
                    c.visActivePaths.Add(PathOf(t, c.root));
                }
            }
            c.bodyHideShape = (!c.bodySeparate && bodyInfo.renderer is SkinnedMeshRenderer) ? bodyHideBlendShape : "";

            // [v7] 같이 조절할 셰이프키 (잘못된 항목은 건너뜀, 생성은 계속)
            if (shapeSyncs != null)
            {
                var seen = new HashSet<string>();
                foreach (var e in shapeSyncs)
                {
                    if (e == null || e.renderer == null || string.IsNullOrEmpty(e.shape)) continue;
                    if (!e.renderer.transform.IsChildOf(c.root)) { Debug.LogWarning($"[PopToggle] '{e.renderer.name}'은 아바타 하위가 아니라 셰이프키 연동에서 건너뜀", e.renderer); continue; }
                    if (e.renderer.sharedMesh == null || e.renderer.sharedMesh.GetBlendShapeIndex(e.shape) < 0) { Debug.LogWarning($"[PopToggle] '{e.renderer.name}'에 셰이프키 '{e.shape}'가 없어 건너뜀", e.renderer); continue; }
                    string path = PathOf(e.renderer.transform, c.root);
                    if (e.renderer.transform == clothing && clothInfo.mode == SlideMode.BlendShape && e.shape == clothBlendShape)
                    { Debug.LogWarning($"[PopToggle] '{e.shape}'는 바지 내림 셰이프키와 같아 건너뜀", e.renderer); continue; }
                    if (!seen.Add(path + "|" + e.shape)) continue;
                    c.shapeSyncs.Add((path, e.shape, Mathf.Clamp(e.onValue, 0f, 100f), Mathf.Clamp(e.offValue, 0f, 100f)));
                    // [v7.5] 같이 올린 메쉬(단추 등)도 같은 값으로
                    if (e.shape == HemLiftShape && e.extras != null)
                        foreach (var x in e.extras)
                        {
                            if (x == null || !x.transform.IsChildOf(c.root) || ShapeIndex(x, HemLiftShape) < 0) continue;
                            string xp = PathOf(x.transform, c.root);
                            if (seen.Add(xp + "|" + HemLiftShape)) c.shapeSyncs.Add((xp, HemLiftShape, Mathf.Clamp(e.onValue, 0f, 100f), Mathf.Clamp(e.offValue, 0f, 100f)));
                        }
                }
            }

            c.clothPath = PathOf(clothing, c.root);
            c.clothType = clothInfo.renderer.GetType();
            c.slideMode = clothInfo.mode == SlideMode.Warning ? SlideMode.FadeOnly : clothInfo.mode;
            if (c.slideMode == SlideMode.BlendShape) c.blendShape = clothBlendShape;
            if (c.slideMode == SlideMode.Transform)
            {
                c.slidePath = PathOf(clothInfo.slideTransform, c.root);
                c.slidePos = clothInfo.slideTransform.localPosition;
            }
            if (useFade)
            {
                c.canFade = true;
                var mat = clothInfo.renderer.sharedMaterial;
                if (mat != null && mat.HasProperty(colorProperty)) c.baseColor = mat.GetColor(colorProperty);
                else Debug.LogWarning($"[PopToggle] '{clothing.name}' 머티리얼에 '{colorProperty}'가 없습니다. Fade가 보이지 않을 수 있습니다.");
            }

            c.duration = totalDuration;
            c.clothEnd = totalDuration * clothingPortion;
            c.popStart = Mathf.Min(totalDuration * popStartNormalized, totalDuration - 2f / FrameRate);
            c.pbOn = c.popStart + (totalDuration - c.popStart) * pbEnableNormalized;
            return c;
        }

        // =============================================================================
        // [v4] PhysBone: 기존 것 우선, 설정 덮어쓰지 않음
        // =============================================================================

        /// <summary>
        /// BodyPart 루트 본과 관련된 기존 PhysBone 목록.
        ///  - 루트가 대상 본이거나 그 하위에 있는 것
        ///  - 루트가 대상 본의 조상이면서 대상 본을 Ignore하지 않는 것 (대상 본을 움직이는 체인)
        /// </summary>
        private List<VRCPhysBone> FindRelatedPhysBones(Transform target)
        {
            var list = new List<VRCPhysBone>();
            var humanoid = GetHumanoidBones(out _);
            foreach (var pb in avatar.GetComponentsInChildren<VRCPhysBone>(true))
            {
                if (pb.gameObject.name == JiggleHolderName) continue;   // [v5] 이 툴 전용 PhysBone은 "기존"이 아님
                var r = pb.rootTransform != null ? pb.rootTransform : pb.transform;
                bool below = r == target || r.IsChildOf(target);
                // Hips 등 Humanoid 본에 루트를 둔 PhysBone(치마 등)은 제외 → 다른 의상 PhysBone을 건드리지 않음
                bool above = target.IsChildOf(r) && r != target && !humanoid.Contains(r) &&
                             !(pb.ignoreTransforms != null && pb.ignoreTransforms.Any(i => i != null && target.IsChildOf(i)));
                if (below || above) list.Add(pb);
            }
            return list;
        }

        /// <summary>[v5] 이 툴 PhysBone을 만들지 여부</summary>
        private bool WillAddOwnPhysBone(List<VRCPhysBone> existing)
        {
            switch (physBoneMode)
            {
                case PhysBoneMode.AlwaysAdd: return true;
                case PhysBoneMode.SkipIfExisting: return existing.Count == 0;
                default: return false;
            }
        }

        /// <summary>
        /// [v5] 이 툴 전용 PhysBone 생성/갱신.
        ///  - 대상 본 아래 "P_Jiggle" 오브젝트에 붙이고 Root Transform = 대상 본
        ///  - 기존 PhysBone은 읽기만 하고 절대 수정하지 않음
        ///  - 만들지 않는 경우 이전에 만든 P_Jiggle 오브젝트를 정리
        /// </summary>
        private VRCPhysBone SetupOwnPhysBone()
        {
            var target = bodyInfo.bones[0];
            var existing = FindRelatedPhysBones(target);
            var holderT = target.Find(JiggleHolderName);

            if (!WillAddOwnPhysBone(existing))
            {
                if (holderT != null) Undo.DestroyObjectImmediate(holderT.gameObject);
                return null;
            }

            var holder = holderT != null ? holderT.gameObject : CreateChild(target, JiggleHolderName);
            var pb = holder.GetComponent<VRCPhysBone>();
            if (pb == null) pb = Undo.AddComponent<VRCPhysBone>(holder);
            Undo.RecordObject(pb, "Configure PhysBone");

            pb.rootTransform = target;
            pb.integrationType = VRCPhysBoneBase.IntegrationType.Advanced;
            pb.pull = pbPull;
            pb.spring = pbSpring;
            pb.stiffness = pbStiffness;
            pb.gravity = 0f;
            pb.immobileType = VRCPhysBoneBase.ImmobileType.AllMotion;
            pb.immobile = pbImmobile;
            pb.limitType = VRCPhysBoneBase.LimitType.Angle;
            pb.maxAngleX = pbMaxAngle;
            pb.allowGrabbing = VRCPhysBoneBase.AdvancedBool.False;
            pb.allowPosing = VRCPhysBoneBase.AdvancedBool.False;

            // 자기 홀더 오브젝트 + 다른 PhysBone이 담당하는 하위 체인은 제외 (중복 시뮬레이션/Cyclic 방지)
            pb.ignoreTransforms = new List<Transform> { holder.transform };
            foreach (var other in avatar.GetComponentsInChildren<VRCPhysBone>(true))
            {
                if (other == pb) continue;
                var otherRoot = other.rootTransform != null ? other.rootTransform : other.transform;
                if (otherRoot != target && otherRoot.IsChildOf(target) && !pb.ignoreTransforms.Contains(otherRoot))
                    pb.ignoreTransforms.Add(otherRoot);
            }
            if (existing.Any(e => (e.rootTransform != null ? e.rootTransform : e.transform) == target))
                Debug.LogWarning($"[PopToggle] 기존 PhysBone이 '{target.name}'을 루트로 쓰는데 '항상 추가' 모드입니다. 같은 본을 두 PhysBone이 움직여 떨릴 수 있습니다.");

            bool hasRealChild = target.Cast<Transform>().Any(ch => ch != holder.transform);
            pb.endpointPosition = hasRealChild ? Vector3.zero : new Vector3(0f, pbEndpointLength, 0f);
            pb.enabled = true;
            EditorUtility.SetDirty(pb);
            return pb;
        }

        // =============================================================================
        // 씬 구성: 사운드 / Contact (v3 유지)
        // =============================================================================

        private GameObject SetupSound()
        {
            Transform parent = bodyInfo.bones[0].parent != null ? bodyInfo.bones[0].parent : avatar.transform;
            var go = FindOrCreateChild(parent, $"{parameterName}_SFX");
            Undo.RecordObject(go.transform, "Place SFX");
            go.transform.position = bodyInfo.bones[0].position;

            var src = go.GetComponent<AudioSource>();
            if (src == null) src = Undo.AddComponent<AudioSource>(go);
            Undo.RecordObject(src, "Configure SFX");
            src.clip = soundClip;
            src.playOnAwake = true;
            src.loop = false;
            src.volume = soundVolume;
            src.spatialBlend = 1f;
            src.rolloffMode = AudioRolloffMode.Linear;
            src.minDistance = 0.3f;
            src.maxDistance = soundMaxDistance;
            src.dopplerLevel = 0f;

            Undo.RecordObject(go, "Disable SFX");
            go.SetActive(false);
            EditorUtility.SetDirty(src);
            return go;
        }

        private void SetupContacts()
        {
            GetHumanoidBones(out var hips);
            var holder = FindOrCreateChild(hips, $"{parameterName}_Contacts");
            Undo.RecordObject(holder.transform, "Place Contacts");
            holder.transform.localPosition = Vector3.zero;
            holder.transform.localRotation = Quaternion.identity;

            var waist = FindOrCreateChild(holder.transform, "WaistGrab");
            Undo.RecordObject(waist.transform, "Place WaistGrab");
            waist.transform.position = hips.position + Vector3.up * waistOffsetUp;
            ConfigureReceiver(waist, ContactReceiver.ReceiverType.Constant, PTouch, waistRadius);

            var pull = FindOrCreateChild(holder.transform, "PullZone");
            Undo.RecordObject(pull.transform, "Place PullZone");
            pull.transform.position = hips.position + Vector3.down * pullZoneOffsetDown;
            ConfigureReceiver(pull, ContactReceiver.ReceiverType.Proximity, PPull, pullZoneRadius);
        }

        private void ConfigureReceiver(GameObject go, ContactReceiver.ReceiverType type, string param, float worldRadius)
        {
            var rc = go.GetComponent<VRCContactReceiver>();
            if (rc == null) rc = Undo.AddComponent<VRCContactReceiver>(go);
            Undo.RecordObject(rc, "Configure Contact Receiver");
            float scale = Mathf.Max(Mathf.Abs(go.transform.lossyScale.x), 1e-6f);
            rc.rootTransform = go.transform;
            rc.shapeType = ContactBase.ShapeType.Sphere;
            rc.position = Vector3.zero;
            rc.radius = worldRadius / scale;
            rc.collisionTags = new List<string> { "Hand", "Finger" };
            rc.allowSelf = allowSelfContact;
            rc.allowOthers = true;
            rc.localOnly = true;
            rc.receiverType = type;
            rc.parameter = param;
            EditorUtility.SetDirty(rc);
        }

        // =============================================================================
        // 애니메이션 클립
        // =============================================================================
        //  [v4] 바지 클립과 BodyPart 클립을 완전히 분리.
        //       바지 클립은 BodyPart를 전혀 건드리지 않고, BodyPart 클립은 바지를 건드리지 않는다.
        //       BodyPart 클립에는 GameObject Active 키가 없다.
        // =============================================================================

        // ---------------- 바지 ----------------

        private void KeyClothSlide(AnimationClip clip, Ctx c, (float t, float a)[] pts, Func<(float, float)[], AnimationCurve> make)
        {
            float end = pts.Last().t;
            switch (c.slideMode)
            {
                case SlideMode.BlendShape:
                    SetCurve(clip, c.clothPath, typeof(SkinnedMeshRenderer), $"blendShape.{c.blendShape}", make(pts.Select(p => (p.t, p.a * 100f)).ToArray()));
                    break;
                case SlideMode.Transform:
                    SetCurve(clip, c.slidePath, typeof(Transform), "m_LocalPosition.x", Constant((0f, c.slidePos.x), (end, c.slidePos.x)));
                    SetCurve(clip, c.slidePath, typeof(Transform), "m_LocalPosition.y", make(pts.Select(p => (p.t, c.slidePos.y - slideDistance * p.a)).ToArray()));
                    SetCurve(clip, c.slidePath, typeof(Transform), "m_LocalPosition.z", Constant((0f, c.slidePos.z), (end, c.slidePos.z)));
                    break;
            }
        }

        private void KeyClothAlpha(AnimationClip clip, Ctx c, (float t, float alpha)[] pts, Func<(float, float)[], AnimationCurve> make)
        {
            if (!c.canFade) return;
            float end = pts.Last().t;
            string p = $"material.{colorProperty}";
            SetCurve(clip, c.clothPath, c.clothType, p + ".r", Constant((0f, c.baseColor.r), (end, c.baseColor.r)));
            SetCurve(clip, c.clothPath, c.clothType, p + ".g", Constant((0f, c.baseColor.g), (end, c.baseColor.g)));
            SetCurve(clip, c.clothPath, c.clothType, p + ".b", Constant((0f, c.baseColor.b), (end, c.baseColor.b)));
            SetCurve(clip, c.clothPath, c.clothType, p + ".a", make(pts.Select(x => (x.t, x.alpha * c.baseColor.a)).ToArray()));
        }

        /// <summary>[v7] 다른 메쉬 셰이프키: a = 0(입음) ~ 1(벗음) 을 입었을 때 값 ~ 벗었을 때 값으로 보간</summary>
        private static void KeyShapeSync(AnimationClip clip, Ctx c, (float t, float a)[] pts, Func<(float, float)[], AnimationCurve> make)
        {
            foreach (var s in c.shapeSyncs)
                SetCurve(clip, s.path, typeof(SkinnedMeshRenderer), $"blendShape.{s.shape}",
                    make(pts.Select(p => (p.t, Mathf.Lerp(s.off, s.on, p.a))).ToArray()));
        }

        private void KeyClothActive(AnimationClip clip, Ctx c, AnimationCurve active)
            => SetCurve(clip, c.clothPath, typeof(GameObject), "m_IsActive", active);

        private AnimationClip BuildClothWorn(Ctx c)
        {
            var clip = NewClip($"{parameterName}_Cloth_Worn");
            float f = 1f / FrameRate;
            KeyClothActive(clip, c, Constant((0f, 1f), (f, 1f)));
            KeyClothSlide(clip, c, new[] { (0f, 0f), (f, 0f) }, Constant);
            KeyClothAlpha(clip, c, new[] { (0f, 1f), (f, 1f) }, Constant);
            KeyShapeSync(clip, c, new[] { (0f, 0f), (f, 0f) }, Constant);   // [v7]
            return clip;
        }

        /// <summary>잡혀 있는 동안: 길이 1초, Motion Time = P_Pull</summary>
        private AnimationClip BuildClothPull(Ctx c)
        {
            var clip = NewClip($"{parameterName}_Cloth_Pull");
            KeyClothActive(clip, c, Constant((0f, 1f), (1f, 1f)));
            KeyClothSlide(clip, c, new[] { (0f, 0f), (1f, pullMaxRatio) }, Linear);
            KeyClothAlpha(clip, c, new[] { (0f, 1f), (1f, 1f) }, Constant);
            KeyShapeSync(clip, c, new[] { (0f, 0f), (1f, pullMaxRatio) }, Linear);   // [v7] 당긴 만큼 비례
            return clip;
        }

        /// <summary>바지가 허벅지를 타고 가속하며 내려가고, 후반에 Fade → 비활성</summary>
        private AnimationClip BuildClothDrop(Ctx c)
        {
            var clip = NewClip($"{parameterName}_Cloth_Drop");
            float D = c.duration, E = c.clothEnd;
            KeyClothSlide(clip, c, new[] { (0f, 0f), (E * 0.35f, 0.10f), (E * 0.70f, 0.50f), (E, 1f), (D, 1f) }, Smooth);
            KeyClothAlpha(clip, c, new[] { (0f, 1f), (E * fadeStartRatio, 1f), (E, 0f), (D, 0f) }, Smooth);
            KeyClothActive(clip, c, Constant((0f, 1f), (E, 0f), (D, 0f)));
            KeyShapeSync(clip, c, new[] { (0f, 0f), (E * 0.45f, 1f), (D, 1f) }, Smooth);   // [v7] 바지가 내려가는 앞부분에서 변경 완료
            return clip;
        }

        private AnimationClip BuildClothOff(Ctx c)
        {
            var clip = NewClip($"{parameterName}_Cloth_Off");
            float f = 1f / FrameRate;
            KeyClothActive(clip, c, Constant((0f, 0f), (f, 0f)));
            KeyClothSlide(clip, c, new[] { (0f, 1f), (f, 1f) }, Constant);
            KeyClothAlpha(clip, c, new[] { (0f, 0f), (f, 0f) }, Constant);
            KeyShapeSync(clip, c, new[] { (0f, 1f), (f, 1f) }, Constant);   // [v7]
            return clip;
        }

        // ---------------- BodyPart ----------------

        /// <summary>
        /// Hidden: 스케일 ≒ 0 + 관련 PhysBone Off
        ///  [v4] 회전/GameObject는 키하지 않음. Renderer·셰이프키는 사용자가 켠 경우에만.
        /// </summary>
        private AnimationClip BuildBodyHidden(Ctx c)
        {
            var clip = NewClip($"{parameterName}_Body_Hidden");
            float f = 1f / FrameRate;
            for (int i = 0; i < c.bodyPaths.Count; i++)
                SetVector(clip, c.bodyPaths[i], typeof(Transform), "m_LocalScale", c.bodyScales[i] * HiddenScale);
            foreach (var p in c.pbPaths) SetCurve(clip, p, typeof(VRCPhysBone), "m_Enabled", Constant((0f, 0f), (f, 0f)));
            KeyBodyAux(clip, c, Constant((0f, 0f), (f, 0f)));
            return clip;
        }

        /// <summary>Pop: 스케일 바운스 + 회전 킥 + PhysBone 지연 활성. 끝나면 레이어가 물러남(Released)</summary>
        private AnimationClip BuildBodyPop(Ctx c)
        {
            var clip = NewClip($"{parameterName}_Body_Pop");
            float D = c.duration;
            var bounce = BuildBounceKeys(c.popStart, D);

            for (int i = 0; i < c.bodyPaths.Count; i++)
            {
                var s = c.bodyScales[i];
                var e = c.bodyEulers[i];
                SetCurve(clip, c.bodyPaths[i], typeof(Transform), "m_LocalScale.x", Smooth(bounce.Select(k => (k.time, k.factor * s.x)).ToArray()));
                SetCurve(clip, c.bodyPaths[i], typeof(Transform), "m_LocalScale.y", Smooth(bounce.Select(k => (k.time, k.factor * s.y)).ToArray()));
                SetCurve(clip, c.bodyPaths[i], typeof(Transform), "m_LocalScale.z", Smooth(bounce.Select(k => (k.time, k.factor * s.z)).ToArray()));
                if (kickAngle > 0f)
                {
                    SetCurve(clip, c.bodyPaths[i], typeof(Transform), "localEulerAnglesRaw.x", Smooth(bounce.Select(k => (k.time, e.x + k.kick * kickAngle)).ToArray()));
                    SetCurve(clip, c.bodyPaths[i], typeof(Transform), "localEulerAnglesRaw.y", Constant((0f, e.y), (D, e.y)));
                    SetCurve(clip, c.bodyPaths[i], typeof(Transform), "localEulerAnglesRaw.z", Constant((0f, e.z), (D, e.z)));
                }
            }
            foreach (var p in c.pbPaths) SetCurve(clip, p, typeof(VRCPhysBone), "m_Enabled", Constant((0f, 0f), (c.pbOn, 1f), (D, 1f)));
            KeyBodyAux(clip, c, Constant((0f, 0f), (c.popStart, 1f), (D, 1f)));
            return clip;
        }

        /// <summary>[v4] 보조 숨김 수단 (옵션일 때만): Renderer Enabled 또는 숨김 셰이프키</summary>
        private void KeyBodyAux(AnimationClip clip, Ctx c, AnimationCurve visible)
        {
            if (c.bodyRendererPath == null) return;
            // [v5] Renderer Enabled는 가시성 레이어(P_Visibility)로 이동. 여기선 일체형 숨김 셰이프키만.
            if (!string.IsNullOrEmpty(c.bodyHideShape))
                SetCurve(clip, c.bodyRendererPath, typeof(SkinnedMeshRenderer), $"blendShape.{c.bodyHideShape}",
                    Constant(visible.keys.Select(k => (k.time, (1f - k.value) * 100f)).ToArray()));
        }

        private AnimationClip BuildJiggleOff(Ctx c)
        {
            var clip = NewClip($"{parameterName}_Jiggle_Off");
            foreach (var p in c.pbPaths) SetConst(clip, p, typeof(VRCPhysBone), "m_Enabled", 0f);
            return clip;
        }

        /// <summary>
        /// [v5] 벗은 동안 유지되는 가시성 클립
        ///  - 메쉬 오브젝트와 상위 오브젝트 Active = 1 (0초부터)
        ///  - Renderer Enabled = 등장 시작 시점에 1 (그 전엔 0 → 스케일 0 동안 뿌리가 늘어나 보이는 것 방지)
        ///  비루프 클립이라 끝난 뒤에도 마지막 값(전부 1)이 유지됨
        /// </summary>
        private AnimationClip BuildVisShow(Ctx c)
        {
            var clip = NewClip($"{parameterName}_Vis_Show");
            float D = c.duration;
            foreach (var p in c.visActivePaths) SetCurve(clip, p, typeof(GameObject), "m_IsActive", Constant((0f, 1f), (D, 1f)));
            foreach (var vp in c.variantHidePaths) SetCurve(clip, vp, typeof(GameObject), "m_IsActive", Constant((0f, 0f), (D, 0f)));   // [v7.10] 다른 버전 끄기
            if (!c.respectVariants)   // [v7.6] 다른 버전을 기존 기믹에 맡길 때는 Renderer도 맡김
                SetCurve(clip, c.bodyRendererPath, c.bodyRendererType, "m_Enabled", Constant((0f, 0f), (c.popStart, 1f), (D, 1f)));
            return clip;
        }

        /// <summary>[v5] 입은 동안 Renderer Off (옵션)</summary>
        /// <summary>[v7.11] 원래 기믹이 다른 버전을 고른 동안: 그 버전을 켜고, 지정한 메쉬 쪽은 끔</summary>
        private AnimationClip BuildVisShowAlt(Ctx c)
        {
            var clip = NewClip($"{parameterName}_Vis_ShowAlt");
            float D = c.duration;
            foreach (var p in c.visActivePaths)
                if (p != c.chosenOwnPath && !(c.chosenOwnPath != null && p.StartsWith(c.chosenOwnPath + "/")))
                    SetCurve(clip, p, typeof(GameObject), "m_IsActive", Constant((0f, 1f), (D, 1f)));
            foreach (var vp in c.variantHidePaths)
                SetCurve(clip, vp, typeof(GameObject), "m_IsActive", vp == c.altShowPath ? Constant((0f, 1f), (D, 1f)) : Constant((0f, 0f), (D, 0f)));
            if (!c.variantHidePaths.Contains(c.altShowPath))
                SetCurve(clip, c.altShowPath, typeof(GameObject), "m_IsActive", Constant((0f, 1f), (D, 1f)));
            if (c.chosenOwnPath != null)
                SetCurve(clip, c.chosenOwnPath, typeof(GameObject), "m_IsActive", Constant((0f, 0f), (D, 0f)));
            return clip;
        }

        private AnimationClip BuildVisHide(Ctx c)
        {
            var clip = NewClip($"{parameterName}_Vis_Hide");
            SetConst(clip, c.bodyRendererPath, c.bodyRendererType, "m_Enabled", 0f);
            return clip;
        }

        private AnimationClip ConstClip(string path, Type type, string prop, float value, string name)
        {
            var clip = NewClip($"{parameterName}_{name}");
            SetConst(clip, path, type, prop, value);
            return clip;
        }

        private AnimationClip DelayedOnClip(Ctx c, string path, Type type, string prop, float onTime, string name)
        {
            var clip = NewClip($"{parameterName}_{name}");
            SetCurve(clip, path, type, prop, Constant((0f, 0f), (onTime, 1f), (c.duration, 1f)));
            return clip;
        }

        private struct BounceKey { public float time, factor, kick; }

        private List<BounceKey> BuildBounceKeys(float start, float end)
        {
            var keys = new List<BounceKey> { new BounceKey { time = 0f, factor = HiddenScale } };
            if (start > 0f) keys.Add(new BounceKey { time = start, factor = HiddenScale });
            float firstPeak = start + (end - start) * 0.35f;
            float seg = (end - firstPeak) / bounceCount;
            for (int i = 0; i < bounceCount; i++)
            {
                float amp = Mathf.Pow(bounceStrength, i);
                float sign = (i % 2 == 0) ? 1f : -1f;
                keys.Add(new BounceKey { time = firstPeak + seg * i, factor = 1f + sign * overshoot * amp, kick = -sign * amp });
            }
            keys.Add(new BounceKey { time = end, factor = 1f });
            return keys;
        }

        // =============================================================================
        // Animator Controller
        // =============================================================================

        private struct LayerIndex { public int cloth, body, vis, jiggle, sound, logic; }

        /// <summary>[v4] 기존 컨트롤러 에셋을 비우고 재사용 (GUID 유지 → MA Merge Animator 참조가 끊기지 않음)</summary>
        private AnimatorController BuildController(string path, Clips clips, out LayerIndex idx)
        {
            var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (ctrl == null) ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
            ClearController(ctrl, path);

            AddParam(ctrl, P, AnimatorControllerParameterType.Bool, false);
            AddParam(ctrl, PSound, AnimatorControllerParameterType.Bool, true);
            AddParam(ctrl, PJiggle, AnimatorControllerParameterType.Bool, true);
            AddParam(ctrl, PGrabbing, AnimatorControllerParameterType.Bool, false);
            if (buildGrab)
            {
                AddParam(ctrl, PGrabOn, AnimatorControllerParameterType.Bool, false);
                AddParam(ctrl, PTouch, AnimatorControllerParameterType.Bool, false);
                AddParam(ctrl, PPull, AnimatorControllerParameterType.Float, false);
                AddParam(ctrl, PIsLocal, AnimatorControllerParameterType.Bool, false);
            }
            // [v7.11] 원래 기믹의 전환 파라미터 (이름이 같으면 MA가 같은 파라미터로 합침)
            if (clips.alt != null && !ctrl.parameters.Any(x => x.name == clips.alt.param))
                AddParam(ctrl, clips.alt.param, clips.alt.type, false);

            // 레이어 인덱스를 먼저 정해 두고(Layer Control이 참조) 순서대로 생성
            idx = new LayerIndex { cloth = 0, body = 1, vis = -1, jiggle = -1, sound = -1, logic = -1 };
            int next = 2;
            if (clips.visShow != null || clips.visHide != null) idx.vis = next++;   // [v5]
            if (clips.jiggleOff != null) idx.jiggle = next++;
            if (clips.sfxPlay != null) idx.sound = next++;
            if (buildGrab) idx.logic = next++;

            BuildClothLayer(ctrl, clips);
            BuildBodyLayer(ctrl, clips, idx.body);
            if (idx.vis >= 0) BuildVisibilityLayer(ctrl, clips, idx.vis);
            if (idx.jiggle >= 0) BuildJiggleLayer(ctrl, clips, idx.jiggle);
            if (idx.sound >= 0) BuildSoundLayer(ctrl, clips);
            if (idx.logic >= 0) BuildGrabLogicLayer(ctrl);

            EditorUtility.SetDirty(ctrl);
            return ctrl;
        }

        /// <summary>레이어/파라미터/하위 에셋(상태머신·상태·전이·Behaviour) 모두 제거</summary>
        private static void ClearController(AnimatorController ctrl, string path)
        {
            while (ctrl.layers.Length > 0) ctrl.RemoveLayer(0);
            while (ctrl.parameters.Length > 0) ctrl.RemoveParameter(0);
            foreach (var sub in AssetDatabase.LoadAllAssetsAtPath(path))
                if (sub != null && sub != ctrl && !(sub is AnimationClip)) Object.DestroyImmediate(sub, true);
        }

        /// <summary>
        /// 0. 바지 레이어
        ///   Worn ─(Grabbing && !P)─▶ Pulling ─(!Grabbing && !P)─▶ Worn
        ///   Worn / Pulling ─(P)─▶ Drop ─(Exit)─▶ Off
        ///   Drop / Off ─(!P)─▶ Worn
        /// </summary>
        private void BuildClothLayer(AnimatorController ctrl, Clips clips)
        {
            var sm = NewLayer(ctrl, $"{parameterName}_Cloth", 1f);
            var sWorn = AddState(sm, "Worn", clips.clothWorn, new Vector3(300, 0));
            var sPull = clips.clothPull != null ? AddState(sm, "Pulling", clips.clothPull, new Vector3(300, 120)) : null;
            var sDrop = AddState(sm, "Drop", clips.clothDrop, new Vector3(600, 60));
            var sOff = AddState(sm, "Off", clips.clothOff, new Vector3(850, 60));
            sm.defaultState = sWorn;

            if (sPull != null)
            {
                sPull.timeParameterActive = true;
                sPull.timeParameter = PPull;
                var t = Trans(sWorn, sPull, 0.1f);
                t.AddCondition(AnimatorConditionMode.If, 0, PGrabbing);
                t.AddCondition(AnimatorConditionMode.IfNot, 0, P);
                t = Trans(sPull, sWorn, clothReturnBlend);
                t.AddCondition(AnimatorConditionMode.IfNot, 0, PGrabbing);
                t.AddCondition(AnimatorConditionMode.IfNot, 0, P);
                Trans(sPull, sDrop, 0.08f).AddCondition(AnimatorConditionMode.If, 0, P);
            }
            Trans(sWorn, sDrop, 0f).AddCondition(AnimatorConditionMode.If, 0, P);

            var exit = sDrop.AddTransition(sOff);
            exit.hasExitTime = true; exit.exitTime = 1f; exit.duration = 0f; exit.hasFixedDuration = true;

            Trans(sDrop, sWorn, clothReturnBlend).AddCondition(AnimatorConditionMode.IfNot, 0, P);
            Trans(sOff, sWorn, clothReturnBlend).AddCondition(AnimatorConditionMode.IfNot, 0, P);
        }

        /// <summary>
        /// [v4] 1. BodyPart 레이어  ★ 기존 MA 기능 보존의 핵심
        ///   Hidden (Layer Weight → 1 즉시)  ─(P)─▶  Pop (Weight 1)  ─(Exit)─▶  Released (Weight → 0, releaseBlendTime)
        ///   Pop / Released ─(!P)─▶ Hidden
        ///
        ///   Released는 모션이 없는 빈 상태 + 레이어 Weight 0
        ///   → 등장 후에는 이 레이어가 BodyPart의 스케일/회전/PhysBone을 전혀 덮어쓰지 않음
        ///   → 크기 조절·발기 등 기존 MA 레이어가 그대로 동작
        /// </summary>
        private void BuildBodyLayer(AnimatorController ctrl, Clips clips, int selfIndex)
        {
            var sm = NewLayer(ctrl, $"{parameterName}_Body", 1f);
            var sHidden = AddState(sm, "Hidden", clips.bodyHidden, new Vector3(300, 60));
            var sPop = AddState(sm, "Pop", clips.bodyPop, new Vector3(600, 60));
            var sReleased = AddState(sm, "Released", null, new Vector3(850, 60));
            sm.defaultState = sHidden;

            AddLayerControl(sHidden, selfIndex, 1f, 0f);
            AddLayerControl(sPop, selfIndex, 1f, 0f);
            AddLayerControl(sReleased, selfIndex, 0f, releaseBlendTime);

            Trans(sHidden, sPop, 0f).AddCondition(AnimatorConditionMode.If, 0, P);
            var exit = sPop.AddTransition(sReleased);
            exit.hasExitTime = true; exit.exitTime = 1f; exit.duration = 0f; exit.hasFixedDuration = true;
            Trans(sPop, sHidden, 0f).AddCondition(AnimatorConditionMode.IfNot, 0, P);
            Trans(sReleased, sHidden, 0f).AddCondition(AnimatorConditionMode.IfNot, 0, P);
        }

        /// <summary>
        /// [v5] 가시성 레이어
        ///   Neutral (빈 상태, Weight → 0)  : 입은 동안 기존 SPS/토글이 Renderer·Active를 그대로 제어
        ///   HiddenAux (Weight 1)           : "입은 동안 Renderer 끄기" 옵션일 때만 사용
        ///   Visible (Weight 1)             : 벗은 동안 Renderer=1, 메쉬/상위 Active=1 강제 유지 → 등장 시 무조건 보임
        ///   P가 false가 되면 기본 상태로 돌아가 제어권 반납
        /// </summary>
        private void BuildVisibilityLayer(AnimatorController ctrl, Clips clips, int selfIndex)
        {
            var sm = NewLayer(ctrl, $"{parameterName}_Visibility", clips.visHide != null ? 1f : 0f);
            AnimatorState sIdle = clips.visHide != null
                ? AddState(sm, "HiddenAux", clips.visHide, new Vector3(300, 60))
                : AddState(sm, "Neutral", null, new Vector3(300, 60));
            AddLayerControl(sIdle, selfIndex, clips.visHide != null ? 1f : 0f, 0f);
            sm.defaultState = sIdle;

            if (clips.visShow != null)
            {
                var sShow = AddState(sm, "Visible", clips.visShow, new Vector3(600, 60));
                AddLayerControl(sShow, selfIndex, 1f, 0f);
                if (clips.visShowAlt != null && clips.alt != null)   // [v7.11] 원래 기믹의 전환 토글을 따라감
                {
                    var a = clips.alt;
                    var sAlt = AddState(sm, "VisibleAlt", clips.visShowAlt, new Vector3(600, 180));
                    AddLayerControl(sAlt, selfIndex, 1f, 0f);
                    var t1 = Trans(sIdle, sAlt, 0f); t1.AddCondition(AnimatorConditionMode.If, 0, P); t1.AddCondition(a.mode, a.threshold, a.param);
                    Trans(sAlt, sIdle, 0f).AddCondition(AnimatorConditionMode.IfNot, 0, P);
                    Trans(sShow, sAlt, 0f).AddCondition(a.mode, a.threshold, a.param);
                    Trans(sAlt, sShow, 0f).AddCondition(Negate(a.mode), a.threshold, a.param);
                }
                Trans(sIdle, sShow, 0f).AddCondition(AnimatorConditionMode.If, 0, P);
                Trans(sShow, sIdle, 0f).AddCondition(AnimatorConditionMode.IfNot, 0, P);
            }
            else
            {
                // 강제 표시 OFF + 숨김 옵션 ON: 벗으면 Neutral(Weight 0)로 물러남
                var sNeutral = AddState(sm, "Neutral", null, new Vector3(600, 60));
                AddLayerControl(sNeutral, selfIndex, 0f, 0f);
                Trans(sIdle, sNeutral, 0f).AddCondition(AnimatorConditionMode.If, 0, P);
                Trans(sNeutral, sIdle, 0f).AddCondition(AnimatorConditionMode.IfNot, 0, P);
            }
        }

        /// <summary>
        /// [v4] 2. 출렁임 레이어
        ///   On  : 빈 상태 + Weight 0 → 개입하지 않음
        ///   Off : "이 툴 전용 PhysBone(P_Jiggle)"의 Enabled = 0 + Weight 1
        ///   [v5] 기존 PhysBone은 클립에 들어가지 않으므로 출렁임 OFF여도 기존 기믹은 그대로 동작
        /// </summary>
        private void BuildJiggleLayer(AnimatorController ctrl, Clips clips, int selfIndex)
        {
            var sm = NewLayer(ctrl, $"{parameterName}_Jiggle", 0f);
            var sOn = AddState(sm, "On", null, new Vector3(300, 60));
            var sOff = AddState(sm, "Off", clips.jiggleOff, new Vector3(600, 60));
            sm.defaultState = sOn;
            AddLayerControl(sOn, selfIndex, 0f, 0f);
            AddLayerControl(sOff, selfIndex, 1f, 0f);
            Trans(sOn, sOff, 0f).AddCondition(AnimatorConditionMode.IfNot, 0, PJiggle);
            Trans(sOff, sOn, 0f).AddCondition(AnimatorConditionMode.If, 0, PJiggle);
        }

        /// <summary>3. 사운드: P && Sound → SFX 오브젝트 등장 타이밍에 활성 (Play On Awake)</summary>
        private void BuildSoundLayer(AnimatorController ctrl, Clips clips)
        {
            var sm = NewLayer(ctrl, $"{parameterName}_Sound", 1f);
            var sOff = AddState(sm, "Off", clips.sfxOff, new Vector3(300, 60));
            var sOn = AddState(sm, "On", clips.sfxPlay, new Vector3(600, 60));
            sm.defaultState = sOff;
            var t = Trans(sOff, sOn, 0f);
            t.AddCondition(AnimatorConditionMode.If, 0, P);
            t.AddCondition(AnimatorConditionMode.If, 0, PSound);
            Trans(sOn, sOff, 0f).AddCondition(AnimatorConditionMode.IfNot, 0, P);
            Trans(sOn, sOff, 0f).AddCondition(AnimatorConditionMode.IfNot, 0, PSound);
        }

        /// <summary>
        /// 4. 잡기 판정 (아바타 주인만)  [v4] Stage=3 → P=true
        ///   Remote ─(IsLocal)─▶ Idle
        ///   Idle ─(Touch && GrabOn && !P)─▶ Grabbing     Driver: Grabbing = 1
        ///   Grabbing ─(Pull > drop)─▶ Drop                Driver: P = 1, Grabbing = 0
        ///   Grabbing ─(!Touch && Pull < release) | !GrabOn | P ─▶ Release   Driver: Grabbing = 0
        /// </summary>
        private void BuildGrabLogicLayer(AnimatorController ctrl)
        {
            var sm = NewLayer(ctrl, $"{parameterName}_GrabLogic", 1f);
            var sRemote = AddState(sm, "Remote", null, new Vector3(300, 0));
            var sIdle = AddState(sm, "Idle", null, new Vector3(300, 120));
            var sGrab = AddState(sm, "Grabbing", null, new Vector3(600, 120));
            var sDrop = AddState(sm, "Drop", null, new Vector3(850, 40));
            var sRelease = AddState(sm, "Release", null, new Vector3(850, 200));
            sm.defaultState = sRemote;

            AddDriver(sGrab, (PGrabbing, 1f));
            AddDriver(sDrop, (P, 1f), (PGrabbing, 0f));
            AddDriver(sRelease, (PGrabbing, 0f));

            Trans(sRemote, sIdle, 0f).AddCondition(AnimatorConditionMode.If, 0, PIsLocal);

            var t = Trans(sIdle, sGrab, 0f);
            t.AddCondition(AnimatorConditionMode.If, 0, PTouch);
            t.AddCondition(AnimatorConditionMode.If, 0, PGrabOn);
            t.AddCondition(AnimatorConditionMode.IfNot, 0, P);

            Trans(sGrab, sDrop, 0f).AddCondition(AnimatorConditionMode.Greater, dropThreshold, PPull);
            t = Trans(sGrab, sRelease, 0f);
            t.AddCondition(AnimatorConditionMode.IfNot, 0, PTouch);
            t.AddCondition(AnimatorConditionMode.Less, releaseThreshold, PPull);
            Trans(sGrab, sRelease, 0f).AddCondition(AnimatorConditionMode.IfNot, 0, PGrabOn);
            Trans(sGrab, sRelease, 0f).AddCondition(AnimatorConditionMode.If, 0, P);

            Trans(sDrop, sIdle, 0f).AddCondition(AnimatorConditionMode.If, 0, P);
            Trans(sRelease, sIdle, 0f).AddCondition(AnimatorConditionMode.IfNot, 0, PGrabbing);
        }

        // ---- 컨트롤러 헬퍼 ----

        private static void AddParam(AnimatorController ctrl, string name, AnimatorControllerParameterType type, bool defaultBool)
            => ctrl.AddParameter(new AnimatorControllerParameter { name = name, type = type, defaultBool = defaultBool });

        private static AnimatorStateMachine NewLayer(AnimatorController ctrl, string name, float weight)
        {
            var sm = new AnimatorStateMachine { name = name, hideFlags = HideFlags.HideInHierarchy };
            AssetDatabase.AddObjectToAsset(sm, ctrl);
            ctrl.AddLayer(new AnimatorControllerLayer { name = name, defaultWeight = weight, stateMachine = sm });
            return sm;
        }

        private AnimatorState AddState(AnimatorStateMachine sm, string name, Motion motion, Vector3 pos)
        {
            var s = sm.AddState(name, pos);
            s.motion = motion;
            s.writeDefaultValues = writeDefaults;
            return s;
        }

        private static AnimatorStateTransition Trans(AnimatorState from, AnimatorState to, float duration)
        {
            var t = from.AddTransition(to);
            t.hasExitTime = false;
            t.exitTime = 0f;
            t.duration = duration;
            t.hasFixedDuration = true;
            t.canTransitionToSelf = false;
            return t;
        }

        private static void AddDriver(AnimatorState state, params (string name, float value)[] sets)
        {
            var d = state.AddStateMachineBehaviour<VRCAvatarParameterDriver>();
            d.localOnly = true;
            d.parameters = sets.Select(s => new VRC_AvatarParameterDriver.Parameter
            {
                type = VRC_AvatarParameterDriver.ChangeType.Set,
                name = s.name,
                value = s.value,
            }).ToList();
        }

        /// <summary>
        /// [v4] VRC Animator Layer Control: 이 컨트롤러 기준 레이어 인덱스를 지정.
        /// Modular Avatar Merge Animator는 병합 시 이 인덱스를 최종 FX 기준으로 자동 보정한다.
        /// (MA 없이 수동 병합할 때는 직접 보정 필요 → 폴백에서 로그로 안내)
        /// </summary>
        private static void AddLayerControl(AnimatorState state, int layer, float goal, float blend)
        {
            var lc = state.AddStateMachineBehaviour<VRCAnimatorLayerControl>();
            lc.playable = VRC_AnimatorLayerControl.BlendableLayer.FX;
            lc.layer = layer;
            lc.goalWeight = goal;
            lc.blendDuration = blend;
        }

        // =============================================================================
        // 검증 로그
        // =============================================================================

        private void VerifyAndLog(Ctx c, Clips clips, AnimatorController controller)
        {
            var sb = new StringBuilder();
            bool ok = true;
            sb.AppendLine($"[PopToggle 검증] {avatar.name} / {parameterName}");

            for (int i = 0; i < c.bodyPaths.Count; i++)
            {
                string path = c.bodyPaths[i];
                var t = c.root.Find(path);
                sb.AppendLine($"● 스케일 대상: {path} → {(t != null ? "경로 OK" : "경로 없음!")}");
                if (t == null) ok = false;

                var curve = AnimationUtility.GetEditorCurve(clips.bodyPop, EditorCurveBinding.FloatCurve(path, typeof(Transform), "m_LocalScale.x"));
                if (curve == null || curve.length == 0) { sb.AppendLine("   Body_Pop: m_LocalScale 키 없음!"); ok = false; }
                else
                {
                    float max = curve.keys.Max(k => k.value);
                    sb.AppendLine($"   Body_Pop: Scale.x 키 {curve.length}개 | 0초={curve.Evaluate(0f):0.###} 등장시작={curve.Evaluate(c.popStart):0.###} 최대={max:0.###} 끝={curve.Evaluate(c.duration):0.###} (기준 {c.bodyScales[i].x:0.###})");
                    if (max <= HiddenScale * 2f) { sb.AppendLine("   → 최대값이 0에 가깝습니다!"); ok = false; }
                }

                // [v4] 기존 MA 컴포넌트 표시 (수정하지 않음)
                if (t != null)
                {
                    var maComps = t.GetComponents<Component>().Where(cp => cp != null && cp.GetType().Namespace != null && cp.GetType().Namespace.StartsWith("nadena.dev.modular_avatar")).ToList();
                    if (maComps.Count > 0) sb.AppendLine($"   기존 MA 컴포넌트(변경 안 함): {string.Join(", ", maComps.Select(m => m.GetType().Name))}");
                    var tScale = FindType(MA_ScaleAdjuster);
                    if (tScale != null && t.GetComponent(tScale) != null)
                        sb.AppendLine("   ⚠ MA Scale Adjuster가 같은 본에 있습니다. 등장 중(약 1초)에만 이 툴의 스케일이 우선하고, 이후엔 Scale Adjuster/기존 기능이 우선합니다.");
                }
            }

            var existingPb = FindRelatedPhysBones(bodyInfo.bones[0]);
            sb.AppendLine($"● 이 툴 PhysBone: " + (c.pbPaths.Count > 0 ? c.pbPaths[0] : "없음 (출렁임 메뉴 생성 안 함)"));
            sb.AppendLine($"● 기존 PhysBone (제어 안 함): " + (existingPb.Count > 0 ? string.Join(", ", existingPb.Select(p => p.name)) : "없음"));

            // [v5] 가시성 검증: 등장 시 반드시 켜지는지
            if (c.bodyRendererPath != null)
            {
                if (clips.visShow != null && c.respectVariants)   // [v7.6]
                    sb.AppendLine($"● 가시성: 다른 버전 메쉬 감지 [{string.Join(", ", c.variantNames)}] → 어느 버전을 보일지는 기존 기믹에 맡김. 공통 상위만 강제 표시 {c.visActivePaths.Count}개");
                else if (clips.visShow != null)
                {
                    var en = AnimationUtility.GetEditorCurve(clips.visShow, EditorCurveBinding.FloatCurve(c.bodyRendererPath, c.bodyRendererType, "m_Enabled"));
                    bool okVis = en != null && en.Evaluate(c.duration) >= 0.5f;
                    sb.AppendLine($"● 가시성: Renderer '{c.bodyRendererPath}' 등장 시 Enabled={(okVis ? "1 (OK)" : "키 없음!")}, Active 강제 {c.visActivePaths.Count}개 [{string.Join(", ", c.visActivePaths.Select(p => p.Split('/').Last()))}]");
                    if (!okVis) ok = false;
                }
                else sb.AppendLine("● 가시성: 강제 표시 OFF → 메쉬가 꺼져 있으면 등장해도 보이지 않습니다.");
                var rend = bodyInfo.renderer;
                if (rend != null && (!rend.enabled || !rend.gameObject.activeInHierarchy))
                    sb.AppendLine($"   (씬에서 '{rend.name}'이 꺼져 있음 → {(clips.visShow != null ? "등장 시 켜짐" : "보이지 않음!")})");
            }
            sb.AppendLine($"● 바지: {c.clothPath} | 방식 {c.slideMode}" + (c.slideMode == SlideMode.BlendShape ? $" ('{c.blendShape}')" : c.slideMode == SlideMode.Transform ? $" ({c.slidePath}, {slideDistance}m)" : ""));

            // [v7] 셰이프키 연동 확인
            foreach (var s in c.shapeSyncs)
            {
                var b = EditorCurveBinding.FloatCurve(s.path, typeof(SkinnedMeshRenderer), $"blendShape.{s.shape}");
                var cOff = AnimationUtility.GetEditorCurve(clips.clothOff, b);
                var cWorn = AnimationUtility.GetEditorCurve(clips.clothWorn, b);
                bool okS = cOff != null && cWorn != null;
                sb.AppendLine($"● 셰이프키 연동: {s.path}.{s.shape} 입음 {s.off:0} / 벗음 {s.on:0} " + (okS ? "(OK)" : "키 없음!"));
                if (!okS) ok = false;
            }

            // [v4] 충돌은 "정보"로만 표시: 등장 후 Weight 0으로 물러나므로 기존 기능이 우선
            var targetPaths = new HashSet<string>(c.bodyPaths);
            var targetNames = new HashSet<string>(targetPaths.Select(p => p.Split('/').Last()));
            int shared = 0;
            foreach (var (owner, ctrl) in OtherControllers(controller))
                foreach (var clip in ctrl.animationClips.Distinct())
                    foreach (var b in AnimationUtility.GetCurveBindings(clip))
                        if ((targetPaths.Contains(b.path) || targetNames.Contains(b.path.Split('/').Last())) &&
                            (b.propertyName.StartsWith("m_LocalScale") || b.propertyName.StartsWith("localEulerAngles") || b.propertyName.StartsWith("m_LocalRotation")))
                        {
                            if (shared++ < 10) sb.AppendLine($"ℹ 같은 본을 제어하는 기존 애니메이션: '{owner}' / '{clip.name}' ({b.propertyName})");
                        }
            if (shared > 0) sb.AppendLine("  → 정상입니다. 이 툴은 숨김~등장 중에만 제어하고, 등장 후 레이어 Weight를 0으로 내려 기존 기능에 넘깁니다.");

            sb.AppendLine(ok ? "→ 결과: 정상" : "→ 결과: 문제 있음 (위 항목 확인)");
            if (ok) Debug.Log(sb.ToString(), controller); else Debug.LogError(sb.ToString(), controller);
            lastVerifyOk = ok; lastVerifyLog = sb.ToString();   // [v6] 결과 패널용 (로그 내용은 그대로)
        }

        private IEnumerable<(string owner, RuntimeAnimatorController ctrl)> OtherControllers(AnimatorController ours)
        {
            foreach (var layer in avatar.baseAnimationLayers)
                if (layer.type == VRCAvatarDescriptor.AnimLayerType.FX && !layer.isDefault && layer.animatorController != null && layer.animatorController != ours)
                    yield return ("Avatar FX", layer.animatorController);

            var tMerge = FindType(MA_MergeAnimator);
            if (tMerge == null) yield break;
            foreach (var comp in avatar.GetComponentsInChildren(tMerge, true))
                if (GetMember(comp, "animator") is RuntimeAnimatorController rc && rc != ours)
                    yield return ($"MA Merge Animator ({comp.name})", rc);
        }

        // =============================================================================
        // 파라미터 / 메뉴 정의
        // =============================================================================

        private enum SyncKind { Int, Bool, Float, NotSynced }
        private struct ParamDef { public string name; public SyncKind sync; public float defaultValue; public bool saved; }

        private List<ParamDef> GetParamDefs()
        {
            var list = new List<ParamDef>
            {
                new ParamDef { name = P,       sync = SyncKind.Bool, defaultValue = 0f, saved = mainSaved },
                new ParamDef { name = PSound,  sync = SyncKind.Bool, defaultValue = 1f, saved = true },
                new ParamDef { name = PJiggle, sync = SyncKind.Bool, defaultValue = 1f, saved = true },
            };
            if (buildGrab)
            {
                list.Add(new ParamDef { name = PGrabOn,   sync = SyncKind.Bool,  defaultValue = 0f, saved = false });
                list.Add(new ParamDef { name = PGrabbing, sync = SyncKind.Bool,  defaultValue = 0f, saved = false });
                list.Add(new ParamDef { name = PPull,     sync = SyncKind.Float, defaultValue = 0f, saved = false });
                list.Add(new ParamDef { name = PTouch,    sync = SyncKind.NotSynced, defaultValue = 0f, saved = false });
            }
            else list.Add(new ParamDef { name = PGrabbing, sync = SyncKind.NotSynced, defaultValue = 0f, saved = false });
            return list;
        }

        private HashSet<string> AllOurParamNames()
        {
            var set = new HashSet<string>(GetParamDefs().Select(d => d.name)) { PGrabOn, PSound, PJiggle };
            foreach (var l in LegacyParams) set.Add(l);
            return set;
        }

        /// <summary>[v4] 메뉴 토글 (순서 고정: 메인 → 잡아내리기 → 사운드 → 출렁임)</summary>
        private List<(string label, string param, Texture2D icon)> GetMenuToggles(bool hasJiggle)
        {
            var list = new List<(string, string, Texture2D)> { (mainLabel.Trim(), P, mainIcon) };
            if (buildGrab) list.Add((grabLabel.Trim(), PGrabOn, grabIcon));
            if (SoundActive) list.Add((soundLabel.Trim(), PSound, soundIcon));   // [v6] 클립 없으면 사운드 메뉴도 생략
            if (hasJiggle) list.Add((jiggleLabel.Trim(), PJiggle, jiggleIcon));
            return list;
        }

        private static VRCExpressionsMenu.Control MakeToggle(string label, string param, Texture2D icon) => new VRCExpressionsMenu.Control
        {
            name = label,
            icon = icon,
            type = VRCExpressionsMenu.Control.ControlType.Toggle,
            parameter = new VRCExpressionsMenu.Control.Parameter { name = param },
            value = 1f,
            subParameters = Array.Empty<VRCExpressionsMenu.Control.Parameter>(),
            labels = Array.Empty<VRCExpressionsMenu.Control.Label>(),
        };

        private VRCExpressionsMenu.Control MakeSubMenu(VRCExpressionsMenu sub) => new VRCExpressionsMenu.Control
        {
            name = submenuLabel.Trim(),
            icon = submenuIcon,
            type = VRCExpressionsMenu.Control.ControlType.SubMenu,
            subMenu = sub,
            subParameters = Array.Empty<VRCExpressionsMenu.Control.Parameter>(),
            labels = Array.Empty<VRCExpressionsMenu.Control.Label>(),
        };

        private bool HasJiggleLayer(AnimatorController ctrl) => ctrl.layers.Any(l => l.name == $"{parameterName}_Jiggle");

        // =============================================================================
        // [v4] 통합: Modular Avatar
        // =============================================================================
        //
        //  하위 메뉴로 묶기 ON
        //    <설치 위치>
        //     └─ Pop Toggle         MA Merge Animator / MA Parameters / (MA Menu Installer) / MA Menu Item(SubMenu, Children)
        //         ├─ 바지 벗기기     MA Menu Item (Toggle)
        //         ├─ 잡아내리기 허용
        //         ├─ 등장 사운드
        //         └─ 출렁임
        //
        //  하위 메뉴로 묶기 OFF
        //    컨테이너에 MA Menu Group (+ Menu Installer) → 토글들이 설치 위치에 바로 나열됨
        //    (기존 MA 메뉴 오브젝트 아래 + 묶기 OFF면 토글 오브젝트를 그 MA 메뉴의 자식으로 직접 배치)
        //
        //  · 오브젝트 이름 = 메뉴 이름 그대로 (접두사/번호 없음)
        //  · 컨테이너는 "이 툴의 컨트롤러를 참조하는 MA Merge Animator"로 찾음 → 이름이 바뀌어도 중복 생성 없음
        // =============================================================================

        private void IntegrateModularAvatar(AnimatorController controller)
        {
            var tMerge = FindType(MA_MergeAnimator);
            var tParams = FindType(MA_Parameters);
            var tConfig = FindType(MA_ParameterConfig);
            var tInstaller = FindType(MA_MenuInstaller);
            var tItem = FindType(MA_MenuItem);
            var tGroup = FindType(MA_MenuGroup);

            // ---- 컨테이너 찾기 / 생성 ----
            GameObject container = null;
            foreach (var comp in avatar.GetComponentsInChildren(tMerge, true))
                if (ReferenceEquals(GetMember(comp, "animator"), controller)) { container = comp.gameObject; break; }
            if (container == null)
            {
                var legacy = avatar.transform.Find($"{parameterName}_PopToggle");   // v1~v3 이름
                container = legacy != null ? legacy.gameObject : CreateChild(avatar.transform, submenuLabel.Trim());
            }

            // 설치 위치에 맞게 부모 변경 + 이름 정리
            Transform desiredParent = installMode == MenuInstallMode.UnderMAMenuObject ? installParentObject : avatar.transform;
            if (container.transform.parent != desiredParent) Undo.SetTransformParent(container.transform, desiredParent, "Move Pop Toggle");
            Undo.RecordObject(container, "Rename");
            container.name = groupInSubmenu ? submenuLabel.Trim() : $"{submenuLabel.Trim()} (Group)";

            // ---- Merge Animator ----
            var merge = GetOrAdd(container, tMerge);
            Undo.RecordObject(merge, "MA Merge Animator");
            SetMember(merge, "animator", controller);
            SetMember(merge, "layerType", "FX");
            SetMember(merge, "pathMode", "Absolute");
            SetMember(merge, "matchAvatarWriteDefaults", maMatchWriteDefaults);
            SetMember(merge, "deleteAttachedAnimator", true);
            EditorUtility.SetDirty(merge);

            // ---- Parameters ----
            if (tParams != null && tConfig != null)
            {
                var pComp = GetOrAdd(container, tParams);
                Undo.RecordObject(pComp, "MA Parameters");
                var listField = tParams.GetField("parameters", BindingFlags.Public | BindingFlags.Instance);
                var list = (IList)Activator.CreateInstance(listField.FieldType);
                foreach (var def in GetParamDefs())
                {
                    object cfg = Activator.CreateInstance(tConfig);
                    SetMember(cfg, "nameOrPrefix", def.name);
                    SetMember(cfg, "syncType", def.sync.ToString());
                    SetMember(cfg, "defaultValue", def.defaultValue);
                    SetMember(cfg, "saved", def.saved);
                    SetMember(cfg, "localOnly", def.sync == SyncKind.NotSynced);
                    SetMember(cfg, "hasExplicitDefaultValue", true);
                    list.Add(cfg);
                }
                listField.SetValue(pComp, list);
                EditorUtility.SetDirty(pComp);
            }

            if (tItem == null) return;

            // ---- 기존 메뉴 정리: 이 툴의 파라미터를 쓰는 MA Menu Item 오브젝트 삭제 ----
            var ourParams = AllOurParamNames();
            foreach (var item in avatar.GetComponentsInChildren(tItem, true).ToList())
            {
                if (item == null || item.gameObject == container) continue;
                var ctl = GetMember(item, "Control") as VRCExpressionsMenu.Control;
                bool ours = ctl?.parameter != null && ourParams.Contains(ctl.parameter.name);
                bool onlyMenu = item.GetComponents<Component>().All(cp => cp is Transform || cp == item);
                if (ours && onlyMenu && item.transform.childCount == 0) Undo.DestroyObjectImmediate(item.gameObject);
            }
            // 이전 버전의 "Menu_" 오브젝트도 정리
            for (int i = container.transform.childCount - 1; i >= 0; i--)
                if (container.transform.GetChild(i).name.StartsWith("Menu_")) Undo.DestroyObjectImmediate(container.transform.GetChild(i).gameObject);

            // ---- 컨테이너의 메뉴 관련 컴포넌트를 모드에 맞게 재구성 ----
            RemoveComponentIfExists(container, tItem);
            if (tGroup != null) RemoveComponentIfExists(container, tGroup);
            if (tInstaller != null) RemoveComponentIfExists(container, tInstaller);

            bool needInstaller = installMode != MenuInstallMode.UnderMAMenuObject;   // 기존 MA 메뉴 아래면 설치기 불필요
            if (needInstaller && tInstaller != null)
            {
                var inst = Undo.AddComponent(container, tInstaller);
                SetMember(inst, "installTargetMenu", installMode == MenuInstallMode.ExpressionMenuAsset ? installTargetMenu : null);
                EditorUtility.SetDirty(inst);
            }

            Transform toggleParent = container.transform;
            if (groupInSubmenu)
            {
                var sub = Undo.AddComponent(container, tItem);
                SetMember(sub, "Control", MakeSubMenu(null));
                SetMember(sub, "MenuSource", "Children");
                EditorUtility.SetDirty(sub);
            }
            else if (installMode == MenuInstallMode.UnderMAMenuObject)
            {
                toggleParent = installParentObject;   // 그 MA 하위 메뉴에 토글을 직접 나열
            }
            else if (tGroup != null)
            {
                var grp = Undo.AddComponent(container, tGroup);   // 하위 메뉴 없이 설치 위치에 바로 나열
                EditorUtility.SetDirty(grp);
            }

            // ---- 토글 생성 (오브젝트 이름 = 메뉴 이름) ----
            foreach (var (label, param, icon) in GetMenuToggles(HasJiggleLayer(controller)))
            {
                var go = CreateChild(toggleParent, label);
                var item = Undo.AddComponent(go, tItem);
                SetMember(item, "Control", MakeToggle(label, param, icon));
                EditorUtility.SetDirty(item);
            }

            Selection.activeGameObject = container;
        }

        // =============================================================================
        // [v4] 통합: MA 없음 (폴백)
        // =============================================================================

        private void IntegrateDescriptorFallback(string folder, AnimatorController controller, LayerIndex idx)
        {
            // ---- Expression Parameters ----
            var exParams = avatar.expressionParameters;
            if (exParams != null)
            {
                Undo.RecordObject(exParams, "Expression Parameters");
                var list = exParams.parameters.ToList();
                list.RemoveAll(p => AllOurParamNames().Contains(p.name));
                foreach (var def in GetParamDefs())
                {
                    if (def.sync == SyncKind.NotSynced) continue;
                    list.Add(new VRCExpressionParameters.Parameter
                    {
                        name = def.name,
                        valueType = def.sync == SyncKind.Float ? VRCExpressionParameters.ValueType.Float : VRCExpressionParameters.ValueType.Bool,
                        defaultValue = def.defaultValue,
                        saved = def.saved,
                        networkSynced = true,
                    });
                }
                exParams.parameters = list.ToArray();
                EditorUtility.SetDirty(exParams);
            }
            else Debug.LogWarning("[PopToggle] Expression Parameters 에셋이 없습니다. 수동으로 추가하세요.");

            // ---- 메뉴 ----
            var target = installMode == MenuInstallMode.ExpressionMenuAsset ? installTargetMenu : avatar.expressionsMenu;
            if (target == null) { Debug.LogWarning("[PopToggle] 설치할 Expression Menu가 없습니다."); return; }

            var toggles = GetMenuToggles(HasJiggleLayer(controller)).Select(t => MakeToggle(t.label, t.param, t.icon)).ToList();
            var ourParams = AllOurParamNames();
            string subPath = $"{folder}/{parameterName}_Menu.asset";

            Undo.RecordObject(target, "Install Menu");
            // 이전에 넣은 항목 제거 (이 툴 파라미터 토글 + 이 툴 하위 메뉴)
            var oldSub = AssetDatabase.LoadAssetAtPath<VRCExpressionsMenu>(subPath);
            target.controls.RemoveAll(ctl => (ctl.parameter != null && ourParams.Contains(ctl.parameter.name)) || (oldSub != null && ctl.subMenu == oldSub));

            if (groupInSubmenu)
            {
                var sub = oldSub;
                if (sub == null) { sub = CreateInstance<VRCExpressionsMenu>(); AssetDatabase.CreateAsset(sub, subPath); }
                sub.controls = toggles;
                EditorUtility.SetDirty(sub);
                if (target.controls.Count >= VRCExpressionsMenu.MAX_CONTROLS) Debug.LogWarning($"[PopToggle] '{target.name}' 메뉴가 가득 찼습니다. '{subPath}'를 직접 추가하세요.");
                else target.controls.Add(MakeSubMenu(sub));
            }
            else
            {
                if (oldSub != null) AssetDatabase.DeleteAsset(subPath);
                int room = VRCExpressionsMenu.MAX_CONTROLS - target.controls.Count;
                if (room < toggles.Count) Debug.LogWarning($"[PopToggle] '{target.name}' 메뉴에 자리가 {room}칸뿐입니다. 일부 토글이 추가되지 않았습니다. '하위 메뉴로 묶기'를 권장합니다.");
                target.controls.AddRange(toggles.Take(Mathf.Max(0, room)));
            }
            EditorUtility.SetDirty(target);

            Debug.LogWarning("[PopToggle] Modular Avatar 없이 생성했습니다. 생성된 FX 레이어를 아바타 FX에 직접 병합하세요.\n" +
                             $"※ Layer Control 인덱스 보정 필요: '{parameterName}_Body' 레이어(이 컨트롤러 기준 {idx.body})" +
                             (idx.jiggle >= 0 ? $", '{parameterName}_Jiggle'(기준 {idx.jiggle})" : "") +
                             "의 Hidden/Pop/Released/On/Off 상태에 있는 VRC Animator Layer Control의 Layer 값을 병합 후 실제 인덱스로 바꾸세요.");
        }

        // =============================================================================
        // 커브 / 클립 유틸
        // =============================================================================

        private static AnimationClip NewClip(string name)
        {
            var clip = new AnimationClip { name = name, frameRate = FrameRate };
            var s = AnimationUtility.GetAnimationClipSettings(clip);
            s.loopTime = false;
            AnimationUtility.SetAnimationClipSettings(clip, s);
            return clip;
        }

        private static void SetCurve(AnimationClip clip, string path, Type type, string prop, AnimationCurve curve)
            => AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, type, prop), curve);

        private static void SetConst(AnimationClip clip, string path, Type type, string prop, float value)
            => SetCurve(clip, path, type, prop, Constant((0f, value), (1f / FrameRate, value)));

        private static void SetVector(AnimationClip clip, string path, Type type, string prop, Vector3 v)
        {
            SetConst(clip, path, type, prop + ".x", v.x);
            SetConst(clip, path, type, prop + ".y", v.y);
            SetConst(clip, path, type, prop + ".z", v.z);
        }

        private static AnimationCurve Constant(params (float t, float v)[] pts) => MakeCurve(pts, AnimationUtility.TangentMode.Constant);
        private static AnimationCurve Smooth(params (float t, float v)[] pts) => MakeCurve(pts, AnimationUtility.TangentMode.ClampedAuto);
        private static AnimationCurve Linear(params (float t, float v)[] pts) => MakeCurve(pts, AnimationUtility.TangentMode.Linear);

        private static AnimationCurve MakeCurve((float t, float v)[] pts, AnimationUtility.TangentMode mode)
        {
            var dedup = pts.GroupBy(p => Mathf.Round(p.t * 10000f)).Select(g => g.Last()).OrderBy(p => p.t);
            var curve = new AnimationCurve(dedup.Select(p => new Keyframe(p.t, p.v)).ToArray());
            for (int i = 0; i < curve.length; i++)
            {
                AnimationUtility.SetKeyLeftTangentMode(curve, i, mode);
                AnimationUtility.SetKeyRightTangentMode(curve, i, mode);
            }
            return curve;
        }

        // =============================================================================
        // 에셋 / 오브젝트 유틸
        // =============================================================================

        private static string PathOf(Transform t, Transform root) => AnimationUtility.CalculateTransformPath(t, root);

        private static string Sanitize(string s)
        {
            foreach (var ch in System.IO.Path.GetInvalidFileNameChars()) s = s.Replace(ch, '_');
            return s.Replace(' ', '_');
        }

        private static string EnsureFolder(string path)
        {
            var parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
            return current;
        }

        private static T SaveAsset<T>(T obj, string path) where T : Object
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(obj, existing);
                EditorUtility.SetDirty(existing);
                return existing;
            }
            AssetDatabase.CreateAsset(obj, path);
            return obj;
        }

        private static GameObject FindOrCreateChild(Transform parent, string name)
        {
            var found = parent.Find(name);
            return found != null ? found.gameObject : CreateChild(parent, name);
        }

        private static GameObject CreateChild(Transform parent, string name)
        {
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, $"Create {name}");
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void RemoveChildIfExists(Transform parent, string name)
        {
            if (parent == null) return;
            var found = parent.Find(name);
            if (found != null) Undo.DestroyObjectImmediate(found.gameObject);
        }

        private static void RemoveComponentIfExists(GameObject go, Type type)
        {
            if (type == null) return;
            foreach (var c in go.GetComponents(type)) Undo.DestroyObjectImmediate(c);
        }

        // =============================================================================
        // 리플렉션 유틸 (Modular Avatar)
        // =============================================================================

        private static Type FindType(string fullName)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                var t = asm.GetType(fullName, false);
                if (t != null) return t;
            }
            return null;
        }

        private static Component GetOrAdd(GameObject go, Type type)
        {
            var c = go.GetComponent(type);
            return c != null ? c : Undo.AddComponent(go, type);
        }

        private const BindingFlags MemberFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        private static bool SetMember(object target, string name, object value)
        {
            var type = target.GetType();
            var f = type.GetField(name, MemberFlags);
            if (f != null) { f.SetValue(target, ConvertValue(value, f.FieldType)); return true; }
            var p = type.GetProperty(name, MemberFlags);
            if (p != null && p.CanWrite) { p.SetValue(target, ConvertValue(value, p.PropertyType)); return true; }
            return false;
        }

        private static object GetMember(object target, string name)
        {
            var type = target.GetType();
            var f = type.GetField(name, MemberFlags);
            if (f != null) return f.GetValue(target);
            var p = type.GetProperty(name, MemberFlags);
            return p != null && p.CanRead ? p.GetValue(target) : null;
        }

        private static object ConvertValue(object value, Type targetType)
        {
            if (targetType.IsEnum && value is string s) return Enum.Parse(targetType, s);
            return value;
        }
    }
}
