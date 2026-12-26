using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Panel Peta Urutan Level (World Map 1-1 -> 1-2 -> 1-3) dengan animasi Player & tampilan 3 Bintang per node level.
public class WorldMapPanel : MonoBehaviour
{
    [Header("Root & Teks")]
    public GameObject mapRoot;
    public RectTransform mapCard;
    public TMP_Text titleText;
    public TMP_Text subtitleText;
    public TMP_Text countdownText;

    [Header("Node Level (0 = 1-1, 1 = 1-2, 2 = 1-3)")]
    public RectTransform[] nodeTransforms;
    public Image[] nodeBackgrounds;
    public GameObject[] nodeCheckmarks;

    [Header("Bintang per Level (9 elemen: 0-2 = L1, 3-5 = L2, 6-8 = L3)")]
    public Image[] nodeStarImages;
    public Sprite starFullSprite;
    public Sprite starEmptySprite;

    [Header("Titik Jalur (Path Dots)")]
    public Image[] pathDots1To2;
    public Image[] pathDots2To3;

    [Header("Karakter Player di Peta")]
    public RectTransform playerMarker;
    public Vector2 playerMarkerOffset = new Vector2(0f, 66f);

    [Header("Tombol Lanjut / Mulai")]
    public Button startButton;
    public TMP_Text startButtonText;

    [Header("Pengaturan Animasi")]
    public float walkDuration = 1.25f;
    public float hopHeight = 28f;
    public int hopCount = 4;
    public float autoProceedDelay = 2.0f;

    private Coroutine sequenceRoutine;
    private Action cachedProceedAction;

    private static readonly Color NodeLockedColor = new Color(0.38f, 0.43f, 0.56f, 1f);
    private static readonly Color NodeCompletedColor = new Color(0.24f, 0.80f, 0.44f, 1f);
    private static readonly Color NodeActiveColor = new Color(1f, 0.82f, 0.24f, 1f);
    private static readonly Color DotDimColor = new Color(0.45f, 0.52f, 0.68f, 0.65f);
    private static readonly Color DotLitColor = new Color(1f, 0.86f, 0.30f, 1f);

    public void Hide()
    {
        if (sequenceRoutine != null)
        {
            StopCoroutine(sequenceRoutine);
            sequenceRoutine = null;
        }
        if (mapRoot != null) mapRoot.SetActive(false);
    }

    public void RefreshNodeStars()
    {
        if (nodeStarImages == null || nodeStarImages.Length < 9) return;
        for (int lvl = 0; lvl < 3; lvl++)
        {
            int stars = GameManager.GetLevelStars(lvl);
            for (int s = 0; s < 3; s++)
            {
                Image img = nodeStarImages[lvl * 3 + s];
                if (img != null)
                {
                    img.sprite = (s < stars) ? starFullSprite : starEmptySprite;
                }
            }
        }
    }

    public void ShowProgression(int completedIndex, int nextIndex, string nextWorldLabel, Action onProceed)
    {
        if (sequenceRoutine != null) StopCoroutine(sequenceRoutine);
        cachedProceedAction = onProceed;

        if (mapRoot != null) mapRoot.SetActive(true);
        if (titleText != null) titleText.text = "PETA PETUALANGAN";
        if (countdownText != null) countdownText.text = string.Empty;

        RefreshNodeStars();

        if (startButton != null)
        {
            startButton.gameObject.SetActive(false);
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(TriggerProceed);
        }

        for (int i = 0; i < 3; i++)
        {
            bool alreadyDone = i < completedIndex;
            if (nodeCheckmarks != null && i < nodeCheckmarks.Length && nodeCheckmarks[i] != null)
                nodeCheckmarks[i].SetActive(alreadyDone);
            if (nodeBackgrounds != null && i < nodeBackgrounds.Length && nodeBackgrounds[i] != null)
                nodeBackgrounds[i].color = alreadyDone ? NodeCompletedColor : (i == completedIndex ? NodeActiveColor : NodeLockedColor);
        }

        SetPathColor(pathDots1To2, completedIndex >= 1 ? DotLitColor : DotDimColor);
        SetPathColor(pathDots2To3, completedIndex >= 2 ? DotLitColor : DotDimColor);

        if (playerMarker != null && nodeTransforms != null && completedIndex >= 0 && completedIndex < nodeTransforms.Length)
        {
            playerMarker.anchoredPosition = nodeTransforms[completedIndex].anchoredPosition + playerMarkerOffset;
            playerMarker.localScale = Vector3.one;
        }

        sequenceRoutine = StartCoroutine(ProgressionSequence(completedIndex, nextIndex, nextWorldLabel));
    }

    void TriggerProceed()
    {
        AudioManager.PlayUiClick();
        if (sequenceRoutine != null)
        {
            StopCoroutine(sequenceRoutine);
            sequenceRoutine = null;
        }
        Action cb = cachedProceedAction;
        cachedProceedAction = null;
        cb?.Invoke();
    }

