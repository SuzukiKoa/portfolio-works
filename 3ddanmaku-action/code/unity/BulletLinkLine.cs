using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class BulletLinkLine : MonoBehaviour
{
    private BulletBase bulletA_;
    private BulletBase bulletB_;
    private float thickness_;

    public void Initialize(BulletBase a, BulletBase b, float t, Material mat)
    {
        Initialize(a, b, t, mat, Color.red, Color.black);
    }

    public void Initialize(BulletBase a, BulletBase b, float t, Material mat, Color lineColor)
    {
        Initialize(a, b, t, mat, lineColor, Color.black);
    }

    public void Initialize(BulletBase a, BulletBase b, float t, Material mat, Color lineColor, Color emissionColor)
    {
        bulletA_ = a;
        bulletB_ = b;
        thickness_ = t;

        GetComponent<BoxCollider>().isTrigger = true;
        var renderer = GetComponent<MeshRenderer>();
        if (mat != null)
        {
            // 共有の linkMaterial_ を直接書き換えると他のリンク線まで色が変わるため、
            // この線専用に複製してから色を付ける
            renderer.material = new Material(mat);
        }
        renderer.material.color = lineColor;

        // 弾と揃えてEmissionで光らせる(黒が渡されたら発光なし)
        if (emissionColor != Color.black && renderer.material.HasProperty("_EmissionColor"))
        {
            renderer.material.EnableKeyword("_EMISSION");
            renderer.material.SetColor("_EmissionColor", emissionColor);
        }
    }

    private void Start()
    {
        if (bulletA_ == null || bulletB_ == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 posA = bulletA_.transform.position;
        Vector3 posB = bulletB_.transform.position;
        Vector3 dir = posB - posA;

        transform.position = (posA + posB) * 0.5f;
        if (dir != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(dir);
        }
        transform.localScale = new Vector3(thickness_, thickness_, dir.magnitude);
    }

    void Update()
    {
        if (bulletA_ == null)
        {
            Destroy(gameObject);
            return;
        }
        if (bulletB_ == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 posA = bulletA_.transform.position;
        Vector3 posB = bulletB_.transform.position;
        Vector3 dir = posB - posA;

        transform.position = (posA + posB) * 0.5f;
        if (dir != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(dir);
        }
        transform.localScale = new Vector3(thickness_, thickness_, dir.magnitude);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.GetDamage(1, transform.position);
                Destroy(gameObject);
            }
        }
    }
}