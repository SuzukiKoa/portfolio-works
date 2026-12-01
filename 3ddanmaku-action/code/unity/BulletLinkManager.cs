using UnityEngine;

public class BulletLinkManager : MonoBehaviour
{
    public static BulletLinkManager Instance { get; private set; }

    [SerializeField] private float linkThickness_ = 0.2f;
    [SerializeField] private Material linkMaterial_;
    [SerializeField] private GameObject linkPrefab_;

    private void Awake() => Instance = this;

    public void CreateLink(BulletBase a, BulletBase b)
    {
        CreateLink(a, b, Color.red, Color.black);
    }

    public void CreateLink(BulletBase a, BulletBase b, Color lineColor)
    {
        CreateLink(a, b, lineColor, Color.black);
    }

    public void CreateLink(BulletBase a, BulletBase b, Color lineColor, Color emissionColor)
    {
        if (a == null || b == null) { return; }

        GameObject go = Instantiate(linkPrefab_);
        BulletLinkLine line = go.GetComponent<BulletLinkLine>();
        line.Initialize(a, b, linkThickness_, linkMaterial_, lineColor, emissionColor);
    }
}