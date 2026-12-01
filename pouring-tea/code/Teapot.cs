using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teapot : MonoBehaviour
{
    [SerializeField] private GameObject teaPrefab_ = null;      //注ぐお茶プレハブ

    [SerializeField] private Transform pouringPoint_;           // 注ぎ口の位置

    [SerializeField] private float pouringInterval_ = 0.05f;    // お茶の生成間隔

    [SerializeField] private float maxTeaAmount_ = 100;         // お茶の総量

    private float currentTeaAmount_ = 0f;                        // 現在のお茶の量

    private float pouringTimer_ = 0f;        // お茶の生成間隔タイマー

    void Start()
    {
        currentTeaAmount_ = maxTeaAmount_;

    }

    void Update()
    {
        if (currentTeaAmount_ >= 0)
        {
            Vector3 forward = transform.forward;
            float dot = Vector3.Dot(forward, Vector3.forward);
            float angle = Vector3.Angle(forward, Vector3.down);

            // 注ぐ判定
            bool isPourable =
                angle < 50f ||                     // 真下
                (forward.y < 0.7f && dot > 0) ||   // 前少し下から水平ちょい上
                (forward.y < -0.6f && dot < 0);    // 後ろ下から上少し後ろ

            if (isPourable)
            {
                pouringTimer_ += Time.deltaTime;
                if (pouringTimer_ >= pouringInterval_)
                {
                    Instantiate(teaPrefab_, pouringPoint_.position, Quaternion.identity);
                    pouringTimer_ = 0f;
                    currentTeaAmount_--;
                }
            }
        }
    }
}
