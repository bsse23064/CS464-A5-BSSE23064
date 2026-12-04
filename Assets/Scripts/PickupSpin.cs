using UnityEngine;

// On the Coin root. The trigger collider stays on the root; only the Visual child spins and bobs.
public class PickupSpin : MonoBehaviour
{
    [SerializeField] Transform visual;
    [SerializeField] float degreesPerSecond = 90f;   // one turn every 4.0 s
    [SerializeField] float bobHeight = 0.12f;
    [SerializeField] float bobSpeed = 1.5f;          // bobs per second
    public float bobPhase;                           // radians, different for each pickup in a row

    Vector3 basePos;

    void Reset() { visual = transform.Find("Visual"); }

    void Awake()
    {
        if (visual == null)
        {
            Debug.LogWarning("PickupSpin on '" + name + "' has no Visual child assigned.", this);
            enabled = false;
            return;
        }
        basePos = visual.localPosition;
    }

    void Update()
    {
        visual.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        float bob = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        visual.localPosition = basePos + new Vector3(0f, bob, 0f);
    }
}