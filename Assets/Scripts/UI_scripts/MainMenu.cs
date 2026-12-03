using UnityEngine;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] GameObject titlePanel;         // "ARCADE GAMES" header
    [SerializeField] GameObject mainPanel;          // your OptionsPanel (Play / Quit)
    [SerializeField] GameObject levelSelectPanel;

    [Header("First selected buttons (keyboard)")]
    [SerializeField] GameObject playButton;         // Play on the main panel
    [SerializeField] GameObject firstLevelButton;   // Level 1 button (always unlocked)

    void Start()
    {
        Time.timeScale = 1f;                        // in case you arrive from a paused level
        AudioListener.pause = false;                // pause also survives a scene load
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ShowMain();
    }

    // Play button's On Click
    public void LevelSelect()
    {
        titlePanel.SetActive(false);
        mainPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(firstLevelButton);
    }

    // Back button's On Click (on the level-select panel)
    public void Back() => ShowMain();

    void ShowMain()
    {
        levelSelectPanel.SetActive(false);
        titlePanel.SetActive(true);
        mainPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(playButton);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}