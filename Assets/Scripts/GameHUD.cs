using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Data rincian skor untuk panel Level Selesai, Game Over, dan Tamat.
public struct ScoreBreakdownData
{
    public int playScore;
    public int coinsCollected;
    public int coinBonus;
    public int timeRemainingSeconds;
    public int timeBonus;
    public int livesRemaining;
    public int lifeBonus;
    public int totalScore;
    public int highScore;
    public bool isNewHighScore;
    public int earnedStars;
    public bool showBonuses;
}

// Mengontrol Canvas HUD modern: Nyawa hati, Timer 180 detik (Hurry Up!), Skor & High Score + Koin,
// World Map 3 Bintang, Pause Menu + Settings, Credits Panel, dan Kartu Skor.
public class GameHUD : MonoBehaviour
{
    [Header("HUD Nyawa (Heart Sprites)")]
    public Image[] heartImages;
    public Sprite heartFullSprite;
    public Sprite heartEmptySprite;

    [Header("HUD Timer (180 Detik + Hurry Up)")]
    public TMP_Text timerText;
    public RectTransform timerPillTransform;

    [Header("HUD Skor, High Score, Koin & Level")]
    public TMP_Text scoreText;
    public TMP_Text highScoreHudText;
    public TMP_Text coinText;
    public TMP_Text levelText;
    public TMP_Text levelSubtitleText;
    public RectTransform scoreBadgeTransform;

    [Header("World Map & Credits Panel")]
    public WorldMapPanel worldMapPanel;
    public CreditsPanel creditsPanel;

    [Header("Tombol & Panel Pause")]
    public Button pauseButton;
    public GameObject pauseRoot;
    public RectTransform pauseCard;
    public Button resumeButton;
    public Button restartLevelButton;
    public Button pauseSettingsButton;
    public Button pauseMenuButton;

    [Header("In-Game Settings Popup")]
    public GameObject settingsRoot;
    public Slider bgmSlider;
    public Slider sfxSlider;
    public TMP_Text bgmValueText;
    public TMP_Text sfxValueText;
    public Button testSfxButton;
    public Button closeSettingsButton;

    [Header("Overlay Kartu Skor (Level Selesai / Tamat / Game Over)")]
    public GameObject overlayRoot;
    public RectTransform overlayCard;
    public Image overlayAccentBar;
    public TMP_Text overlayTitleText;
    public TMP_Text overlaySubtitleText;

    [Header("Tampilan 3 Bintang pada Kartu")]
    public GameObject starsRow;
    public Image[] overlayStarImages;
    public Sprite starFullSprite;
    public Sprite starEmptySprite;

    [Header("Rincian Skor (Breakdown + Count-Up + High Score)")]
    public TMP_Text playScoreValueText;
    public TMP_Text coinBonusLabelText;
    public TMP_Text coinBonusValueText;
    public GameObject timeBonusRow;
    public TMP_Text timeBonusLabelText;
    public TMP_Text timeBonusValueText;
    public GameObject lifeBonusRow;
    public TMP_Text lifeBonusLabelText;
    public TMP_Text lifeBonusValueText;
    public TMP_Text totalScoreValueText;
    public TMP_Text highScoreValueText;
    public GameObject newBestBadge;

    [Header("Tombol Overlay")]
    public Button primaryButton;
    public TMP_Text primaryButtonText;
    public Button menuButton;
    public Button creditsButton;

    public bool IsSettingsOpen => settingsRoot != null && settingsRoot.activeSelf;

    private Coroutine scorePopRoutine;
    private Coroutine countUpRoutine;
    private Coroutine newBestPulseRoutine;
    private bool isHurryUpVisual;

    void Update()
    {
        // Kedipan merah & denyut halus saat waktu mepet (<= 30 detik)
        if (isHurryUpVisual && timerText != null)
        {
            float pulse = (Mathf.Sin(Time.unscaledTime * 8.5f) + 1f) * 0.5f;
            timerText.color = Color.Lerp(new Color(1f, 0.25f, 0.22f, 1f), new Color(1f, 0.85f, 0.35f, 1f), pulse);
            if (timerPillTransform != null)
            {
                float s = 1f + pulse * 0.05f;
                timerPillTransform.localScale = new Vector3(s, s, 1f);
            }
        }
    }

