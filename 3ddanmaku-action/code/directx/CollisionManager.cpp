#include "CollisionManager.h"
#include "Cube.h"
#include "Sphere.h"
#include <cmath>

bool CollisionManager::CheckAABB(const Cube& a, const Cube& b) {

    float halfX = a.transform.localScale.x * 0.5f;

    float halfY = a.transform.localScale.y * 0.5f;

    float halfZ = a.transform.localScale.z * 0.5f;

    float otherHalfX = b.transform.localScale.x * 0.5f;

    float otherHalfY = b.transform.localScale.y * 0.5f;

    float otherHalfZ = b.transform.localScale.z * 0.5f;

    return (fabsf(a.transform.position.x - b.transform.position.x) <= halfX + otherHalfX) &&

        (fabsf(a.transform.position.y - b.transform.position.y) <= halfY + otherHalfY) &&

        (fabsf(a.transform.position.z - b.transform.position.z) <= halfZ + otherHalfZ);

}

bool CollisionManager::CheckSphereSphere(const Sphere& a, const Sphere& b)
{
    float dx = a.transform.position.x - b.transform.position.x;
    float dy = a.transform.position.y - b.transform.position.y;
    float dz = a.transform.position.z - b.transform.position.z;
    float rSum = a.radius + b.radius;
    return dx * dx + dy * dy + dz * dz <= rSum * rSum;
}

bool CollisionManager::CheckCubeSphere(const Cube& box, const Sphere& sphere)
{
    float cx = fmaxf(box.transform.position.x - box.transform.localScale.x * 0.5f,
        fminf(sphere.transform.position.x,
            box.transform.position.x + box.transform.localScale.x * 0.5f));
    float cy = fmaxf(box.transform.position.y - box.transform.localScale.y * 0.5f,
        fminf(sphere.transform.position.y,
            box.transform.position.y + box.transform.localScale.y * 0.5f));
    float cz = fmaxf(box.transform.position.z - box.transform.localScale.z * 0.5f,
        fminf(sphere.transform.position.z,
            box.transform.position.z + box.transform.localScale.z * 0.5f));

    float dx = cx - sphere.transform.position.x;
    float dy = cy - sphere.transform.position.y;
    float dz = cz - sphere.transform.position.z;
    return dx * dx + dy * dy + dz * dz <= sphere.radius * sphere.radius;
}

void CollisionManager::Register(Cube* cube) {

    for (Cube* existing : cubes_) {
        cubePairs_.push_back({ existing, cube, false });  // 既存の全 Cube とペアを作る
    }

    for (Sphere* existing : spheres_) {
        mixedPairs_.push_back({ cube, existing, false });  // cube と sphere 
    }

    cubes_.push_back(cube);

}

void CollisionManager::Register(Sphere* sphere) {

    for (Sphere* existing : spheres_) {
        spherePairs_.push_back({ existing, sphere, false });  // 既存の全 sphere とペアを作る
    }

    for (Cube* existing : cubes_) {
        mixedPairs_.push_back({ existing, sphere, false });  // cube と sphere 
    }

    spheres_.push_back(sphere);

}

template<typename A, typename B>
void CollisionManager::FireCallbacks(bool isNow, bool wasBefore, A* a, B* b)
{
    if (isNow && !wasBefore) {
        if (a->onCollisionEnter) a->onCollisionEnter(b->gameObject);
        if (b->onCollisionEnter) b->onCollisionEnter(a->gameObject);
    }
    else if (isNow && wasBefore) {
        if (a->onCollisionStay) a->onCollisionStay(b->gameObject);
        if (b->onCollisionStay) b->onCollisionStay(a->gameObject);
    }
    else if (!isNow && wasBefore) {
        if (a->onCollisionExit) a->onCollisionExit(b->gameObject);
        if (b->onCollisionExit) b->onCollisionExit(a->gameObject);
    }
}

void CollisionManager::Update() {

    for (auto& p : cubePairs_) {
        bool hit = CheckAABB(*p.a, *p.b);
        FireCallbacks(hit, p.wasColliding, p.a, p.b);
        p.wasColliding = hit;
    }
    for (auto& p : spherePairs_) {
        bool hit = CheckSphereSphere(*p.a, *p.b);
        FireCallbacks(hit, p.wasColliding, p.a, p.b);
        p.wasColliding = hit;
    }
    for (auto& p : mixedPairs_) {
        bool hit = CheckCubeSphere(*p.cube, *p.sphere);
        FireCallbacks(hit, p.wasColliding, p.cube, p.sphere);
        p.wasColliding = hit;
    }
}
