#include "BulletManager.h"
#include "BulletBase.h"
#include "BulletNormal.h"
#include "BulletLong.h"
#include "DxLibCommon.h"
#include <algorithm>

BulletManager::BulletManager() = default;
BulletManager::~BulletManager() = default;

std::unique_ptr<BulletBase> BulletManager::CreateBullet(BulletType type) {

	switch (type) {

	case BulletType::Normal:
		return std::make_unique<BulletNormal>();

	case BulletType::Long:
		return std::make_unique<BulletLong>();

	default:
		return nullptr;
	}
}


uint64_t BulletManager::Add(DxLibCommon* dxLib, const BulletData& data) {

	auto bullet = CreateBullet(data.type);

	if (!bullet) { return 0; }

	bullet->Initialize(dxLib, data);

	uint64_t id = nextId_++;
	bullet->SetId(id);

	bullets_.push_back(std::move(bullet));

	return id;
}

void BulletManager::Update(float deltaTime, Player& player) {

	// 全弾を更新し、プレイヤーとの当たり判定を行う

	for (auto& bullet : bullets_) {

		if (!bullet->IsAlive()) { continue; }

		bullet->Update(deltaTime);

		bullet->TryHitPlayer(player);
	}

	bullets_.erase(

		std::remove_if(bullets_.begin(), bullets_.end(),
			[](const std::unique_ptr<BulletBase>& b) { return !b->IsAlive(); }),

		bullets_.end()
	);

	// リンク線の更新（両端の弾が生きているかをIDで確認しつつ位置を追従させる）
	for (auto& link : links_) {

		if (!link.UpdateLine(*this)) { continue; }

		link.TryHitPlayer(player);
	}

	links_.erase(

		std::remove_if(links_.begin(), links_.end(),
			[](const BulletLinkLine& l) { return !l.IsAlive(); }),

		links_.end()
	);
}

void BulletManager::ClearAll() {

	bullets_.clear();

	links_.clear();
}

void BulletManager::Draw(DxLibCommon* dxLib, float floorY) const {

	for (const auto& bullet : bullets_) {

		bullet->Draw(dxLib, floorY);
	}

	for (const auto& link : links_) {

		link.Draw(dxLib, floorY);
	}
}

BulletBase* BulletManager::FindById(uint64_t id) {

	if (id == 0) { return nullptr; }

	for (auto& bullet : bullets_) {

		if (bullet->GetId() == id && bullet->IsAlive()) {

			return bullet.get();
		}
	}

	return nullptr;
}

void BulletManager::CreateLink(DxLibCommon* dxLib, uint64_t idA, uint64_t idB, float thickness) {

	if (idA == 0 || idB == 0) { return; }

	if (!FindById(idA) || !FindById(idB)) { return; }

	unsigned int color = dxLib->MakeColor(255, 0, 0); // Unity版と同じく赤固定

	links_.emplace_back(idA, idB, thickness, color);
}