    IEnumerator ProgressionSequence(int completedIndex, int nextIndex, string nextWorldLabel)
    {
        if (mapCard != null)
        {
            float tCard = 0f;
            mapCard.localScale = Vector3.one * 0.88f;
            while (tCard < 0.18f)
            {
                tCard += Time.unscaledDeltaTime;
                float ease = 1f - Mathf.Pow(1f - Mathf.Clamp01(tCard / 0.18f), 3f);
                mapCard.localScale = Vector3.LerpUnclamped(Vector3.one * 0.88f, Vector3.one, ease);
                yield return null;
            }
            mapCard.localScale = Vector3.one;
        }

        if (subtitleText != null) subtitleText.text = "World 1-" + (completedIndex + 1) + " Selesai!";
        yield return new WaitForSecondsRealtime(0.28f);

        // Tandai node yang baru selesai dengan centang & warna hijau
        if (nodeBackgrounds != null && completedIndex < nodeBackgrounds.Length && nodeBackgrounds[completedIndex] != null)
            nodeBackgrounds[completedIndex].color = NodeCompletedColor;
        if (nodeCheckmarks != null && completedIndex < nodeCheckmarks.Length && nodeCheckmarks[completedIndex] != null)
        {
            nodeCheckmarks[completedIndex].SetActive(true);
            StartCoroutine(PopScale(nodeCheckmarks[completedIndex].GetComponent<RectTransform>(), 1.38f, 0.28f));
        }
        if (nodeTransforms != null && completedIndex < nodeTransforms.Length)
            StartCoroutine(PopScale(nodeTransforms[completedIndex], 1.16f, 0.26f));
        AudioManager.Play("checkpoint", 0.85f);

        yield return new WaitForSecondsRealtime(0.45f);

        if (nextIndex >= 0 && nodeTransforms != null && nextIndex < nodeTransforms.Length && playerMarker != null)
        {
            if (subtitleText != null) subtitleText.text = "Menuju " + nextWorldLabel + "...";

            Vector2 fromPos = nodeTransforms[completedIndex].anchoredPosition + playerMarkerOffset;
            Vector2 toPos = nodeTransforms[nextIndex].anchoredPosition + playerMarkerOffset;
            Image[] activeDots = (completedIndex == 0) ? pathDots1To2 : pathDots2To3;

            float elapsed = 0f;
            int lastStepSoundIdx = -1;
            int litDots = 0;

            while (elapsed < walkDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(elapsed / walkDuration);

                Vector2 linear = Vector2.Lerp(fromPos, toPos, p);
                float hop = Mathf.Abs(Mathf.Sin(p * Mathf.PI * hopCount)) * hopHeight;
                playerMarker.anchoredPosition = linear + new Vector2(0f, hop);

                int stepIdx = Mathf.FloorToInt(p * hopCount);
                if (stepIdx > lastStepSoundIdx && stepIdx < hopCount)
                {
                    lastStepSoundIdx = stepIdx;
                    AudioManager.Play("map_step", 0.75f);
                }

                if (activeDots != null && activeDots.Length > 0)
                {
                    int targetLit = Mathf.FloorToInt(p * (activeDots.Length + 0.5f));
                    while (litDots < targetLit && litDots < activeDots.Length)
                    {
                        if (activeDots[litDots] != null)
                        {
                            activeDots[litDots].color = DotLitColor;
                            StartCoroutine(PopScale(activeDots[litDots].rectTransform, 1.35f, 0.20f));
                        }
                        litDots++;
                    }
                }
                yield return null;
            }

            playerMarker.anchoredPosition = toPos;
            SetPathColor(activeDots, DotLitColor);

            if (nodeBackgrounds != null && nextIndex < nodeBackgrounds.Length && nodeBackgrounds[nextIndex] != null)
                nodeBackgrounds[nextIndex].color = NodeActiveColor;
            StartCoroutine(PopScale(nodeTransforms[nextIndex], 1.22f, 0.30f));
            AudioManager.Play("coin", 0.9f);

            if (subtitleText != null) subtitleText.text = "Siap memasuki " + nextWorldLabel + "!";
            if (startButtonText != null) startButtonText.text = "MULAI 1-" + (nextIndex + 1);
        }
        else
        {
            if (subtitleText != null) subtitleText.text = "SELURUH 3 WORLD BERHASIL DITAKLUKKAN!";
            AudioManager.Play("powerup", 0.9f);

            if (playerMarker != null && nodeTransforms != null && completedIndex < nodeTransforms.Length)
            {
                Vector2 basePos = nodeTransforms[completedIndex].anchoredPosition + playerMarkerOffset;
                float celebDur = 0.85f;
                float t = 0f;
                while (t < celebDur)
                {
                    t += Time.unscaledDeltaTime;
                    float hop = Mathf.Abs(Mathf.Sin((t / celebDur) * Mathf.PI * 3f)) * 34f;
                    playerMarker.anchoredPosition = basePos + new Vector2(0f, hop);
                    yield return null;
                }
                playerMarker.anchoredPosition = basePos;
            }

            if (startButtonText != null) startButtonText.text = "LIHAT HASIL AKHIR";
        }

        if (startButton != null)
        {
            startButton.gameObject.SetActive(true);
            StartCoroutine(PopScale(startButton.GetComponent<RectTransform>(), 1.10f, 0.22f));
        }

        if (autoProceedDelay > 0f)
        {
            float rem = autoProceedDelay;
            while (rem > 0f)
            {
                if (countdownText != null)
                {
                    countdownText.text = (nextIndex >= 0 ? "Memulai otomatis dalam " : "Membuka hasil akhir dalam ")
                        + Mathf.CeilToInt(rem) + " detik...";
                }
                rem -= Time.unscaledDeltaTime;
                yield return null;
            }
            TriggerProceed();
        }
    }

    static void SetPathColor(Image[] dots, Color color)
    {
        if (dots == null) return;
        for (int i = 0; i < dots.Length; i++)
            if (dots[i] != null) dots[i].color = color;
    }

    IEnumerator PopScale(RectTransform rt, float peak, float dur)
    {
        if (rt == null) yield break;
        float half = dur * 0.5f;
        float t = 0f;
        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            rt.localScale = Vector3.Lerp(Vector3.one, Vector3.one * peak, Mathf.Clamp01(t / half));
            yield return null;
        }
        t = 0f;
        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            rt.localScale = Vector3.Lerp(Vector3.one * peak, Vector3.one, Mathf.Clamp01(t / half));
            yield return null;
        }
        rt.localScale = Vector3.one;
    }
}
