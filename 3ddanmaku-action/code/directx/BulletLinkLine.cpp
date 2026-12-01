#include "BulletLinkLine.h"
#include "BulletManager.h"
#include "BulletBase.h"
#include "DxLibCommon.h"
#include "Player.h"

BulletLinkLine::BulletLinkLine(uint64_t idA, uint64_t idB, float thickness, unsigned int color)
	: idA_(idA), idB_(idB), thickness_(thickness), color_(color) {
}

bool BulletLinkLine::UpdateLine(BulletManager& manager) {

	if (!isAlive_) return false;

	BulletBase* bulletA = manager.FindById(idA_);
	BulletBase* bulletB = manager.FindById(idB_);

	// どちらかが消えていたら線も消す（Unityのnullチェック相当）
	if (!bulletA || !bulletB) {
		isAlive_ = false;
		return false;
	}

	posStart_ = bulletA->sphere.transform.position;
	posEnd_ = bulletB->sphere.transform.position;

	return true;
}

void BulletLinkLine::Draw(DxLibCommon* dxLib, float floorY) const {

	if (!isAlive_) return;

	// 線の中点に、両端を結ぶ向きに長い楕円の影を落とす（BulletLongと同じ考え方）
	Vector3 mid = (posStart_ + posEnd_) * 0.5f;
	Vector3 segment = posEnd_ - posStart_;
	float shadowRadiusAlong = segment.Length() * 0.5f + thickness_; // カプセルの丸い先端分も含めた半分の長さ

	dxLib->DrawShadowEllipse(mid, segment, shadowRadiusAlong, thickness_, floorY, dxLib->MakeColor(0, 0, 0));

	dxLib->DrawCapsule(posStart_, posEnd_, thickness_, color_);
}

void BulletLinkLine::TryHitPlayer(Player& player) {

	if (!isAlive_) return;

	// 線分[posStart_, posEnd_]とプレイヤー座標の最近接点を求めて判定する（BulletLongと同じ考え方）
	Vector3 segment = posEnd_ - posStart_;

	float segLenSqr = segment.LengthSqr();

	float t = 0.0f;

	if (segLenSqr > 0.0f) {

		t = (player.GetPosition() - posStart_).Dot(segment) / segLenSqr;

		if (t < 0.0f) t = 0.0f;
		if (t > 1.0f) t = 1.0f;
	}

	Vector3 closest = posStart_ + segment * t;

	Vector3 diff = closest - player.GetPosition();

	float rSum = thickness_ + player.sphere.radius;

	if (diff.LengthSqr() <= rSum * rSum) {

		player.GetDamage(1.0f, closest);

		isAlive_ = false;
	}
}