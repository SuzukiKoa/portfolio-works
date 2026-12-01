#pragma once
#include <cstdint>
#include "Vector3.h"

class DxLibCommon;
class BulletManager;
class Player;

// 2つの弾をつなぐ線（レーザー的な当たり判定つきの見た目）
// Unityの BulletLinkLine.cs 相当
// 弾のtransformを直接持たず、IDだけを保持して毎フレームBulletManagerから実体を引く
// (弾が死んだ後の実体を参照してしまう=ダングリングポインタになるのを避けるため)
class BulletLinkLine {

public:

	BulletLinkLine(uint64_t idA, uint64_t idB, float thickness, unsigned int color);

	// 両端の弾をBulletManagerから検索して位置を更新する
	// どちらかが見つからなければ false を返す（＝Unityのnullチェックに相当。呼び出し側で破棄する）
	bool UpdateLine(BulletManager& manager);

	void Draw(DxLibCommon* dxLib, float floorY) const;

	// プレイヤーとの当たり判定（線分とプレイヤー座標の最近接距離で判定。BulletLongと同じロジック）
	void TryHitPlayer(Player& player);

	bool IsAlive() const { return isAlive_; }

private:

	uint64_t idA_;
	uint64_t idB_;

	float thickness_;

	unsigned int color_;

	Vector3 posStart_;
	Vector3 posEnd_;

	bool isAlive_ = true;
};