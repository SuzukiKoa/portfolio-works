using UnityEngine;

public class DoorInteract : MonoBehaviour, IInteractable
{
    public InteractAction Action => InteractAction.ToggleDoor;

    [SerializeField] private Transform doorPanel;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 3f;
    [SerializeField] private Collider interactCollider; // Ray判定用Collider（基本ON）
    [SerializeField] private Collider physicsCollider;  // 開閉でON/OFF切り替えるCollider

    private string openSE = "door_open";
    private string closeSE = "door_close";

    private bool isOpen = false;
    public bool IsOpen => isOpen;

    private Quaternion closedRot;
    private Quaternion openRot;

    private Collider doorCollider;

    void Start()
    {
        if (doorPanel == null)
        {
            Debug.LogError("DoorPanel が設定されていない");
            return;
        }

        closedRot = doorPanel.localRotation;

        Vector3 openEuler = closedRot.eulerAngles;
        openEuler.y += -openAngle; // 左回り
        openRot = Quaternion.Euler(openEuler);

        doorCollider = GetComponent<Collider>();
    }

    public void OnInteract()
    {
        LockInteract lockScript = GetComponentInChildren<LockInteract>();

        // 錠前が存在し、かつロックされているなら中断
        if (lockScript != null && lockScript.IsLocked)
        {
            // まずは錠前側のインタラクト処理（開錠試行）を呼ぶ
            lockScript.OnInteract();
            return;
        }

        // ※ 途中でもキャンセルして反転できるようにする
        isOpen = !isOpen;          // 目的状態を反転

        // SE 再生
        SoundManager.Instance.PlaySE(isOpen ? openSE : closeSE);

        // Collider の ON/OFF
        if (physicsCollider != null)
        {
            physicsCollider.enabled = !isOpen;
        }

        // 現在の動きをキャンセル
        StopAllCoroutines();

        // 目標角度設定
        Quaternion targetRot = isOpen ? openRot : closedRot;

        // 再スタート（途中角度から向きを変更）
        StartCoroutine(RotateDoor(targetRot));
    }

    private System.Collections.IEnumerator RotateDoor(Quaternion targetRot)
    {
        float targetY = targetRot.eulerAngles.y;

        while (Mathf.Abs(Mathf.DeltaAngle(doorPanel.localEulerAngles.y, targetY)) > 0.1f)
        {
            Vector3 currentEuler = doorPanel.localEulerAngles;

            currentEuler.y = Mathf.MoveTowardsAngle(
                currentEuler.y,
                targetY,
                openSpeed * Time.deltaTime * 60f
            );

            doorPanel.localEulerAngles = currentEuler;
            yield return null;
        }

        doorPanel.localRotation = targetRot;
    }
    public void OpenDoorByAI()
    {
        if (isOpen) return;

        isOpen = true;
        SoundManager.Instance.PlaySE(openSE);

        if (physicsCollider != null)
        {
            physicsCollider.enabled = false;
        }

        StopAllCoroutines();
        StartCoroutine(RotateDoor(openRot));
    }

    /// <summary>
    /// 音やアニメーションを介さず、即座にドアを閉じた状態にリセットします。
    /// </summary>
    public void ForceCloseInstant()
    {
        // 実行中の開閉アニメーションを停止します
        StopAllCoroutines();

        // 内部フラグを閉じている状態に設定します
        isOpen = false;

        // ドアパネルの回転を初期状態（閉じている角度）に即座に書き換えます
        if (doorPanel != null)
        {
            doorPanel.localRotation = closedRot;
        }

        // 物理コライダーを有効にします
        if (physicsCollider != null)
        {
            physicsCollider.enabled = true;
        }
    }
}
