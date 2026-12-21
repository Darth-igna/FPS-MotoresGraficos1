using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState { Menu, Preparing, WaveActive, Victory, Defeat }

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    // si es true, al recargar la escena el juego empieza directo
    private static bool autoStart;

    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject endPanel;

    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text statsText;
    [SerializeField] private TMP_Text recordText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text enemiesText;

    private GameState state = GameState.Menu;
    private WaveManager waveManager;
    private PlayerInput playerInput;

    private int score;
    private int kills;
    private int coins;

    void Awake()
    {
        Instance = this;
        Enemy.AliveCount = 0;
    }

    void Start()
    {
        waveManager = FindFirstObjectByType<WaveManager>();
        playerInput = FindFirstObjectByType<PlayerInput>();

        endPanel.SetActive(false);
        UpdateTexts();

        if (autoStart)
        {
            autoStart = false;
            StartGame();
        }
        else
        {
            SetState(GameState.Menu);
        }
    }

    void Update()
    {
        enemiesText.text = "Enemigos: " + Enemy.AliveCount;

        if (!IsPlaying())
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public bool IsPlaying()
    {
        return state == GameState.Preparing || state == GameState.WaveActive;
    }

    //  Máquina de estados 
    public void SetState(GameState newState)
    {
        // cuando el juego terminó, el estado ya no cambia
        if (state == GameState.Victory || state == GameState.Defeat)
            return;

        state = newState;

        switch (state)
        {
            case GameState.Menu:
                Time.timeScale = 0f;
                playerInput.enabled = false;
                menuPanel.SetActive(true);
                recordText.text = "Récord: " + PlayerPrefs.GetInt("HighScore", 0);
                break;

            case GameState.Preparing:
                Time.timeScale = 1f;
                playerInput.enabled = true;
                menuPanel.SetActive(false);
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                break;

            case GameState.Victory:
            case GameState.Defeat:
                playerInput.enabled = false;
                SaveData();
                Invoke("ShowEndPanel", 1.5f);
                break;
        }
    }

    public void Victory()
    {
        if (IsPlaying())
            SetState(GameState.Victory);
    }

    public void Defeat()
    {
        if (IsPlaying())
            SetState(GameState.Defeat);
    }

    //  Botones 
    public void StartGame()
    {
        // si se toca JUGAR después de terminar, se reinicia la partida
        if (state == GameState.Victory || state == GameState.Defeat)
        {
            RestartGame();
            return;
        }

        if (state != GameState.Menu)
            return;

        SetState(GameState.Preparing);
        waveManager.StartWaves();
    }

    public void RestartGame()
    {
        autoStart = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    // Puntaje
    public void AddKill(int points)
    {
        if (!IsPlaying()) return;

        kills++;
        score += points;
        UpdateTexts();
    }

    public void AddCoin()
    {
        if (!IsPlaying()) return;

        coins++;
        score += 5;
        UpdateTexts();
    }

    void UpdateTexts()
    {
        scoreText.text = "Puntos: " + score;
        coinsText.text = "Monedas: " + coins;
    }

    //  PlayerPrefs 
    void SaveData()
    {
        if (score > PlayerPrefs.GetInt("HighScore", 0))
            PlayerPrefs.SetInt("HighScore", score);

        PlayerPrefs.SetInt("TotalKills", PlayerPrefs.GetInt("TotalKills", 0) + kills);
        PlayerPrefs.SetInt("TotalCoins", PlayerPrefs.GetInt("TotalCoins", 0) + coins);
        PlayerPrefs.Save();
    }

    void ShowEndPanel()
    {
        menuPanel.SetActive(false);
        endPanel.SetActive(true);

        if (state == GameState.Victory)
        {
            resultText.text = "VICTORIA";
            resultText.color = Color.green;
        }
        else
        {
            resultText.text = "DERROTA";
            resultText.color = Color.red;
        }

        statsText.text = "Puntos: " + score
                       + "\nRécord: " + PlayerPrefs.GetInt("HighScore", 0)
                       + "\nBajas: " + kills
                       + "\nMonedas: " + coins;

        Time.timeScale = 0f;
    }
}