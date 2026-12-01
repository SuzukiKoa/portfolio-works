# 3DdanmakuAction（3D弾幕アクション）

ボスを画面中央、プレイヤーを画面下に置き、3D空間を動き回って弾幕を避けながら殴るアクションゲーム。ボスは3体で、それぞれ複数の弾幕パターンを持ちます。

- 担当: 企画・設計・コーディング・デザイン（個人制作）
- Unity版: 2025年5月〜 / DirectX版: 2025年9月〜
- 技術: Unity / C#、DirectX (DxLib) / C++
- ポートフォリオサイト: https://suzukikoa.github.io/portfolio/

## 開発の進め方

操作感や弾幕の面白さはイテレーションの速い Unity で確かめ、固まった仕様を DirectX (C++) で作り直しました。

## 見てほしいコード（code/ フォルダ）

### code/directx/ — DirectX (C++) 版

- `TimeLine.h` / `TimeLine.cpp` — Unityのコルーチンに相当する仕組みの自作（Do / Wait のステップを毎フレーム進める）
- `BulletManager.h` / `BulletManager.cpp`、`BulletLinkLine.h` / `BulletLinkLine.cpp` — リンク弾のID管理。弾にIDを発行し、線は実体を持たずIDだけを保持して毎フレーム実体を引く
- `CollisionManager.h` / `CollisionManager.cpp` — 当たり判定 Enter / Stay / Exit の管理

### code/unity/ — Unity (C#) 版

- `BulletLinkManager.cs` / `BulletLinkLine.cs` — リンク弾。Unity版は弾の参照を直接保持しており、ID化はDirectX版で行った
- `PlayerAttack.cs` — 肥大化したPlayerControllerから攻撃を分離したもの

詳しい解説はポートフォリオサイトの技術記事にあります。

- [Timeline記事](https://suzukikoa.github.io/portfolio/articles/timeline.html)
- [リンク弾記事](https://suzukikoa.github.io/portfolio/articles/link-bullet.html)
- [当たり判定記事](https://suzukikoa.github.io/portfolio/articles/collision.html)

## スクリーンショット

ポートフォリオサイトの Works に掲載しています。
