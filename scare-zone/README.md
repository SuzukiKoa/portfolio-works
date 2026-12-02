# ScareZone

暗い屋敷を探索する一人称ホラーゲーム。

- ジャンル: 一人称ホラー
- 技術: Unity / C#
- 制作期間: 2年生後期（2025年度）
- 担当: 個人制作

## プレイ動画

- [プレイ動画（約50秒、見どころ抜粋）](videos/scarezone.mp4)

## スクリーンショット

![タイトル画面](screenshots/title.webp)
![懐中電灯の入手](screenshots/flashlight.webp)
![暗い廊下の探索](screenshots/corridor.webp)
![絵画の部屋](screenshots/painting.webp)
![暗証番号パズル](screenshots/keypad.webp)
![ジャンプスケア](screenshots/jumpscare.webp)

## 遊び方・流れ

- タイトル画面:「Start」「HowToPlay」「Exit」
- 探索: ドアの前で「Press E to Interact」と表示され、Eキーでインタラクト
- 暗い廊下の奥に人形のような敵が立つ場面、懐中電灯による光の表現あり

## 工夫点

- ドアへのインタラクト実装
- 暗闇と光による恐怖演出

## 見てほしいコード（code/ フォルダ）

- `DoorInteract.cs` / `IInteractable.cs` — インタラクトの仕組みとドア開閉（ロック中は開かない分岐含む）
- `PlayerController.cs` — 一人称移動と懐中電灯（アイテム所持で使用可になるライト）の制御
- `JumpScareTrigger.cs` — 驚かせ演出のトリガー
