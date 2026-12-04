using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

// On the Door ROOT, next to its Animator. The script decides WHEN; the Animator Controller decides HOW.
public class Door : MonoBehaviour
{
    static readonly int OpenId = Animator.StringToHash("Open");

    [SerializeField] Animator animator;
    [SerializeField] Transform player;
    [SerializeField] float range = 3f;
    [SerializeField] float closeDelay = 1.5f;

    [Header("Sound (optional: played by the clips' Animation Events)")]
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip latchClip;
    [SerializeField] AudioClip thudClip;

    public bool IsOpen { get; private set; }
    float leftAt = -1f;

    void Reset() { animator = GetComponent<Animator>(); }

    void Update()
    {
        if (player == null || Time.timeScale == 0f) return;   // no player, or paused

        bool near = (player.position - transform.position).sqrMagnitude <= range * range;

        if (near && !IsOpen && InteractPressed())
            SetOpen(true);

        if (IsOpen)
        {
            if (near) leftAt = -1f;
            else if (leftAt < 0f) leftAt = Time.time;
            else if (Time.time - leftAt >= closeDelay) SetOpen(false);
        }
    }

    // The ONLY place that writes the parameter. The E key, a lever and the level intro all call this.
    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        animator.SetBool(OpenId, value);
    }

    // Called by the Animation Events in Door_Open and Door_Close. Does nothing until clips are assigned.
    public void PlaySound(string id)
    {
        if (source == null) return;
        if (id == "door-open" && latchClip != null) source.PlayOneShot(latchClip);
        else if (id == "door-shut" && thudClip != null) source.PlayOneShot(thudClip);
    }

    static bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }
}