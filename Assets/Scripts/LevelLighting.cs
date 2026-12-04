using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

[System.Serializable]
public struct LevelLook
{
    public Color sun;
    public float intensity;
    public Color ambient;
    public Color fog;
    public float fogDensity;
}

// Put this on a "LevelLook" prefab that also holds the level's one Directional Light as a child.
// One row per build index: 0 = MainMenu, 1-5 = Level1-5. Credits (6) falls back on the last row.
public class LevelLighting : MonoBehaviour
{
    [SerializeField] Light sun;
    [SerializeField] LevelLook[] looks = new LevelLook[6];

    void Awake()
    {
        if (sun == null) sun = GetComponentInChildren<Light>();

        int index = Mathf.Clamp(SceneManager.GetActiveScene().buildIndex, 0, looks.Length - 1);
        LevelLook look = looks[index];

        // Without this line the ambient colour is silently ignored (Environment Source = Skybox).
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambient;

        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = look.fog;
        RenderSettings.fogDensity = look.fogDensity;

        if (sun == null) return;
        RenderSettings.sun = sun;
        sun.color = look.sun;
        sun.intensity = look.intensity;
    }

    // Runs when the component is added: fills the table with STARTING values.
    // Replace every number with your own and write the reason in the README.
    void Reset()
    {
        sun = GetComponentInChildren<Light>();
        looks = new LevelLook[]
        {
            Row("#FFFFFF", 0.60f, "#4A5568", "#000000", 0.000f),  // 0 menu
            Row("#FFE9C8", 1.10f, "#6E86A8", "#9AA9BE", 0.000f),  // 1 morning
            Row("#FFC178", 0.95f, "#5A6B8C", "#C0B49E", 0.004f),  // 2 late afternoon
            Row("#4A5A78", 0.28f, "#232C44", "#0E131C", 0.010f),  // 3 night
            Row("#BFE6FF", 0.55f, "#3E5C78", "#16324A", 0.020f),  // 4 ice cavern
            Row("#C8CFDC", 0.50f, "#55606E", "#3A4048", 0.030f),  // 5 storm
        };
    }

    static LevelLook Row(string sun, float intensity, string ambient, string fog, float density)
    {
        return new LevelLook { sun = Hex(sun), intensity = intensity, ambient = Hex(ambient), fog = Hex(fog), fogDensity = density };
    }

    static Color Hex(string h)
    {
        ColorUtility.TryParseHtmlString(h, out Color c);
        return c;
    }
}