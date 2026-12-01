using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 4f;
    [SerializeField] private float jumpHeight = 0.3f;
    [SerializeField] private float gravity = 9.81f;

    [Header("Interaction Settings")]
    [SerializeField] private LayerMask interactLayer;
    [SerializeField] private float interactRange = 1f;
    [SerializeField] private GameObject interactUI;
    [SerializeField] private TMP_Text interactText;

    [Header("Inventory & Special Flags")]
    // マスターキーフラグ：インスペクタから設定可能
    [SerializeField] private bool isMasterKey_ = false;
    public bool IsMasterKey => isMasterKey_;

    [Header("Effects & Audio")]
    [SerializeField] private Light playerLight;
    [SerializeField] private AudioSource footstepSource;
    [SerializeField] private AudioClip runFootstep;

    private float footstepTimer = 0f;
    private float walkStepInterval = 0.5f;
    private float runStepInterval = 0.3f;
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private Camera camera;
    private bool isOnLight = false;

    private bool canMove_ = true;
    public bool CanMove { get { return canMove_; } set { canMove_ = value; } }

    void Start()
    {
        camera = Camera.main;
        controller = GetComponent<CharacterController>();
        playerLight.enabled = false;
    }

    void Update()
    {
        if (!canMove_) return;

        GroundCheck();
        MovePlayer();
        ApplyGravity();
        Interact();
        PlayerLight();
        HandleFootsteps();
    }

    private void GroundCheck()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }
    }

    private void MovePlayer()
    {
        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * 2f * gravity);
        }
    }

    private void ApplyGravity()
    {
        velocity.y -= gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void Interact()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsPaused)
        {
            interactUI.SetActive(false);
            return;
        }

        Ray ray = new Ray(camera.transform.position, camera.transform.forward);
        RaycastHit hit;

        interactUI.SetActive(false);

        if (Physics.Raycast(ray, out hit, interactRange, interactLayer))
        {
            IInteractable interactObj = hit.collider.GetComponentInParent<IInteractable>();
            if (interactObj != null)
            {
                interactUI.SetActive(true);
                interactText.text = "Press E to Interact";

                if (Input.GetKeyDown(KeyCode.E))
                {
                    interactObj.OnInteract();
                }
            }
        }
    }

    private void PlayerLight()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (GameDataManager.Instance.CheckHasItem("Light"))
            {
                isOnLight = !isOnLight;
                playerLight.enabled = isOnLight;
            }
        }
    }

    private void HandleFootsteps()
    {
        if (!isGrounded)
        {
            footstepTimer = 0f;
            return;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        if (Mathf.Abs(x) < 0.1f && Mathf.Abs(z) < 0.1f)
        {
            footstepTimer = 0f;
            return;
        }

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float interval = isRunning ? runStepInterval : walkStepInterval;

        footstepTimer += Time.deltaTime;

        if (footstepTimer > interval)
        {
            footstepTimer = 0f;
            if (isRunning) { footstepSource.PlayOneShot(runFootstep); }
        }
    }
}