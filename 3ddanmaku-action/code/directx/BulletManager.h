#pragma once
#include <vector>
#include <memory>
#include <cstdint>
#include "BulletData.h"
#include "BulletLinkLine.h"

class DxLibCommon;
class BulletBase;
class Player;

class BulletManager {

public:

	BulletManager();
	~BulletManager();

	// 弾を1つ生成して追加する
	// prefabないのでクラス生成
	// 戻り値は発行したID
	uint64_t Add(DxLibCommon* dxLib, const BulletData& data);

	void Update(float deltaTime, Player& player);

	void Draw(DxLibCommon* dxLib, float floorY) const;

	void ClearAll();

	// IDから弾を検索する。見つからなければnullptr
	BulletBase* FindById(uint64_t id);

	// 2つの弾をIDを元に線でつなぐ
	void CreateLink(DxLibCommon* dxLib, uint64_t idA, uint64_t idB, float thickness = 0.2f);

private:

	std::vector<std::unique_ptr<BulletBase>> bullets_; // 弾を何発でも入れられる配列

	static std::unique_ptr<BulletBase> CreateBullet(BulletType type);

	std::vector<BulletLinkLine> links_; // 弾同士をつなぐリンク線

	uint64_t nextId_ = 1; // 0は「無効なID」として予約
};