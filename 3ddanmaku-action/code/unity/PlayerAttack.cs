using UnityEngine;

/// <summary>
/// 攻撃と攻撃後の隙を担当する。
/// Updateは持たない(PlayerControllerから呼ばれる)。
/// </summary>
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float attackRadius_ = 1.5f;              // 攻撃範囲
    [SerializeField] private float attackCooldownTime_ = 0.4f; // 攻撃後の隙時間(秒)
    [SerializeField] private GameObject attackBillboard_;      // 攻撃エフェクトのビルボード

    // 後隙の最中か(被弾で割り込まれても残りが続く)
    public bool IsCoolingDown => isCoolingDown_;

    private PlayerController player_;
    private PlayerMovement movement_;

    private bool isCoolingDown_ = false;
    private float cooldownTimer_ = 0f;

    void Awake()
    {
        player_ = GetComponent<PlayerController>();
        movement_ = GetComponent<PlayerMovement>();
    }

    /// <summary>
    /// 攻撃入力の判定と実行
    /// </summary>
    public void UpdateAttack()
    {
        if (!movement_.IsGrounded || player_.IsMutekiDamaged)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            // ダッシュ中ならダッシュをキャンセル
            player_.EndDash();

            // 攻撃判定の中心(現在座標 + 前方 + 縦の位置)
            Vector3 attackPosition = transform.position + transform.forward + Vector3.up * 0.5f;
            Collider[] hitAttackInfos = Physics.OverlapSphere(attackPosition, attackRadius_);

            // 攻撃位置にエフェクトを出す
            Instantiate(attackBillboard_, attackPosition, Quaternion.identity);

            bool hitAny = false;
            foreach (Collider hitAttackInfo in hitAttackInfos)
            {
                IHitAttack hitAttack = hitAttackInfo.GetComponent<IHitAttack>();
                if (hitAttack != null)
                {
                    // 100ダメージ与える
                    hitAttack.OnHitAttack(100f);
                    hitAny = true;
                }
            }

            // 何かに当たったらヒットストップ(1振りにつき1回)
            if (hitAny)
            {
                HitStop.Trigger();
            }

            // 後隙開始
            isCoolingDown_ = true;
            cooldownTimer_ = attackCooldownTime_;
            player_.BeginAttack();
        }
    }

    /// <summary>
    /// 後隙の更新。終わったフレームに true を返す。
    /// </summary>
    public bool UpdateCooldown()
    {
        cooldownTimer_ -= Time.deltaTime;
        if (cooldownTimer_ <= 0f)
        {
            isCoolingDown_ = false;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 後隙を強制終了(復帰移動の開始時など)
    /// </summary>
    public void ResetCooldown()
    {
        isCoolingDown_ = false;
    }
}
