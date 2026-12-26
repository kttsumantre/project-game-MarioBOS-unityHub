using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Singleton audio otomatis (BeforeSceneLoad).
// Main Menu memutar "menu_bgm.wav" (looping) + "audioKetut.mp3" sebagai intro pembuka dengan auto-ducking BGM.
// Saat masuk gameplay (Level 1-3), BGM berpindah halus (crossfade) ke "bgm.wav".
public class AudioManager : MonoBehaviour
{
    private const string BgmPrefKey = "MarioBOS_BGMVolume";
    private const string SfxPrefKey = "MarioBOS_SFXVolume";

    static AudioManager instance;

    AudioSource sfxSource;
    AudioSource bgmSource;
    AudioSource introSource;

    string currentMusicName = "";
    float fadeMultiplier = 1f;
    float duckMultiplier = 1f;
    Coroutine transitionRoutine;
    Coroutine introFadeRoutine;

    readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

    [Range(0f, 1f)] public float sfxVolume = 0.8f;
    [Range(0f, 1f)] public float bgmVolume = 0.35f;

    [Header("Balancing Main Menu")]
    [Range(0f, 1f)] public float menuIntroRelativeVolume = 0.72f;
    [Range(0.1f, 1f)] public float bgmDuckDuringIntro = 0.42f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void AutoCreate()
    {
        if (instance != null) return;
        GameObject go = new GameObject("AudioManager");
        go.AddComponent<AudioManager>();
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        bgmVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(BgmPrefKey, bgmVolume));
        sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxPrefKey, sfxVolume));

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.playOnAwake = false;
        bgmSource.loop = true;
        bgmSource.volume = bgmVolume;

        introSource = gameObject.AddComponent<AudioSource>();
        introSource.playOnAwake = false;
        introSource.loop = false;
        introSource.volume = sfxVolume * menuIntroRelativeVolume;
    }

    void Update()
    {
        // Auto-ducking halus saat audioKetut.mp3 sedang diputar di Main Menu
        float targetDuck = (introSource != null && introSource.isPlaying) ? bgmDuckDuringIntro : 1f;
        duckMultiplier = Mathf.MoveTowards(duckMultiplier, targetDuck, Time.unscaledDeltaTime * 2.2f);
        ApplyBgmVolume();
    }

    void ApplyBgmVolume()
    {
        if (bgmSource != null)
        {
            bgmSource.volume = bgmVolume * fadeMultiplier * duckMultiplier;
        }
    }

    AudioClip Load(string clipName)
    {
        if (cache.TryGetValue(clipName, out AudioClip clip)) return clip;
        clip = Resources.Load<AudioClip>("Audio/" + clipName);
        if (clip == null)
        {
            Debug.LogWarning("AudioManager: suara '" + clipName + "' tidak ditemukan di Assets/Resources/Audio/");
        }
        cache[clipName] = clip;
        return clip;
    }

    // Putar efek suara (jump, coin, bump, brick_break, stomp, die, level_complete, powerup, powerdown, checkpoint, map_step, score_tick)
    public static void Play(string clipName, float volume = 1f)
    {
        if (instance == null) return;
        AudioClip clip = instance.Load(clipName);
        if (clip != null)
        {
            instance.sfxSource.PlayOneShot(clip, instance.sfxVolume * Mathf.Clamp01(volume));
        }
    }

    public static void PlayUiClick()
    {
        Play("bump", 0.45f);
    }

    // Main Menu: putar BGM ceria (menu_bgm.wav) + intro audioKetut.mp3 sekali secara seimbang (BGM otomatis mengecil sementara)
    public static void PlayMenuAudio(bool playIntro = true)
    {
        if (instance == null) return;
        SetMusicPitch(1f);
        instance.StartTrackTransition("menu_bgm", 0.35f);

        if (playIntro)
        {
            AudioClip introClip = instance.Load("audioKetut");
            if (introClip != null)
            {
                if (instance.introFadeRoutine != null) instance.StopCoroutine(instance.introFadeRoutine);
                instance.introSource.Stop();
                instance.introSource.clip = introClip;
                instance.introSource.volume = Mathf.Clamp01(instance.sfxVolume * instance.menuIntroRelativeVolume);
                instance.introSource.Play();
            }
        }
    }

    // Kompatibilitas lama
    public static void PlayMenuMusic()
    {
        PlayMenuAudio(true);
    }

    // Transisi halus ke track BGM tertentu (bgm_day, bgm_sunset, bgm_night, bgm_boss, menu_bgm)
    public static void TransitionToTrack(string trackName, float fadeDuration = 0.45f)
    {
        if (instance == null) return;
        instance.FadeOutIntro(0.20f);
        instance.StartTrackTransition(trackName, fadeDuration);
    }

    public static void TransitionToBossMusic(float fadeDuration = 0.45f)
    {
        TransitionToTrack("bgm_boss", fadeDuration);
    }

    // Atur tempo/pitch BGM aktif (misal 1.18 saat Hurry Up <= 30 detik, kembali 1.0 saat level baru/restart)
    public static void SetMusicPitch(float pitch)
    {
        if (instance == null || instance.bgmSource == null) return;
        instance.bgmSource.pitch = Mathf.Clamp(pitch, 0.5f, 1.6f);
    }

    // Transisi halus (fade-out intro + crossfade BGM) saat klik PLAY menuju Level 1
    public static void TransitionToGameMusic(float fadeDuration = 0.50f)
    {
        SetMusicPitch(1f);
        TransitionToTrack("bgm_day", fadeDuration);
    }

    // Musik gameplay default
    public static void PlayGameMusic()
    {
        SetMusicPitch(1f);
        TransitionToTrack("bgm_day", 0.25f);
    }

    public static void PlayMusic()
    {
        PlayGameMusic();
    }

    public static void StopMusic()
    {
        if (instance == null) return;
        if (instance.transitionRoutine != null)
        {
            instance.StopCoroutine(instance.transitionRoutine);
            instance.transitionRoutine = null;
        }
        instance.bgmSource.Stop();
        instance.bgmSource.pitch = 1f;
        instance.currentMusicName = "";
        instance.fadeMultiplier = 1f;
    }

    void StartTrackTransition(string trackName, float duration)
    {
        if (currentMusicName == trackName && bgmSource.isPlaying)
        {
            fadeMultiplier = 1f;
            ApplyBgmVolume();
            return;
        }

        if (transitionRoutine != null) StopCoroutine(transitionRoutine);
        transitionRoutine = StartCoroutine(CrossfadeRoutine(trackName, duration));
    }

    IEnumerator CrossfadeRoutine(string trackName, float duration)
    {
        AudioClip nextClip = Load(trackName);
        if (nextClip == null) yield break;

        float half = Mathf.Max(0.05f, duration * 0.5f);

        // Fade out track sebelumnya jika sedang berputar
        if (bgmSource.isPlaying && !string.IsNullOrEmpty(currentMusicName))
        {
            float startFade = fadeMultiplier;
            float t = 0f;
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                fadeMultiplier = Mathf.Lerp(startFade, 0f, Mathf.Clamp01(t / half));
                ApplyBgmVolume();
                yield return null;
            }
            bgmSource.Stop();
        }

        currentMusicName = trackName;
        bgmSource.clip = nextClip;
        bgmSource.loop = true;
        fadeMultiplier = 0f;
        ApplyBgmVolume();
        bgmSource.Play();

        // Fade in track baru
        float tIn = 0f;
        while (tIn < half)
        {
            tIn += Time.unscaledDeltaTime;
            fadeMultiplier = Mathf.Lerp(0f, 1f, Mathf.Clamp01(tIn / half));
            ApplyBgmVolume();
            yield return null;
        }

        fadeMultiplier = 1f;
        ApplyBgmVolume();
        transitionRoutine = null;
    }

    void FadeOutIntro(float duration)
    {
        if (introSource == null || !introSource.isPlaying) return;
        if (introFadeRoutine != null) StopCoroutine(introFadeRoutine);
        introFadeRoutine = StartCoroutine(FadeOutIntroRoutine(duration));
    }

    IEnumerator FadeOutIntroRoutine(float duration)
    {
        float startVol = introSource.volume;
        float t = 0f;
        while (t < duration && introSource.isPlaying)
        {
            t += Time.unscaledDeltaTime;
            introSource.volume = Mathf.Lerp(startVol, 0f, Mathf.Clamp01(t / duration));
            yield return null;
        }
        introSource.Stop();
        introSource.volume = sfxVolume * menuIntroRelativeVolume;
        introFadeRoutine = null;
    }

    public static float GetBgmVolume()
    {
        if (instance != null) return instance.bgmVolume;
        return Mathf.Clamp01(PlayerPrefs.GetFloat(BgmPrefKey, 0.35f));
    }

    public static float GetSfxVolume()
    {
        if (instance != null) return instance.sfxVolume;
        return Mathf.Clamp01(PlayerPrefs.GetFloat(SfxPrefKey, 0.8f));
    }

    public static void SetBgmVolume(float value)
    {
        float clamped = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(BgmPrefKey, clamped);
        PlayerPrefs.Save();
        if (instance != null)
        {
            instance.bgmVolume = clamped;
            instance.ApplyBgmVolume();
        }
    }

    public static void SetSfxVolume(float value)
    {
        float clamped = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxPrefKey, clamped);
        PlayerPrefs.Save();
        if (instance != null)
        {
            instance.sfxVolume = clamped;
            if (instance.introSource != null && instance.introSource.isPlaying)
            {
                instance.introSource.volume = clamped * instance.menuIntroRelativeVolume;
            }
        }
    }
}