    public void RefreshAll(int score, int coins, int lives, int highScore, string levelName, string subtitle)
    {
        UpdateLives(lives, false);
        UpdateScoreAndCoins(score, coins, highScore, false);

        if (levelText != null) levelText.text = levelName;
        if (levelSubtitleText != null) levelSubtitleText.text = subtitle;
    }

    public void UpdateTimer(int secondsRemaining, bool hurryUp)
    {
        isHurryUpVisual = hurryUp && secondsRemaining > 0;
        if (timerText != null)
        {
            timerText.text = Mathf.Max(0, secondsRemaining).ToString("D3");
            if (!isHurryUpVisual)
            {
                timerText.color = Color.white;
                if (timerPillTransform != null) timerPillTransform.localScale = Vector3.one;
            }
        }
    }

    public void BindPauseActions(Action onPauseToggle, Action onResume, Action onRestartLevel, Action onMainMenu)
    {
        if (pauseButton != null)
        {
            pauseButton.onClick.RemoveAllListeners();
            pauseButton.onClick.AddListener(() => onPauseToggle?.Invoke());
        }

        if (resumeButton != null)
        {
            resumeButton.onClick.RemoveAllListeners();
            resumeButton.onClick.AddListener(() => { AudioManager.PlayUiClick(); onResume?.Invoke(); });
        }

        if (restartLevelButton != null)
        {
            restartLevelButton.onClick.RemoveAllListeners();
            restartLevelButton.onClick.AddListener(() => { AudioManager.PlayUiClick(); onRestartLevel?.Invoke(); });
        }

        if (pauseSettingsButton != null)
        {
            pauseSettingsButton.onClick.RemoveAllListeners();
            pauseSettingsButton.onClick.AddListener(OpenInGameSettings);
        }

        if (pauseMenuButton != null)
        {
            pauseMenuButton.onClick.RemoveAllListeners();
            pauseMenuButton.onClick.AddListener(() => { AudioManager.PlayUiClick(); onMainMenu?.Invoke(); });
        }

        if (testSfxButton != null)
        {
            testSfxButton.onClick.RemoveAllListeners();
            testSfxButton.onClick.AddListener(() => AudioManager.Play("coin"));
        }

        if (closeSettingsButton != null)
        {
            closeSettingsButton.onClick.RemoveAllListeners();
            closeSettingsButton.onClick.AddListener(CloseInGameSettings);
        }

        if (bgmSlider != null)
        {
            bgmSlider.onValueChanged.RemoveAllListeners();
            bgmSlider.onValueChanged.AddListener(val =>
            {
                AudioManager.SetBgmVolume(val);
                if (bgmValueText != null) bgmValueText.text = Mathf.RoundToInt(val * 100f) + "%";
            });
        }

        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.onValueChanged.AddListener(val =>
            {
                AudioManager.SetSfxVolume(val);
                if (sfxValueText != null) sfxValueText.text = Mathf.RoundToInt(val * 100f) + "%";
            });
        }

