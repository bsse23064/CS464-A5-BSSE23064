using TMPro;
using Unity.Profiling;
using UnityEngine;

public class FrameStats : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] float refreshSeconds = 0.25f;   // four labels a second

    ProfilerRecorder batches;
    ProfilerRecorder gcAlloc;

    float accum;       // sum of frame times since the last label
    int frames;
    float worst;       // worst frame since the last label (ms)
    float nextRefresh;

    void OnEnable()
    {
        batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
    }

    void OnDisable()
    {
        batches.Dispose();
        gcAlloc.Dispose();
    }

    void Update()
    {
        float ms = Time.unscaledDeltaTime * 1000f;
        accum += ms;
        frames++;
        if (ms > worst) worst = ms;

        if (Time.unscaledTime < nextRefresh) return;
        nextRefresh = Time.unscaledTime + refreshSeconds;

        // SetText with {0} placeholders formats without building a new string each time.
        label.SetText(
            "{0:1} ms (worst {1:1})\nBatches {2}\nGC {3} B",
            accum / frames, worst, (int)batches.LastValue, (int)gcAlloc.LastValue);

        accum = 0f; frames = 0; worst = 0f;
    }
}