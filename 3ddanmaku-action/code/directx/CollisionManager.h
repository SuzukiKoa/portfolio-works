#pragma once

#include <vector>

class Cube;  // 前方宣言（Cube.h は含めない）
class Sphere;

class CollisionManager {

public:
    void Register(Cube* cube);  // Cube を1つ登録する
    void Register(Sphere* sphere); // Sphereを1つ登録する
    void Update();              // 毎フレーム呼ぶ

private:
    std::vector<Cube*>   cubes_;
    std::vector<Sphere*> spheres_;

    struct CubePair { Cube* a; Cube* b; bool wasColliding = false; };
    struct SpherePair { Sphere* a; Sphere* b; bool wasColliding = false; };
    struct MixedPair { Cube* cube; Sphere* sphere; bool wasColliding = false; };

    std::vector<CubePair>   cubePairs_;
    std::vector<SpherePair> spherePairs_;
    std::vector<MixedPair>  mixedPairs_;

    static bool CheckAABB(const Cube& a, const Cube& b);
    static bool CheckSphereSphere(const Sphere& a, const Sphere& b);
    static bool CheckCubeSphere(const Cube& box, const Sphere& sphere);

    // 同じような処理なのでテンプレを用意
    template<typename A, typename B>
    static void FireCallbacks(bool isNow, bool wasBefore, A* a, B* b);
};