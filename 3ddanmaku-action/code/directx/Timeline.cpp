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
    float timeLeft = deltaTime;   // このフレームで使える時間
    while (currentStep_ < steps_.size()) {
        Step& step = steps_[currentStep_];
        if (step.type == StepType::Action) {
            step.action();
            currentStep_++;
        }
        else {
            float need = step.duration - timer_;  // Wait完了まであと何秒か
            if (timeLeft < need) {
                timer_ += timeLeft;
                break;
            }
            timeLeft -= need;   // 余った時間は次のステップへ
            timer_ = 0.0f;
            currentStep_++;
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