
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ShooterGameManager : MonoBehaviour
{
    public static ShooterGameManager gm;

    [Header("Pontuação")]
    public int score = 0;

    [Header("Conclusão da fase")]
    public bool canBeatLevel = false;
    public int beatLevelScore = 0;

    [Header("Cronômetro")]
    public float startTime = 60.0f;
    public TMP_Text mainTimerDisplay;

    [Header("Interface")]
    public TMP_Text mainScoreDisplay;
    public GameObject gameOverScoreOutline;

    [Header("Música")]
    public AudioSource musicAudioSource;

    [Header("Estado do jogo")]
    public bool gameIsOver = false;

    [Header("Botões")]
    public GameObject playAgainButtons;
    public string playAgainLevelToLoad;

    public GameObject nextLevelButtons;
    public string nextLevelToLoad;

    private float currentTime;

    void Awake()
    {
        gm = this;
    }

    void Start()
    {
        currentTime = startTime;

        gameIsOver = false;
        score = 0;

        if (mainScoreDisplay != null)
            mainScoreDisplay.text = "0";

        if (mainTimerDisplay != null)
            mainTimerDisplay.text = currentTime.ToString("0.00");

        if (gameOverScoreOutline != null)
            gameOverScoreOutline.SetActive(false);

        if (playAgainButtons != null)
            playAgainButtons.SetActive(false);

        if (nextLevelButtons != null)
            nextLevelButtons.SetActive(false);
    }

    void Update()
    {
        if (gameIsOver)
            return;

        if (canBeatLevel && score >= beatLevelScore)
        {
            BeatLevel();
            return;
        }

        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            currentTime = 0;
            EndGame();
            return;
        }

        if (mainTimerDisplay != null)
            mainTimerDisplay.text = currentTime.ToString("0.00");
    }

    void EndGame()
    {
        gameIsOver = true;

        if (mainTimerDisplay != null)
            mainTimerDisplay.text = "GAME OVER";

        if (gameOverScoreOutline != null)
            gameOverScoreOutline.SetActive(true);

        if (playAgainButtons != null)
            playAgainButtons.SetActive(true);

        if (musicAudioSource != null)
            musicAudioSource.pitch = 0.5f;
    }

    void BeatLevel()
    {
        gameIsOver = true;

        if (mainTimerDisplay != null)
            mainTimerDisplay.text = "LEVEL COMPLETE";

        if (gameOverScoreOutline != null)
            gameOverScoreOutline.SetActive(true);

        if (nextLevelButtons != null)
            nextLevelButtons.SetActive(true);

        if (musicAudioSource != null)
            musicAudioSource.pitch = 0.5f;
    }

    public void targetHit(int scoreAmount, float timeAmount)
    {
        if (gameIsOver)
            return;

        score += scoreAmount;
        currentTime += timeAmount;

        if (mainScoreDisplay != null)
            mainScoreDisplay.text = score.ToString();

        if (mainTimerDisplay != null)
            mainTimerDisplay.text = currentTime.ToString("0.00");
    }

    public void RestartGame()
    {
        if (!string.IsNullOrEmpty(playAgainLevelToLoad))
            SceneManager.LoadScene(playAgainLevelToLoad);
    }

    public void NextLevel()
    {
        if (!string.IsNullOrEmpty(nextLevelToLoad))
            SceneManager.LoadScene(nextLevelToLoad);
    }
}
