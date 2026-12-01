// using UnityEditor.Sprites;
using UnityEngine;
using UnityEngine.Splines;

public class RoadSegment : MonoBehaviour
{
    public Transform startPoint; // 連結の入口
    public Transform endPoint;   // 連結の出口

    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material nextMaterial;

    [HideInInspector] public float endScore;
    
    [SerializeField] private SplineContainer splineContainer; // Splineがあれば設定

    [SerializeField] private Collider safeZoneCollider; // SafeZone判定用のCollider

    public float Length
    {
        get
        {
            if (splineContainer != null && splineContainer.Splines.Count > 0)
            {
                return SplineUtility.CalculateLength(
                    splineContainer.Splines[0],
                    splineContainer.transform.localToWorldMatrix
                );
            }
            return StraightLength; // Splineが無ければ直線距離にフォールバック
        }
    }

    private float StraightLength =>
        (startPoint != null && endPoint != null)
            ? Vector3.Distance(startPoint.position, endPoint.position)
            : 0f;

    void Awake()
    {
        AutoSetupIfNeeded();
    }

    void AutoSetupIfNeeded()
    {
        if (startPoint == null)
        {
            Transform t = transform.Find("StartPoint");
            if (t != null) startPoint = t;
        }

        if (endPoint == null)
        {
            Transform t = transform.Find("EndPoint");
            if (t != null) endPoint = t;
        }

        if (targetRenderer == null)
        {
            Transform safeZone = transform.Find("SafeZones");
            if (safeZone != null)
                targetRenderer = safeZone.GetComponentInChildren<MeshRenderer>();
        }

        if (normalMaterial == null)
            normalMaterial = Resources.Load<Material>("Materials/Road_Normal");

        if (nextMaterial == null)
            nextMaterial = Resources.Load<Material>("Materials/Road_Next");

        if (startPoint == null || endPoint == null)
            Debug.LogWarning($"{name}: StartPoint/EndPointが見つかりません");
        if (targetRenderer == null)
            Debug.LogWarning($"{name}: SafeZone配下にRendererが見つかりません");

        if (safeZoneCollider == null)
        {
            Transform safeZone = transform.Find("SafeZone");
            if (safeZone != null)
                safeZoneCollider = safeZone.GetComponentInChildren<Collider>();
        }
    }

    public void SetHighlight(bool isNext)
    {
        if (targetRenderer != null)
            targetRenderer.material = isNext ? nextMaterial : normalMaterial;

        if (safeZoneCollider != null)
            safeZoneCollider.enabled = isNext;
    }

    void OnDrawGizmos()
    {
        if (startPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(startPoint.position, 0.3f);
        }
        if (endPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(endPoint.position, 0.3f);
        }
    }
}