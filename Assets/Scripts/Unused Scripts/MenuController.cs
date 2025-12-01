using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;
public class MenuController : MonoBehaviour
{
    public GameObject playerCameraCanvas;
    public GameObject startingMenuCanvas;
    public GameObject inGameMenuCanvas; 
    public Button startButton;
    public Button settingsButton;
    public Button exitButton;
    public TMP_Text startText;
    public TMP_Text settingsText;
    public TMP_Text exitText;
    private bool inGameMenuActive = false;
    void Start()
    {
        // Change the button background color
        startButton.image.color = Color.clear;
        settingsButton.image.color = Color.clear;
        exitButton.image.color = Color.clear;
        startText.text = "START";
        startText.color = Color.yellow;
        settingsText.text = "SETTINGS";
        settingsText.color = Color.yellow;
        exitText.text = "EXIT";
        exitText.color = Color.yellow;
        startingMenuCanvas.SetActive(true);
        inGameMenuCanvas.SetActive(false);
        playerCameraCanvas.SetActive(false);
    }
    void Update()
    {
        // Toggle in-game menu with M key
        if (Input.GetKeyDown(KeyCode.M) && !startingMenuCanvas.activeSelf)
        {
            Debug.Log("M key pressed — toggling in-game menu");
            ToggleInGameMenu();
        }
    }
    // Load the main game scene
    public void StartGame()
    {
        startingMenuCanvas.SetActive(false);
        playerCameraCanvas.SetActive(true);
    }

    // Called by In-Game Menu toggle
    public void ToggleInGameMenu()
    {
        inGameMenuActive = !inGameMenuActive;
        inGameMenuCanvas.SetActive(inGameMenuActive);

        // Optional: pause game when in-game menu is open
        Time.timeScale = inGameMenuActive ? 0f : 1f;
    }

    // Load the settings menu scene (or toggle a settings panel)
    public void OpenSettings()
    {
        // Option A: Load a separate settings scene
        // SceneManager.LoadScene("SettingsScene");

        // Option B: Toggle a settings UI panel instead
        // settingsPanel.SetActive(true);

        Debug.Log("Settings button pressed.");
    }

    // Quit the game
    public void ExitGame()
    {
        Debug.Log("Quit button pressed.");

        // Only works in a built application
        Application.Quit();

        // If you're in the Unity editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
