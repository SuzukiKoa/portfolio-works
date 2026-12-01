#include "Timeline.h"

Timeline& Timeline::Do(std::function<void()> action) {

	steps_.push_back({ StepType::Action, action, 0.0f });

	return *this;
}

Timeline& Timeline::Wait(float seconds) {

	steps_.push_back({ StepType::Wait, nullptr, seconds });

	return *this;
}

void Timeline::Update(float deltaTime) {

	if (IsFinished()) return;

	// Doは即消化、Waitに当たったら時間経過を待ってそこで止まる
	while (currentStep_ < steps_.size()) {

		Step& step = steps_[currentStep_];

		if (step.type == StepType::Action) {

			step.action();
			currentStep_++;
		}
		else {
			timer_ += deltaTime;

			if (timer_ >= step.duration) {
				timer_ = 0.0f;
				currentStep_++;
			}
			else {
				break;
			}
		}
	}
}

bool Timeline::IsFinished() const {
	return currentStep_ >= steps_.size();
}

void Timeline::Reset() {
	steps_.clear();
	currentStep_ = 0;
	timer_ = 0.0f;
}