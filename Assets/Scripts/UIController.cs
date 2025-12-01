using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class UIController : MonoBehaviour
{
    [Header("Canvases")]
    public GameObject startingMenuCanvas;   // Main menu
    public GameObject playerHUDCanvas;      // Player HUD / Game UI
    public GameObject inGameMenuCanvas;     // In-game menu toggled by M

    [Header("Main Menu Buttons")]
    public Button startButton;
    public Button ssettingsButton;
    public Button sexitButton;
    public TMP_Text startText;
    public TMP_Text ssettingsText;
    public TMP_Text sexitText;

    [Header("Game Menu Buttons")]
    public Button resumeButton;
    public Button gsettingsButton;
    public Button gexitButton;
    public TMP_Text resumeText;
    public TMP_Text gsettingsText;
    public TMP_Text gexitText;

    [Header("Player HUD Texts")]
    public TMP_Text healthText;
    public TMP_Text coinageText;
    public TMP_Text timerText;
    public TMP_Text infoText;

    [Header("Player Stats")]
    public float maxHealth = 30;

    private float currentHealth;
    private int coins = 0;
    private float timer = 60f;
    private bool isTimerRunning;
    private bool inGameMenuActive = false;

    void Start()
    {
        // --- Main Menu Setup ---
        startButton.image.color = Color.clear;
        ssettingsButton.image.color = Color.clear;
        sexitButton.image.color = Color.clear;
        resumeButton.image.color = Color.clear;
        gsettingsButton.image.color = Color.clear;
        gexitButton.image.color = Color.clear;

        startText.text = "START";
        startText.color = Color.yellow;
        ssettingsText.text = "SETTINGS";
        ssettingsText.color = Color.yellow;
        sexitText.text = "EXIT";
        sexitText.color = Color.yellow;
        resumeText.text = "RESUME";
        resumeText.color = Color.yellow;
        gsettingsText.text = "SETTINGS";
        gsettingsText.color = Color.yellow;
        gexitText.text = "EXIT";
        gexitText.color = Color.yellow;

        startButton.onClick.AddListener(StartGame);
        ssettingsButton.onClick.AddListener(OpenSettings);
        sexitButton.onClick.AddListener(ExitGame);
        resumeButton.onClick.AddListener(ResumeGame);
        gsettingsButton.onClick.AddListener(OpenSettings);
        gexitButton.onClick.AddListener(ExitGame);


        startingMenuCanvas.SetActive(true);
        playerHUDCanvas.SetActive(false);
        inGameMenuCanvas.SetActive(false);

        // --- Player HUD Setup ---
        currentHealth = maxHealth;
        UpdateHealthUI();
        UpdateCoinsUI();
        UpdateTimerUI();

        StartCoroutine(PulseTimer());
    }

    void Update()
    {
        // --- In-Game Menu Toggle ---
        if (Input.GetKeyDown(KeyCode.M) && !startingMenuCanvas.activeSelf)
        {
            ToggleInGameMenu();
        }

        // --- Timer Countdown ---
        if (isTimerRunning)
        {
            timer -= Time.deltaTime;
            if (timer < 0) timer = 0;
            UpdateTimerUI();
        }

        // --- Debug Inputs for Testing ---
        if (Input.GetKeyDown(KeyCode.H)) TakeDamage(10f);
        if (Input.GetKeyDown(KeyCode.C)) AddCoins(1);
        if (Input.GetKeyDown(KeyCode.D)) AddCoins(5);
    }

    // --- Main Menu Functions ---
    public void StartGame()
    {
        startingMenuCanvas.SetActive(false);
        playerHUDCanvas.SetActive(true);
        inGameMenuCanvas.SetActive(false);
        inGameMenuActive = false;
        Time.timeScale = 1f;
        isTimerRunning = true;
    }

    public void OpenSettings()
    {
        Debug.Log("Settings button pressed.");
    }

    public void ExitGame()
    {
        Debug.Log("Quit button pressed.");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // --- In-Game Menu Toggle ---
    public void ToggleInGameMenu()
    {
        if (inGameMenuCanvas == null)
        {
            Debug.LogWarning("In-game menu canvas not assigned!");
            return;
        }

        inGameMenuActive = !inGameMenuActive;
        inGameMenuCanvas.SetActive(inGameMenuActive);
        

        // Optional: pause game when menu is open
        Time.timeScale = inGameMenuActive ? 0f : 1f;
    }
    public void ResumeGame()
{
    // Hide in-game menu
    inGameMenuActive = false;
    inGameMenuCanvas.SetActive(false);

    // Ensure player HUD is visible
    playerHUDCanvas.SetActive(true);

    // Resume time
    Time.timeScale = 1f;
}

    // --- Player HUD Functions ---
    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;
        UpdateHealthUI();
        UpdateInfoHealthUI(amount);
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateCoinsUI();
        UpdateInfoCoinUI(amount);
    }

    void UpdateHealthUI()
    {
        healthText.text = currentHealth.ToString("0") + "/" + maxHealth.ToString("0") + " h";
        if (currentHealth <= maxHealth / 5)
        {
            healthText.color = new Color(240f / 255f, 116f / 255f, 116f / 255f);
        }
    }

    void UpdateCoinsUI()
    {
        coinageText.text = "$" + coins.ToString();
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        if (minutes == 0 && seconds <= 30)
        {
            timerText.color = new Color(240f / 255f, 116f / 255f, 116f / 255f);
        }
    }

    void UpdateInfoCoinUI(float amount)
    {
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        string coinText = amount == 1 ? "coin" : "coins";
        infoText.text = string.Format("{0:00}:{1:00}", minutes, seconds) + " - Woohoo! You gained " + amount + " " + coinText + "!";
    }

    void UpdateInfoHealthUI(float amount)
    {
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        infoText.text = string.Format("{0:00}:{1:00}", minutes, seconds) + " - Oh no! You lost " + amount + " health!";
    }

    IEnumerator PulseTimer()
    {
        float originalSize = timerText.fontSize;
        float pulseAmount = 3f;
        float pulseDuration = 0.3f;

        while (timer > 0)
        {
            int minutes = Mathf.FloorToInt(timer / 60);
            int seconds = Mathf.FloorToInt(timer % 60);

            if (minutes == 0 && seconds <= 30)
            {
                float elapsed = 0f;
                while (elapsed < pulseDuration)
                {
                    timerText.fontSize = Mathf.Lerp(originalSize, originalSize + pulseAmount, elapsed / pulseDuration);
                    elapsed += Time.deltaTime;
                    yield return null;
                }

                elapsed = 0f;
                while (elapsed < pulseDuration)
                {
                    timerText.fontSize = Mathf.Lerp(originalSize + pulseAmount, originalSize, elapsed / pulseDuration);
                    elapsed += Time.deltaTime;
                    yield return null;
                }

                yield return new WaitForSeconds(1f - 2 * pulseDuration);
            }
            else
            {
                timerText.fontSize = originalSize;
                yield return null;
            }
        }

        timerText.fontSize = originalSize;
    }
}

