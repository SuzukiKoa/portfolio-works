using UnityEngine;

public class JumpScareTrigger : MonoBehaviour
{
    [Header("Monster Settings")]
    [SerializeField] private GameObject monster_;
    [SerializeField] private Transform spawnPoint_;
    [SerializeField] private Transform targetTransform_;
    [SerializeField] private float speed_ = 10f;
    [SerializeField] private float activeDuration_ = 2f;

    [Header("Item Condition")]
    // この名前が空なら無条件で発動、名前があれば所持チェックを行う
    [SerializeField] private string requiredItemName_ = "";

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource_;

    private bool isTriggered_ = false;
    private bool shouldMove_ = false;
    private float timer_ = 0f;

    private void Start()
    {
        if (monster_ != null)
        {
            monster_.SetActive(false);
        }
    }

    private void Update()
    {
        if (shouldMove_ && monster_ != null)
        {
            if (targetTransform_ != null)
            {
                monster_.transform.position = Vector3.MoveTowards(
                    monster_.transform.position,
                    targetTransform_.position,
                    speed_ * Time.deltaTime
                );
            }

            timer_ += Time.deltaTime;
            if (timer_ >= activeDuration_)
            {
                monster_.SetActive(false);
                shouldMove_ = false;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isTriggered_) return;

        if (other.CompareTag("Player"))
        {
            // 条件チェックの開始
            bool canActivate = false;

            // 1. 必要なアイテム名が指定されていない場合は常に実行可能
            if (string.IsNullOrEmpty(requiredItemName_))
            {
                canActivate = true;
            }
            // 2. アイテム名が指定されている場合はGameDataManagerに確認
            else if (GameDataManager.Instance != null && GameDataManager.Instance.CheckHasItem(requiredItemName_))
            {
                canActivate = true;
            }

            if (canActivate)
            {
                isTriggered_ = true;
                ActivateScare();
            }
        }
    }

    private void ActivateScare()
    {
        if (monster_ != null)
        {
            if (spawnPoint_ != null)
            {
                monster_.transform.position = spawnPoint_.position;
                monster_.transform.rotation = spawnPoint_.rotation;
            }

            monster_.SetActive(true);
            shouldMove_ = true;
            timer_ = 0f;
        }

        if (audioSource_ != null)
        {
            audioSource_.Play();
        }
    }

    private void OnDrawGizmos()
    {
        if (spawnPoint_ != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(spawnPoint_.position, 0.5f);
            Gizmos.DrawRay(spawnPoint_.position, spawnPoint_.forward * 1f);
        }

        if (targetTransform_ != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(targetTransform_.position, Vector3.one * 0.5f);
        }

        if (spawnPoint_ != null && targetTransform_ != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(spawnPoint_.position, targetTransform_.position);
        }
    }
}