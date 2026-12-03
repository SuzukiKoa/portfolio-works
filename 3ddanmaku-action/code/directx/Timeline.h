#pragma once
#include <vector>
#include <functional>

// Unityのコルーチン(yield return)を再現するための簡易スケジューラ
// Do() = 即実行する処理
// Wait() = 指定秒数だけ足止めする処理
// を順番にキューへ積んでおき、Update()で毎フレーム先頭から消化していく
class Timeline {

public:

	// 即実行される処理を追加する
	Timeline& Do(std::function<void()> action);

	// 指定秒数待つ処理を追加する
	Timeline& Wait(float seconds);

	// 毎フレーム呼び出す。現在位置から進められるところまで進める
	void Update(float deltaTime);

	// 全ステップを消化し終えたか
	bool IsFinished() const;

	// 中身をクリアして最初から積み直せる状態に戻す
	void Reset();

private:

	enum class StepType {
		Action,
		Wait
	};

	struct Step {
		StepType type;
		std::function<void()> action;
		float duration;
	};

	std::vector<Step> steps_;
	size_t currentStep_ = 0;
	float timer_ = 0.0f;
};