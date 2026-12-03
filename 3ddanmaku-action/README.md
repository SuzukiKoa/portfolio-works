# 3DdanmakuAction（3D弾幕アクション）

ボスを画面中央、プレイヤーを画面下に置き、3D空間を動き回って弾幕を避けながら殴るアクションゲーム。ボスは3体で、それぞれ複数の弾幕パターンを持ちます。

- 担当: 企画・設計・コーディング・デザイン（個人制作）
- Unity版: 2025年5月〜 / DirectX版: 2025年9月〜
- 技術: Unity / C#、DirectX (DxLib) / C++
- ポートフォリオサイト: https://suzukikoa.github.io/portfolio/

## 開発の進め方

操作感や弾幕の面白さはイテレーションの速い Unity で確かめ、固まった仕様を DirectX (C++) で作り直しました。

## Git 運用

- Git / GitHub は2年次から使用しています
- 担当教員との進捗報告に合わせて、週1回程度の頻度で Push しています
- 機能実装時には、場合によってブランチを分けて作業しています

## 見てほしいコード（code/ フォルダ）

### code/directx/ — DirectX (C++) 版

- `Timeline.h` / `Timeline.cpp` — Unityのコルーチンに相当する仕組みの自作（Do / Wait のステップを毎フレーム進める）
- `BulletManager.h` / `BulletManager.cpp`、`BulletLinkLine.h` / `BulletLinkLine.cpp` — リンク弾のID管理。弾にIDを発行し、線は実体を持たずIDだけを保持して毎フレーム実体を引く
- `CollisionManager.h` / `CollisionManager.cpp` — 当たり判定 Enter / Stay / Exit の管理

### code/unity/ — Unity (C#) 版

- `BulletLinkManager.cs` / `BulletLinkLine.cs` — リンク弾。Unity版は弾の参照を直接保持しており、ID化はDirectX版で行った
- `PlayerAttack.cs` — 肥大化したPlayerControllerから攻撃を分離したもの

## クラス構成

### DirectX版（C++）

- シーン: `SceneManager`、`TitleScene` / `GameScene` / `SelectScene`
- プレイヤー: `Player`
- ボス: `BossBase`、`Boss1`〜`Boss3`（基底クラス＋ボスごとの派生）
- 弾: `BulletManager`、`BulletBase`、`BulletNormal` / `BulletLong` / `BulletLinkLine`
- 仕組み: `Timeline`（自作）、`CollisionManager`（当たり判定）
- その他: `Camera`、`Floor`、`Gauge` / `GaugeController`、`SoundManager`

### Unity版（C#）

- プレイヤー: `PlayerController`、`PlayerMovement`、`PlayerDash`、`PlayerAttack`、`PlayerAnimationController`（肥大化を避けるため役割ごとに分離）
- ボス: `BossBase`、`Boss1`〜`Boss3`
- 弾: `BulletManager`、`BulletLinkManager` / `BulletLinkLine`
- 演出: `HitStop`、`HitDebris`、`AttackHitEffect`

## Timeline の処理の流れ

```mermaid
flowchart LR
    A[ステップ列<br/>Do / Wait] --> B[Update: 先頭のステップを見る]
    B -->|Do| C[即座に実行して次へ]
    C --> B
    B -->|Wait| D{経過時間が<br/>指定秒数に届いたか}
    D -->|届いた| B
    D -->|まだ| E[このフレームはここで止まる]
```

## 設計メモ（割り切りと改善点）

- **Timeline の Wait**: 当初は、経過時間が指定を超えた分を引き継がずタイマーを 0 に戻す割り切りでした。2026年12月に、フレーム内で使える時間を管理し、余った時間を次のステップへ引き継ぐ形に修正しました（フレームレートによってタイミングがずれうるため）
- **弾IDの重複防止**: IDの発行は `BulletManager` の1か所だけに絞り、単調増加カウンタで採番しています。0 は「無効なID」として予約し、未発行と区別しています
- **当たり判定の計算量**: `CollisionManager` は登録された全オブジェクトのペアを事前に作り、各ペアが「前フレーム当たっていたか」を保持して Enter / Stay / Exit を判定します。ペア数は対象数の二乗で増えるため、登録対象はプレイヤーやボスなどの少数に絞っています（弾は対象に含めていません）

詳しい解説はポートフォリオサイトの技術記事にあります。

- [Timeline記事](https://suzukikoa.github.io/portfolio/articles/timeline.html)
- [リンク弾記事](https://suzukikoa.github.io/portfolio/articles/link-bullet.html)
- [当たり判定記事](https://suzukikoa.github.io/portfolio/articles/collision.html)

## プレイ動画

- [プレイ動画（Boss1：水色の水晶、約41秒）](videos/boss1.mp4)

## スクリーンショット

![キービジュアル](screenshots/keyvisual.webp)
![タイトル画面](screenshots/title.webp)
![ボスセレクト画面](screenshots/select.webp)
![Unity版プレイ画面1](screenshots/unity-1.webp)
![Unity版プレイ画面2](screenshots/unity-4.webp)
![Unity版プレイ画面3](screenshots/unity-7.webp)
![DirectX版プレイ画面1](screenshots/dx-1.webp)
![DirectX版プレイ画面2](screenshots/dx-2.webp)
![DirectX版プレイ画面3](screenshots/dx-3.webp)

全画面はポートフォリオサイトの Works にも掲載しています。
