using Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

// Mengatur progres game: Skor, Koin, Nyawa, Super Mario, High Score, 3 Bintang per Level, Timer 180 detik (Hurry Up!),
// Checkpoint, Pause Menu, BGM per level, dan transisi World Map 3 level.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public const int MaxLives = 3;
    private const string HighScorePrefKey = "MarioBOS_HighScore";
    private const string StarsPrefPrefix = "MarioBOS_Stars_L";

    static int savedLives = -1;
    static int savedScore = 0;
    static int savedCoins = 0;
    static bool savedIsSuper = false;

    static bool hasActiveCheckpoint = false;
    static string activeCheckpointScene = "";
    static string activeCheckpointId = "";
    static Vector3 activeCheckpointPos = Vector3.zero;

    static string trackedLevelScene = "";
    static bool diedInTrackedLevel = false;
    static int coinsEarnedInTrackedLevel = 0;

    [Header("Konfigurasi Level")]
    public int levelIndex = 0; // 0 = World 1-1, 1 = World 1-2, 2 = World 1-3
    public string levelDisplayName = "WORLD 1-1";
    public string levelThemeSubtitle = "PADANG RUMPUT";
    public string levelBgmTrack = "bgm_day";
    public string nextSceneName = "Level2";
    public float levelTimeLimit = 180f;

    [Header("Target 3 Bintang")]
    public int coinStarTarget = 4;     // >= ~75% koin level -> Bintang 2
    public int scoreStarTarget = 2500; // tanpa mati di level ATAU >= target skor -> Bintang 3

    [Header("Referensi HUD")]
    public GameHUD hud;

    [Header("Status Runtime")]
    public int score;
    public int coins;
    public int lives = MaxLives;
    public float timeRemaining;

    private bool levelEnded;
    private bool isDead;
    private bool isPaused;
    private bool hurryUpTriggered;
    private int lastDisplayedSecond = -1;
    private ScoreBreakdownData lastBreakdown;

    public static int GetHighScore()
    {
        return PlayerPrefs.GetInt(HighScorePrefKey, 0);
    }

    public static bool TrySaveHighScore(int candidateScore, out int updatedHighScore)
    {
        int prev = GetHighScore();
        if (candidateScore > prev && candidateScore > 0)
        {
            PlayerPrefs.SetInt(HighScorePrefKey, candidateScore);
            PlayerPrefs.Save();
            updatedHighScore = candidateScore;
            return true;
        }
        updatedHighScore = prev;
        return false;
    }

    public static int GetLevelStars(int idx)
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(StarsPrefPrefix + idx, 0), 0, 3);
    }

    public static void SaveLevelStars(int idx, int earnedStars)
    {
        int best = Mathf.Max(GetLevelStars(idx), Mathf.Clamp(earnedStars, 0, 3));
        PlayerPrefs.SetInt(StarsPrefPrefix + idx, best);
        PlayerPrefs.Save();
    }

    public static void ResetProgress()
    {
        savedLives = MaxLives;
        savedScore = 0;
        savedCoins = 0;
        savedIsSuper = false;
        trackedLevelScene = "";
        diedInTrackedLevel = false;
        coinsEarnedInTrackedLevel = 0;
        ClearCheckpoint();
    }

    public static void ClearCheckpoint()
    {
        hasActiveCheckpoint = false;
        activeCheckpointScene = "";
        activeCheckpointId = "";
        activeCheckpointPos = Vector3.zero;
    }

    public static bool IsPlayerSuperSaved() => savedIsSuper;
    public static void SetPlayerSuperSaved(bool isSuper) => savedIsSuper = isSuper;

    public static bool IsCheckpointActive(string checkpointId)
    {
        return hasActiveCheckpoint &&
               activeCheckpointScene == SceneManager.GetActiveScene().name &&
               activeCheckpointId == checkpointId;
    }

    void Awake()
    {
        Instance = this;

        if (savedLives < 0)
        {
            savedLives = Mathf.Clamp(lives, 1, MaxLives);
        }

        lives = savedLives;
        score = savedScore;
        coins = savedCoins;
        timeRemaining = levelTimeLimit;

        string currentScene = SceneManager.GetActiveScene().name;
        if (trackedLevelScene != currentScene)
        {
            trackedLevelScene = currentScene;
            diedInTrackedLevel = false;
            coinsEarnedInTrackedLevel = 0;
        }
    }

    void Start()
    {
        Time.timeScale = 1f;
        isPaused = false;
        hurryUpTriggered = false;

        // Pastikan pitch BGM normal & putar musik khas level ini
        AudioManager.SetMusicPitch(1f);
        string bgmTrack = string.IsNullOrEmpty(levelBgmTrack) ? "bgm_day" : levelBgmTrack;
        AudioManager.TransitionToTrack(bgmTrack, 0.45f);

        // Respawn di Checkpoint jika sudah diaktifkan di level ini
        string currentScene = SceneManager.GetActiveScene().name;
        if (hasActiveCheckpoint && activeCheckpointScene == currentScene)
        {
            PlayerController pc = FindObjectOfType<PlayerController>();
            if (pc != null)
            {
                Vector3 delta = activeCheckpointPos - pc.transform.position;
                pc.transform.position = activeCheckpointPos;
                CinemachineVirtualCamera vcam = FindObjectOfType<CinemachineVirtualCamera>();
                if (vcam != null)
                {
                    vcam.OnTargetObjectWarped(pc.transform, delta);
                }
            }
        }
        else if (hasActiveCheckpoint && activeCheckpointScene != currentScene)
        {
            ClearCheckpoint();
        }

        if (hud == null) hud = FindObjectOfType<GameHUD>();

        if (hud != null)
        {
            hud.HideOverlay();
            hud.HidePauseMenu();
            hud.RefreshAll(score, coins, lives, GetHighScore(), levelDisplayName, levelThemeSubtitle);
            hud.UpdateTimer(Mathf.CeilToInt(timeRemaining), false);
            hud.BindPauseActions(TogglePause, ResumeGame, RestartCurrentLevelFromPause, ReturnToMainMenu);
        }
    }

    void Update()
    {
        if (levelEnded || isDead) return;

        // Input Pause (Esc / P)
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused && hud != null && hud.IsSettingsOpen)
            {
                hud.CloseInGameSettings();
            }
            else
            {
                TogglePause();
            }
        }

        if (isPaused) return;

        // Hitung mundur Timer Level (180 detik)
        if (timeRemaining > 0f)
        {
            timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
            int sec = Mathf.CeilToInt(timeRemaining);

            if (!hurryUpTriggered && sec <= 30 && sec > 0)
            {
                hurryUpTriggered = true;
                AudioManager.Play("hurry_up", 0.9f);
                AudioManager.SetMusicPitch(1.18f);
            }

            if (sec != lastDisplayedSecond)
            {
                lastDisplayedSecond = sec;
                hud?.UpdateTimer(sec, hurryUpTriggered);
            }

            if (timeRemaining <= 0f)
            {
                PlayerController pc = FindObjectOfType<PlayerController>();
                PlayerDied(pc != null ? pc.gameObject : null);
            }
        }
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        AudioManager.SetMusicPitch(1f);
    }

    public void TogglePause()
    {
        if (levelEnded || isDead) return;
        if (isPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame()
    {
        if (levelEnded || isDead || isPaused) return;
        isPaused = true;
        Time.timeScale = 0f;
        AudioManager.PlayUiClick();
        hud?.ShowPauseMenu();
    }

    public void ResumeGame()
    {
        if (!isPaused) return;
        isPaused = false;
        Time.timeScale = 1f;
        hud?.HidePauseMenu();
    }

    public void RestartCurrentLevelFromPause()
    {
        CancelInvoke();
        isPaused = false;
        Time.timeScale = 1f;
        AudioManager.SetMusicPitch(1f);
        ClearCheckpoint();
        savedIsSuper = false;
        diedInTrackedLevel = false;
        coinsEarnedInTrackedLevel = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ActivateCheckpoint(string checkpointId, Vector3 respawnPos)
    {
        hasActiveCheckpoint = true;
        activeCheckpointScene = SceneManager.GetActiveScene().name;
        activeCheckpointId = checkpointId;
        activeCheckpointPos = respawnPos;
    }

    public bool AddLife(int amount = 1)
    {
        if (lives >= MaxLives) return false;
        lives = Mathf.Min(MaxLives, lives + amount);
        savedLives = lives;
        hud?.UpdateLives(lives, true);
        return true;
    }

    public void AddScore(int amount)
    {
        if (levelEnded || isDead) return;
        score += amount;
        savedScore = score;
        hud?.UpdateScoreAndCoins(score, coins, GetHighScore(), true);
    }

    public void AddCoin(int amount = 1, int scorePerCoin = 200)
    {
        if (levelEnded || isDead) return;
        coins += amount;
        coinsEarnedInTrackedLevel += amount;
        score += amount * scorePerCoin;
        savedCoins = coins;
        savedScore = score;
        hud?.UpdateScoreAndCoins(score, coins, GetHighScore(), true);
    }

    public void PlayerDied(GameObject player = null)
    {
        if (levelEnded || isDead) return;

        if (isPaused) ResumeGame();
        isDead = true;
        diedInTrackedLevel = true;
        savedIsSuper = false;
        lives = Mathf.Max(0, lives - 1);
        savedLives = lives;

        hud?.UpdateLives(lives, true);

        AudioManager.SetMusicPitch(1f);
        AudioManager.StopMusic();
        AudioManager.Play("die");
        CinemachineScreenShake.Shake(0.24f, 0.22f);

        if (player != null)
        {
            foreach (MonoBehaviour script in player.GetComponents<MonoBehaviour>())
                script.enabled = false;
            foreach (Collider2D col in player.GetComponents<Collider2D>())
                col.enabled = false;

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.velocity = new Vector2(0f, 8f);
        }

        if (lives > 0)
        {
            Invoke(nameof(ReloadCurrentLevel), 1.5f);
        }
        else
        {
            ClearCheckpoint();
            Invoke(nameof(ShowGameOverPanel), 1.2f);
        }
    }

    public void LevelComplete(GameObject player = null)
    {
        if (levelEnded || isDead) return;

        if (isPaused) ResumeGame();
        levelEnded = true;
        ClearCheckpoint();

        AudioManager.SetMusicPitch(1f);
        AudioManager.StopMusic();
        AudioManager.Play("level_complete");

        if (player != null)
        {
            foreach (MonoBehaviour script in player.GetComponents<MonoBehaviour>())
                script.enabled = false;

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.gravityScale = 0f;
            }
        }

        // Hitung rincian skor + Bonus Koin + Bonus Sisa Waktu + Bonus Sisa Nyawa
        int playScore = score;
        int coinBonus = coins * 50;
        int secLeft = Mathf.CeilToInt(timeRemaining);
        int timeBonus = secLeft * 10;
        int lifeBonus = lives * 500;
        int finalTotal = playScore + coinBonus + timeBonus + lifeBonus;

        score = finalTotal;
        savedScore = finalTotal;
        savedCoins = coins;
        savedLives = lives;

        // Evaluasi 3 Bintang per Level:
        // Bintang 1: Selesai level | Bintang 2: Koin >= coinStarTarget | Bintang 3: Tanpa mati di level ATAU skor >= scoreStarTarget
        int earnedStars = 1;
        if (coinsEarnedInTrackedLevel >= coinStarTarget) earnedStars++;
        if (!diedInTrackedLevel || finalTotal >= scoreStarTarget) earnedStars++;
        SaveLevelStars(levelIndex, earnedStars);

        int updatedHigh;
        bool isNewBest = TrySaveHighScore(finalTotal, out updatedHigh);

        lastBreakdown = new ScoreBreakdownData
        {
            playScore = playScore,
            coinsCollected = coins,
            coinBonus = coinBonus,
            timeRemainingSeconds = secLeft,
            timeBonus = timeBonus,
            livesRemaining = lives,
            lifeBonus = lifeBonus,
            totalScore = finalTotal,
            highScore = updatedHigh,
            isNewHighScore = isNewBest,
            earnedStars = earnedStars,
            showBonuses = true
        };

        hud?.UpdateScoreAndCoins(score, coins, updatedHigh, false);

        if (hud != null)
        {
            hud.ShowLevelClear(lastBreakdown, levelDisplayName, OpenWorldMapAfterClear, ReturnToMainMenu);
        }
        else
        {
            if (!string.IsNullOrEmpty(nextSceneName)) Invoke(nameof(GoToNextLevel), 2.5f);
            else Invoke(nameof(ReturnToMainMenu), 3f);
        }
    }

    void OpenWorldMapAfterClear()
    {
        bool hasNextLevel = !string.IsNullOrEmpty(nextSceneName);
        int nextIdx = hasNextLevel ? (levelIndex + 1) : -1;
        string nextLabel = hasNextLevel ? GetFriendlyNextLevelName(nextSceneName) : "";

        if (hud != null)
        {
            if (hasNextLevel)
                hud.ShowWorldMapProgression(levelIndex, nextIdx, nextLabel, GoToNextLevel);
            else
                hud.ShowWorldMapProgression(levelIndex, -1, "", ShowFinalVictoryOverlay);
        }
        else
        {
            if (hasNextLevel) GoToNextLevel();
            else ReturnToMainMenu();
        }
    }

    void ShowFinalVictoryOverlay()
    {
        if (hud != null)
            hud.ShowVictory(lastBreakdown, RestartFromBeginning, ReturnToMainMenu);
        else
            ReturnToMainMenu();
    }

    void ShowGameOverPanel()
    {
        int updatedHigh;
        bool isNewBest = TrySaveHighScore(score, out updatedHigh);

        ScoreBreakdownData overData = new ScoreBreakdownData
        {
            playScore = score,
            coinsCollected = coins,
            coinBonus = 0,
            timeRemainingSeconds = Mathf.CeilToInt(timeRemaining),
            timeBonus = 0,
            livesRemaining = 0,
            lifeBonus = 0,
            totalScore = score,
            highScore = updatedHigh,
            isNewHighScore = isNewBest,
            earnedStars = 0,
            showBonuses = false
        };

        if (hud != null)
            hud.ShowGameOver(overData, RestartFromBeginning, ReturnToMainMenu);
        else
            RestartFromBeginning();
    }

    void ReloadCurrentLevel()
    {
        Time.timeScale = 1f;
        AudioManager.SetMusicPitch(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToNextLevel()
    {
        CancelInvoke();
        Time.timeScale = 1f;
        AudioManager.SetMusicPitch(1f);
        ClearCheckpoint();
        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
        else
            ReturnToMainMenu();
    }

    public void RestartFromBeginning()
    {
        CancelInvoke();
        Time.timeScale = 1f;
        AudioManager.SetMusicPitch(1f);
        ResetProgress();
        SceneManager.LoadScene("MainScene");
    }

    public void ReturnToMainMenu()
    {
        CancelInvoke();
        Time.timeScale = 1f;
        AudioManager.SetMusicPitch(1f);
        ResetProgress();
        AudioManager.StopMusic();
        SceneManager.LoadScene("MainMenu");
    }

    static string GetFriendlyNextLevelName(string sceneName)
    {
        if (sceneName == "Level2") return "World 1-2 (Senja Berkilau)";
        if (sceneName == "Level3") return "World 1-3 (Malam Kastil)";
        return sceneName;
    }
}