        if (creditsButton != null)
        {
            creditsButton.onClick.RemoveAllListeners();
            creditsButton.onClick.AddListener(() => creditsPanel?.Open());
        }
    }

    public void ShowPauseMenu()
    {
        if (settingsRoot != null) settingsRoot.SetActive(false);
        if (pauseRoot != null) pauseRoot.SetActive(true);
        if (pauseCard != null && gameObject.activeInHierarchy)
            StartCoroutine(PopInCard(pauseCard));
    }

    public void HidePauseMenu()
    {
        if (settingsRoot != null) settingsRoot.SetActive(false);
        if (pauseRoot != null) pauseRoot.SetActive(false);
    }

    public void OpenInGameSettings()
    {
        AudioManager.PlayUiClick();
        float bgm = AudioManager.GetBgmVolume();
        float sfx = AudioManager.GetSfxVolume();
        if (bgmSlider != null) bgmSlider.SetValueWithoutNotify(bgm);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(sfx);
        if (bgmValueText != null) bgmValueText.text = Mathf.RoundToInt(bgm * 100f) + "%";
        if (sfxValueText != null) sfxValueText.text = Mathf.RoundToInt(sfx * 100f) + "%";
        if (settingsRoot != null) settingsRoot.SetActive(true);
    }

    public void CloseInGameSettings()
    {
        AudioManager.PlayUiClick();
        if (settingsRoot != null) settingsRoot.SetActive(false);
    }

    public void UpdateLives(int lives, bool animate = false)
    {
        if (heartImages == null) return;
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] == null) continue;
            bool isFull = i < lives;
            heartImages[i].sprite = isFull ? heartFullSprite : heartEmptySprite;
            heartImages[i].color = isFull ? Color.white : new Color(0.7f, 0.7f, 0.75f, 0.85f);

            if (animate && (i == lives || i == lives - 1) && gameObject.activeInHierarchy)
                StartCoroutine(PulseTransform(heartImages[i].rectTransform, 1.3f, 0.22f));
        }
    }

    public void UpdateScoreAndCoins(int score, int coins, int highScore, bool animate = false)
    {
        if (scoreText != null) scoreText.text = score.ToString("D6");
        if (coinText != null) coinText.text = "x" + coins.ToString("D2");
        if (highScoreHudText != null)
        {
            int displayedHi = Mathf.Max(highScore, score);
            highScoreHudText.text = "HI " + displayedHi.ToString("D6");
            highScoreHudText.color = (score > highScore && score > 0)
                ? new Color(1f, 0.88f, 0.25f, 1f)
                : new Color(0.76f, 0.85f, 0.98f, 1f);
        }

        if (animate && scoreBadgeTransform != null && gameObject.activeInHierarchy)
        {
            if (scorePopRoutine != null) StopCoroutine(scorePopRoutine);
            scorePopRoutine = StartCoroutine(PulseTransform(scoreBadgeTransform, 1.08f, 0.16f));
        }
    }

    public void HideOverlay()
    {
        isHurryUpVisual = false;
        StopScoreAnimations();
        if (overlayRoot != null) overlayRoot.SetActive(false);
        if (worldMapPanel != null) worldMapPanel.Hide();
        if (creditsPanel != null) creditsPanel.Close();
    }

    public void ShowWorldMapProgression(int completedIndex, int nextIndex, string nextWorldLabel, Action onProceed)
    {
        isHurryUpVisual = false;
        StopScoreAnimations();
        HidePauseMenu();
        if (overlayRoot != null) overlayRoot.SetActive(false);

        if (worldMapPanel != null)
            worldMapPanel.ShowProgression(completedIndex, nextIndex, nextWorldLabel, onProceed);
        else
            onProceed?.Invoke();
    }

    public void ShowLevelClear(ScoreBreakdownData data, string currentWorldTitle, Action onContinueToMap, Action onMenu)
    {
        ShowScoreOverlay(
            "LEVEL SELESAI!",
            currentWorldTitle + " berhasil diselesaikan!",
            data,
            "LANJUTKAN",
            new Color(0.24f, 0.78f, 0.42f, 1f),
            new Color(1f, 0.85f, 0.25f, 1f),
            false,
            onContinueToMap,
            onMenu
        );
    }

    public void ShowVictory(ScoreBreakdownData data, Action onPlayAgain, Action onMenu)
    {
        ShowScoreOverlay(
            "SELAMAT! TAMAT!",
            "Semua 3 World & Mini-Boss berhasil ditaklukkan!",
            data,
            "MAIN LAGI",
            new Color(0.22f, 0.65f, 0.96f, 1f),
            new Color(1f, 0.85f, 0.25f, 1f),
            true,
            onPlayAgain,
            onMenu
        );
    }

    public void ShowGameOver(ScoreBreakdownData data, Action onPlayAgain, Action onMenu)
    {
        ShowScoreOverlay(
            "GAME OVER",
            "Nyawa habis! Siap mencoba lagi?",
            data,
            "MAIN LAGI",
            new Color(0.92f, 0.34f, 0.28f, 1f),
            new Color(0.96f, 0.36f, 0.32f, 1f),
            false,
            onPlayAgain,
            onMenu
        );
    }

    void ShowScoreOverlay(
        string title,
        string subtitle,
        ScoreBreakdownData data,
        string primaryLabel,
        Color primaryBtnColor,
        Color accentColor,
        bool showCreditsBtn,
        Action onPrimary,
        Action onMenu)
    {
        isHurryUpVisual = false;
        StopScoreAnimations();
        HidePauseMenu();
        if (worldMapPanel != null) worldMapPanel.Hide();

        if (overlayRoot != null) overlayRoot.SetActive(true);
        if (overlayTitleText != null)
        {
            overlayTitleText.text = title;
            overlayTitleText.color = accentColor;
        }
        if (overlaySubtitleText != null) overlaySubtitleText.text = subtitle;
        if (overlayAccentBar != null) overlayAccentBar.color = accentColor;

        // Tampilan 3 Bintang (kosong dulu, lalu menyala satu per satu saat animasi)
        if (starsRow != null) starsRow.SetActive(data.showBonuses);
        if (overlayStarImages != null)
        {
            for (int i = 0; i < overlayStarImages.Length; i++)
            {
                if (overlayStarImages[i] != null)
                    overlayStarImages[i].sprite = starEmptySprite;
            }
        }

        if (coinBonusLabelText != null)
        {
            coinBonusLabelText.text = data.showBonuses
                ? string.Format("Bonus Koin (x{0})", data.coinsCollected)
                : string.Format("Koin Terkumpul (x{0})", data.coinsCollected);
        }
        if (timeBonusRow != null) timeBonusRow.SetActive(data.showBonuses);
        if (timeBonusLabelText != null)
            timeBonusLabelText.text = string.Format("Bonus Waktu ({0} dtk)", data.timeRemainingSeconds);

        if (lifeBonusRow != null) lifeBonusRow.SetActive(data.showBonuses);
        if (lifeBonusLabelText != null)
            lifeBonusLabelText.text = string.Format("Bonus Sisa Nyawa (x{0})", data.livesRemaining);

        if (highScoreValueText != null) highScoreValueText.text = data.highScore.ToString("D6");
        if (newBestBadge != null) newBestBadge.SetActive(false);

        if (creditsButton != null) creditsButton.gameObject.SetActive(showCreditsBtn);

        if (primaryButton != null)
        {
            primaryButton.onClick.RemoveAllListeners();
            primaryButton.onClick.AddListener(() => { AudioManager.PlayUiClick(); onPrimary?.Invoke(); });
            Image btnImg = primaryButton.GetComponent<Image>();
            if (btnImg != null) btnImg.color = primaryBtnColor;
        }
        if (primaryButtonText != null) primaryButtonText.text = primaryLabel;

        if (menuButton != null)
        {
            menuButton.onClick.RemoveAllListeners();
            menuButton.onClick.AddListener(() => { AudioManager.PlayUiClick(); onMenu?.Invoke(); });
        }

        if (overlayCard != null && gameObject.activeInHierarchy)
            StartCoroutine(PopInCard(overlayCard));

        if (gameObject.activeInHierarchy)
            countUpRoutine = StartCoroutine(CountUpScoreRoutine(data));
    }

    void StopScoreAnimations()
    {
        if (countUpRoutine != null) { StopCoroutine(countUpRoutine); countUpRoutine = null; }
        if (newBestPulseRoutine != null) { StopCoroutine(newBestPulseRoutine); newBestPulseRoutine = null; }
    }

    IEnumerator CountUpScoreRoutine(ScoreBreakdownData data)
    {
        if (playScoreValueText != null) playScoreValueText.text = "000000";
        if (coinBonusValueText != null) coinBonusValueText.text = data.showBonuses ? "+0" : "x0";
        if (timeBonusValueText != null) timeBonusValueText.text = "+0";
        if (lifeBonusValueText != null) lifeBonusValueText.text = "+0";
        if (totalScoreValueText != null) totalScoreValueText.text = "000000";

        yield return new WaitForSecondsRealtime(0.16f);

        float duration = 0.85f;
        float elapsed = 0f;
        float nextTickSound = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(elapsed / duration);
            float ease = 1f - Mathf.Pow(1f - p, 3f);

            if (playScoreValueText != null) playScoreValueText.text = Mathf.RoundToInt(data.playScore * ease).ToString("D6");
            if (coinBonusValueText != null)
                coinBonusValueText.text = data.showBonuses ? ("+" + Mathf.RoundToInt(data.coinBonus * ease)) : ("x" + data.coinsCollected);
            if (timeBonusValueText != null) timeBonusValueText.text = "+" + Mathf.RoundToInt(data.timeBonus * ease);
            if (lifeBonusValueText != null) lifeBonusValueText.text = "+" + Mathf.RoundToInt(data.lifeBonus * ease);
            if (totalScoreValueText != null) totalScoreValueText.text = Mathf.RoundToInt(data.totalScore * ease).ToString("D6");

            if (elapsed >= nextTickSound && data.totalScore > 0)
            {
                AudioManager.Play("score_tick", 0.55f);
                nextTickSound = elapsed + 0.075f;
            }
            yield return null;
        }

        if (playScoreValueText != null) playScoreValueText.text = data.playScore.ToString("D6");
        if (coinBonusValueText != null) coinBonusValueText.text = data.showBonuses ? ("+" + data.coinBonus) : ("x" + data.coinsCollected);
        if (timeBonusValueText != null) timeBonusValueText.text = "+" + data.timeBonus;
        if (lifeBonusValueText != null) lifeBonusValueText.text = "+" + data.lifeBonus;
        if (totalScoreValueText != null)
        {
            totalScoreValueText.text = data.totalScore.ToString("D6");
            StartCoroutine(PulseTransform(totalScoreValueText.rectTransform, 1.14f, 0.24f));
        }
        if (highScoreValueText != null) highScoreValueText.text = data.highScore.ToString("D6");

        // Nyalakan 3 Bintang satu per satu!
        if (data.showBonuses && overlayStarImages != null)
        {
            for (int i = 0; i < overlayStarImages.Length && i < data.earnedStars; i++)
            {
                yield return new WaitForSecondsRealtime(0.18f);
                if (overlayStarImages[i] != null)
                {
                    overlayStarImages[i].sprite = starFullSprite;
                    StartCoroutine(PulseTransform(overlayStarImages[i].rectTransform, 1.38f, 0.26f));
                    AudioManager.Play("coin", 0.78f);
                }
            }
        }

        if (data.isNewHighScore && newBestBadge != null)
        {
            newBestBadge.SetActive(true);
            AudioManager.Play("checkpoint", 0.85f);
            newBestPulseRoutine = StartCoroutine(LoopBadgePulse(newBestBadge.GetComponent<RectTransform>()));
        }

        countUpRoutine = null;
    }

    IEnumerator LoopBadgePulse(RectTransform rt)
    {
        if (rt == null) yield break;
        while (rt != null && rt.gameObject.activeInHierarchy)
        {
            float s = 1f + Mathf.Sin(Time.unscaledTime * 5.2f) * 0.08f;
            rt.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
    }

    IEnumerator PopInCard(RectTransform card)
    {
        float duration = 0.20f;
        float t = 0f;
        card.localScale = Vector3.one * 0.85f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / duration);
            float ease = 1f - Mathf.Pow(1f - p, 3f);
            card.localScale = Vector3.LerpUnclamped(Vector3.one * 0.85f, Vector3.one, ease);
            yield return null;
        }
        card.localScale = Vector3.one;
    }

    IEnumerator PulseTransform(RectTransform target, float peakScale, float duration)
    {
        Vector3 baseScale = Vector3.one;
        Vector3 peak = Vector3.one * peakScale;
        float half = duration * 0.5f;
        float t = 0f;
        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            target.localScale = Vector3.Lerp(baseScale, peak, Mathf.Clamp01(t / half));
            yield return null;
        }
        t = 0f;
        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            target.localScale = Vector3.Lerp(peak, baseScale, Mathf.Clamp01(t / half));
            yield return null;
        }
        target.localScale = baseScale;
    }
}
