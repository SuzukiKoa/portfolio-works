# PouringTea

ティーポットを傾けてカップに紅茶を注ぐ、優雅さを競う3Dゲーム。

- ジャンル: 3D
- 技術: Unity / C#
- 制作期間: 2年生前期（2025年度）
- 担当: 個人制作

## プレイ動画

- [プレイ動画（約55秒、見どころ抜粋）](videos/pouring-tea.mp4)

## スクリーンショット

![タイトル画面](screenshots/title.webp)
![遊び方画面](screenshots/how-to-play.webp)
![紅茶を注ぐプレイ画面](screenshots/pouring.webp)
![結果の「ELEGANT」表示](screenshots/elegant.webp)
![複数のカップに注ぐステージ](screenshots/multi-cup.webp)
![障害物のあるステージ](screenshots/t-bar-stage.webp)

## 遊び方・流れ

- タイトル画面:「ELEGANT START」「How To Play」
- プレイ画面: トレイ上のティーポットを傾け、カップに注ぐ
- 結果画面:「ELEGANT」の表示と、注ぎ量を示すゲージ

## 工夫点

- ティーポットとカップの3Dモデル、紅茶を注ぐ演出
- アフタヌーンティーの世界観（タイトルロゴ、食器・菓子の背景）

## 見てほしいコード（code/ フォルダ）

- `Teapot.cs` — ポットの傾き角度から「注げるか」を判定し、紅茶を生成する
- `TeaCup.cs` — カップの充填量とゲージ表示、満杯時の演出
- `GameController.cs` — 結果の「ELEGANT」表示演出（クラス名は ElegantDisplay_UI）
