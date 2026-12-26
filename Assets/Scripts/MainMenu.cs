using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("High Score Display")]
    public TMP_Text highScoreText;

    [Header("Level Select Popup")]
    public GameObject levelSelectPanel;
    public Image[] levelSelectStarImages; // 9 elemen: 0-2 = L1, 3-5 = L2, 6-8 = L3
    public Sprite starFullSprite;
    public Sprite starEmptySprite;

    [Header("Settings Popup")]
    public GameObject settingsPanel;
    public Slider bgmSlider;
    public Slider sfxSlider;
    public TMP_Text bgmValueText;
    public TMP_Text sfxValueText;

    [Header("Credits Panel")]
    public CreditsPanel creditsPanel;

    void Start()
    {
        Time.timeScale = 1f;
        AudioManager.PlayMenuAudio(true);

        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);

        if (highScoreText != null)
        {
            highScoreText.text = "HIGH SCORE  " + GameManager.GetHighScore().ToString("D6");
        }

        RefreshLevelSelectStars();

        float bgm = AudioManager.GetBgmVolume();
        float sfx = AudioManager.GetSfxVolume();

        if (bgmSlider != null)
        {
            bgmSlider.SetValueWithoutNotify(bgm);
            bgmSlider.onValueChanged.RemoveAllListeners();
            bgmSlider.onValueChanged.AddListener(OnBgmVolumeChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfx);
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
        }

        UpdateVolumeLabels(bgm, sfx);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsPanel != null && settingsPanel.activeSelf) CloseSettings();
            else if (levelSelectPanel != null && levelSelectPanel.activeSelf) CloseLevelSelect();
            else if (creditsPanel != null && creditsPanel.IsOpen) creditsPanel.Close();
        }
    }

    public void PlayGame()
    {
        StartLevel("MainScene", "bgm_day");
    }

    public void PlayLevel1()
    {
        StartLevel("MainScene", "bgm_day");
    }

    public void PlayLevel2()
    {
        StartLevel("Level2", "bgm_sunset");
    }

    public void PlayLevel3()
    {
        StartLevel("Level3", "bgm_night");
    }

    void StartLevel(string sceneName, string bgmTrack)
    {
        AudioManager.PlayUiClick();
        GameManager.ResetProgress();
        AudioManager.SetMusicPitch(1f);
        AudioManager.TransitionToTrack(bgmTrack, 0.55f);
        SceneManager.LoadScene(sceneName);
    }

    public void OpenLevelSelect()
    {
        AudioManager.PlayUiClick();
        RefreshLevelSelectStars();
        if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
    }

    public void CloseLevelSelect()
    {
        AudioManager.PlayUiClick();
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
    }

    void RefreshLevelSelectStars()
    {
        if (levelSelectStarImages == null || levelSelectStarImages.Length < 9) return;
        for (int lvl = 0; lvl < 3; lvl++)
        {
            int stars = GameManager.GetLevelStars(lvl);
            for (int s = 0; s < 3; s++)
            {
                Image img = levelSelectStarImages[lvl * 3 + s];
                if (img != null) img.sprite = (s < stars) ? starFullSprite : starEmptySprite;
            }
        }
    }

    public void OpenSettings()
    {
        AudioManager.PlayUiClick();
        if (settingsPanel == null) return;

        float bgm = AudioManager.GetBgmVolume();
        float sfx = AudioManager.GetSfxVolume();
        if (bgmSlider != null) bgmSlider.SetValueWithoutNotify(bgm);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(sfx);
        UpdateVolumeLabels(bgm, sfx);

        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        AudioManager.PlayUiClick();
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void OpenCredits()
    {
        creditsPanel?.Open();
    }

    public void OnBgmVolumeChanged(float value)
    {
        AudioManager.SetBgmVolume(value);
        if (bgmValueText != null) bgmValueText.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    public void OnSfxVolumeChanged(float value)
    {
        AudioManager.SetSfxVolume(value);
        if (sfxValueText != null) sfxValueText.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    public void TestSfxSound()
    {
        AudioManager.Play("coin");
    }

    public void QuitGame()
    {
        AudioManager.PlayUiClick();
        Debug.Log("Keluar dari Game");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void UpdateVolumeLabels(float bgm, float sfx)
    {
        if (bgmValueText != null) bgmValueText.text = Mathf.RoundToInt(bgm * 100f) + "%";
        if (sfxValueText != null) sfxValueText.text = Mathf.RoundToInt(sfx * 100f) + "%";
    }
}
