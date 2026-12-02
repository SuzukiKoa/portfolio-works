# WHITE RUNNER

白い三角の自機を操作して白い道を走り続けるエンドレスランナー。

- ジャンル: エンドレスランナー
- 技術: Unity / C#
- 制作期間: 2026年7月（unity1week（1週間のゲーム制作イベント）で制作）
- 担当: 個人制作
- プレイ: [unityroom で公開中](https://unityroom.com/games/sktg_whiterunner)（ブラウザでそのまま遊べます）

## プレイ動画

- [プレイ動画（約49秒、見どころ抜粋）](videos/white-runner.mp4)

## スクリーンショット

![タイトル画面](screenshots/title.webp)
![設定画面（BGM／SEとキー設定）](screenshots/settings.webp)
![カウントダウン](screenshots/countdown.webp)
![プレイ画面](screenshots/gameplay.webp)
![ゲームオーバー・NEW RECORD表示](screenshots/game-over.webp)

## 遊び方・流れ

- タイトル画面:「WHITE RUNNER」「START」「Setting」、ハイスコア表示あり
- プレイ画面: スコア表示
- ゲームオーバー画面:「GAME OVER」「NEW RECORD !!」、ハイスコアと今回スコアの表示、「RETRY」「TITLE」ボタン

## 工夫点

- ハイスコアの保存と新記録表示
- 白一色のミニマルな見た目

## 見てほしいコード（code/ フォルダ）

- `GameManager.cs` — スコア管理、PlayerPrefsによるハイスコア保存とNEW RECORD判定、ゲームの状態管理（外部サービス連携として UnityroomApiClient を使用）
- `RoadSegment.cs` — 道セグメントの生成・移動まわり
