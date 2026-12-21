<div align="center">

# Pop Toggle Generator

[한국어](README.md) · [English](README.en.md) · **日本語** · [简体中文](README.zh-CN.md)

VRChat アバター用の **「ポップトグル」をワンクリックで作る Unity エディター拡張**です。
ズボンが下がると、その下に隠れていたパーツがポンと飛び出すアニメーションを、Animator を自分で触らずに生成できます。

[![VCC に追加](https://img.shields.io/badge/VCC%20%2F%20ALCOM-追加する-f05fa0)](https://nt-vrc.github.io/PopToggle/)
[![Release](https://img.shields.io/github/v/release/NT-vrc/PopToggle?label=release)](https://github.com/NT-vrc/PopToggle/releases/latest)
![Unity](https://img.shields.io/badge/Unity-2022.3-black)
![License](https://img.shields.io/badge/license-MIT-blue)

</div>

> [!WARNING]
> このツールは **成人向け（18+）のアバターギミック**を作るためのものです。パブリックインスタンスでは使用しないでください。
> 生成されるメイントグルは初期状態で OFF、「他の人による引き下ろし許可」はワールドに入るたびに OFF から始まります。

> [!NOTE]
> エディターウィンドウの表示は **韓国語** です。この README では韓国語のラベルの後に日本語の意味を併記しているので、ボタンや設定を探す際の参考にしてください。

---

## どんなツール？

**Pop Toggle Generator** は、VRChat アバターに次のような演出を自動で作るツールです。

1. Expression メニューでトグルを ON にすると、**ズボン（Clothing）が下へスライドして脱げ**（必要ならフェードアウト）、
2. そのタイミングに合わせて、隠れていた **パーツ（Body Part）がスケール 0 からポンと飛び出し**、オーバーシュート・バウンド・回転キックで弾むように収まります。
3. 登場が終わるとこのツールのレイヤーは自動で手を引くので、**アバターに元々あるサイズ調整・勃起・SPS などの既存ギミックはそのまま動作**します。

アバターを指定して **「딸깍! 자동 감지 + 생성」（ワンクリック！自動検出＋生成）** を押すだけで、FX レイヤー、アニメーションクリップ、Expression パラメーター、メニュー、サウンド、PhysBone まで一度に作られます。
再生成しても重複せず、前回の生成物を更新します。

## 主な機能

| 機能 | 説明 |
|---|---|
| ⚡ ワンクリック生成 | FX レイヤー・クリップ・パラメーター・メニュー・サウンドを一括生成。再生成時はアセットの GUID を保ったまま中身だけ更新 |
| 🔍 自動検出チェックリスト | Body Part のメッシュとルートボーン、メッシュの状態、既存 PhysBone、ズボンの脱がせ方、Hips、サウンド、Modular Avatar、既存の生成物を検出し、アイコンで表示 |
| 🛡️ 既存ギミックを保護 | 登場後はレイヤーの Weight を 0 に下げ、既存の MA ギミック（サイズ調整、勃起、SPS トグルなど）を上書きしない。既存 PhysBone は一切アニメーションしない |
| 🎚️ 動きのプリセット | やわらかく / 標準 / プルンと から選択。細かい値は詳細設定で調整 |
| ✋ 引き下ろし（Contact） | 許可したときだけ、他の人が手で腰回りをつかんでズボンを引き下ろせる |
| 🔊 サウンド / 揺れ | 登場サウンドと PhysBone の揺れをメニューから個別に ON/OFF。サウンドクリップが無ければサウンド部分だけスキップ |
| 👕 上着の裾をめくり上げ | 上着がズボンの上にかぶさるアバター向け。脱ぐときに他のメッシュのシェイプキーも連動させ、適したシェイプキーが無ければめくり上げ用シェイプキー（`PT_HemLift`）を自動生成（直線 / 中央アーチ、シーンプレビュー、ボタンなど別メッシュも一緒に） |
| 🔀 別バージョンのメッシュ | `uped` / `downed` のようにメニューで切り替わる別バージョンのメッシュを自動検出し、1 つだけ表示。元ギミックの切り替えトグルにも追従 |

## 動作環境

| 項目 | バージョン |
|---|---|
| Unity | 2022.3 LTS |
| VRChat SDK | Avatars 3.5.0 以上（VCC が自動で解決） |
| Modular Avatar | 任意。導入されていれば自動検出し、非破壊で統合 |
| 同期パラメーター | 13 bit 使用 |

## インストール

### VCC / ALCOM（推奨）

1. [インストールページ](https://nt-vrc.github.io/PopToggle/)で **「VCC / ALCOM에 추가하기」（VCC / ALCOM に追加）** を押し、VCC のウィンドウが出たら **I Understand, Add Repository** を押します。
   - ボタンが反応しない場合は、下の URL をコピーして VCC の **Settings > Packages > Add Repository** に貼り付けてください。
     ```
     https://nt-vrc.github.io/PopToggle/index.json
     ```
2. VCC でアバタープロジェクトの **Manage Project** を開き、一覧の **Pop Toggle Generator** の横にある **＋** を押します。
3. アップデートが出たら、同じ画面でバージョンを上げるだけです。

### .unitypackage

VCC を使わない場合は、[Releases](https://github.com/NT-vrc/PopToggle/releases/latest) から `.unitypackage` をダウンロードしてプロジェクトにインポートしてください。
以前 `Assets/AvatarTools` にインストールしたファイルは、VCC でインストールすると自動で整理されます。

## 使い方

1. Unity 上部メニューの **Tools > Avatar Pop Toggle Generator** を開きます。
2. **아바타（アバター）** 欄に VRC Avatar Descriptor が付いたアバターを入れます。（Hierarchy でアバターをクリックすると自動で指定・検出されます。）
3. 検出チェックリストで **Body Part** と **Clothing (바지 / ズボン)** が正しく見つかっているか確認します。違っていれば手動で指定してください。
   - Body Part にはメッシュとボーンのどちらを入れても構いません。メッシュを入れるとウェイトを読み取ってルートボーンを自動で探します。
4. **動きのプリセット** を選び、**「딸깍! 자동 감지 + 생성」** を押します。
5. ウィンドウ内の結果パネルで成功可否と検証結果を確認してから、アップロードします。

設定を変えた後は **「현재 설정으로 생성 / 갱신」（現在の設定で生成 / 更新）** を押すと、前回の生成物を上書き更新します。

## 詳細設定

**고급 설정（詳細設定）** は初期状態で折りたたまれており、次の項目を調整できます。

- **메뉴 · 파라미터 · 아이콘（メニュー・パラメーター・アイコン）**：パラメーター名（初期値 `BodyPop`）、脱いだ状態を保存するか、設置場所（ルートメニュー / 特定のメニューアセット / 既存の MA メニューの下）、サブメニューにまとめるか、各トグルの名前とアイコン
- **바지 퇴장（ズボンの退場）**：スライド距離、フェードアウト、再び着るときの遷移時間（Transform 方式またはシェイプキー方式を自動選択）
- **타이밍 / 바운스（タイミング / バウンド）**：全体の長さ、ズボン退場の割合、登場開始タイミング、登場後に制御を手放す時間、オーバーシュート、バウンドの強さ・回数、回転キック
- **PhysBone (출렁임 / 揺れ)**：既存 PhysBone が無い場合のみ専用 PhysBone を作成し、Pull・Spring・Stiffness・Immobile などを調整
- **사운드（サウンド）**：クリップ、音量、最大距離
- **다른 사람 잡아내리기（他の人による引き下ろし、Contact）**：腰回りの高さ・半径、引っ張り判定範囲、完全に脱げる引っ張り量など
- **벗을 때 다른 메쉬 셰이프키 같이 조절（脱ぐときに他のメッシュのシェイプキーも調整）**：上着の裾めくり上げ、シェイプキーの自動生成と削除、シーンプレビュー
- **출력 / 통합（出力 / 統合）**：出力フォルダー（初期値 `Assets/AvatarPopToggle`）、Modular Avatar の使用、Write Defaults

## 生成されるもの

### Expression パラメーター（`P` = 入力したパラメーター名）

| パラメーター | 用途 | 型 | 同期 | 保存 | 初期値 |
|---|---|---|---|---|---|
| `P` | ズボンを脱ぐ / Body Part 登場 | Bool | ○ | 任意 | false |
| `P_GrabOn` | 他の人による引き下ろしを許可 | Bool | ○ | × | false |
| `P_Sound` | 登場サウンド | Bool | ○ | ○ | true |
| `P_Jiggle` | PhysBone の揺れ | Bool | ○ | ○ | true |
| `P_Grabbing` | つかまれている状態 | Bool | ○ | × | false |
| `P_Pull` | 引っ張った量 | Float | ○ | × | 0 |
| `P_Touch` | 腰回りへの接触（ローカル） | Bool | × | × | false |

### FX レイヤー

| レイヤー | 役割 |
|---|---|
| `P_Cloth` | ズボンだけを制御（着用 / 引っ張り中 / 下がる / 脱いだ） |
| `P_Body` | Body Part だけを制御（非表示 / 登場 / 解放）。登場後に Weight を 0 に下げる |
| `P_Visibility` | 脱いでいる間、Body Part が必ず表示されるよう維持 |
| `P_Jiggle` | このツールが作った PhysBone だけを ON/OFF |
| `P_Sound` | 登場サウンド |
| `P_GrabLogic` | 引き下ろしの接触判定（ローカルのみ） |

Modular Avatar があれば MA Merge Animator / Parameters / Menu Item で非破壊に統合し、無ければ Expression Parameters / Menu に直接登録します。（その場合 FX レイヤーの統合は手動です。）

## よくある質問

<details>
<summary>以前 .unitypackage でインストールしました。どうすればいいですか？</summary>

そのまま VCC で追加してください。以前の場所（`Assets/AvatarTools`）のファイルは VCC が自動で整理します。
</details>

<details>
<summary>「VCC に追加」ボタンを押しても何も起きません。</summary>

VCC や ALCOM がインストールされていないか、リンクの関連付けが登録されていません。`https://nt-vrc.github.io/PopToggle/index.json` をコピーして **Settings > Packages > Add Repository** に直接貼り付けてください。
</details>

<details>
<summary>Unity のメニューにツールが表示されません。</summary>

Unity Console に赤いエラーがあると、スクリプトがコンパイルされません。エラー内容を [Issues](https://github.com/NT-vrc/PopToggle/issues) で教えてください。
</details>

<details>
<summary>既存のサイズ調整 / 勃起 / SPS ギミックが壊れませんか？</summary>

壊れません。このツールは登場演出が終わると自分のレイヤーの Weight を 0 に下げて手を引き、既存の PhysBone にも触れません。登場後は既存ギミックが優先されます。
</details>

<details>
<summary>Body Part が 2 つ（例：uped / downed）同時に見えます。</summary>

**감지 상세 · 보조 옵션（検出の詳細・補助オプション）** で検出された別バージョンを確認し、足りないメッシュがあれば **「+ 숨길 다른 버전 직접 추가」（＋隠す別バージョンを手動で追加）** で追加してから再生成してください。
</details>

<details>
<summary>問題が起きたとき、何を送ればいいですか？</summary>

ウィンドウの **「진단 로그 복사」（診断ログをコピー）**、または結果パネルの **「전체 검증 로그 복사」（検証ログをすべてコピー）** でコピーした内容を一緒に送っていただけると、原因を素早く確認できます。
</details>

## 補足

- エディター UI は韓国語です。
- 生成物は `Assets/AvatarPopToggle` 以下に保存されます。元の FBX は変更しません。（シェイプキーの自動生成はコピーしたメッシュアセットに適用されます。）

## ライセンス

[MIT](https://opensource.org/licenses/MIT) © NT
