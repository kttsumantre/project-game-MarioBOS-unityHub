using UnityEngine;

// Menganimasikan latar belakang Main Menu: awan bergerak looping, judul float/pulse, dan karakter dekorasi hidup.
public class MenuBackgroundAnimator : MonoBehaviour
{
    [Header("Judul Game (Idle Float & Pulse)")]
    public RectTransform titleTransform;
    public float titleFloatAmplitude = 10f;
    public float titleFloatSpeed = 2.0f;
    public float titlePulseAmplitude = 0.035f;
    public float titlePulseSpeed = 2.4f;

    [Header("Awan Looping")]
    public RectTransform[] clouds;
    public float[] cloudSpeeds;
    public float wrapMinX = -1150f;
    public float wrapMaxX = 1150f;

    [Header("Dekorasi Karakter Dunia Game")]
    public RectTransform playerDeco;
    public RectTransform goombaDeco;
    public RectTransform coinDeco;

    private Vector2 titleBasePos;
    private Vector2 playerBasePos;
    private Vector2 goombaBasePos;
    private Vector2 coinBasePos;

    void Start()
    {
        if (titleTransform != null) titleBasePos = titleTransform.anchoredPosition;
        if (playerDeco != null) playerBasePos = playerDeco.anchoredPosition;
        if (goombaDeco != null) goombaBasePos = goombaDeco.anchoredPosition;
        if (coinDeco != null) coinBasePos = coinDeco.anchoredPosition;
    }

    void Update()
    {
        float t = Time.unscaledTime;

        // Animasi judul mengambang + scale pulse halus
        if (titleTransform != null)
        {
            float dy = Mathf.Sin(t * titleFloatSpeed) * titleFloatAmplitude;
            titleTransform.anchoredPosition = titleBasePos + new Vector2(0f, dy);

            float scale = 1f + Mathf.Sin(t * titlePulseSpeed) * titlePulseAmplitude;
            titleTransform.localScale = new Vector3(scale, scale, 1f);
        }

        // Animasi awan bergeser perlahan dan looping
        if (clouds != null)
        {
            for (int i = 0; i < clouds.Length; i++)
            {
                RectTransform c = clouds[i];
                if (c == null) continue;
                float spd = (cloudSpeeds != null && i < cloudSpeeds.Length) ? cloudSpeeds[i] : 30f;
                Vector2 pos = c.anchoredPosition;
                pos.x += spd * Time.unscaledDeltaTime;
                if (pos.x > wrapMaxX)
                {
                    pos.x = wrapMinX;
                }
                c.anchoredPosition = pos;
            }
        }

        // Karakter Player melompat-lompat kecil di latar belakang
        if (playerDeco != null)
        {
            float hop = Mathf.Abs(Mathf.Sin(t * 3.0f)) * 22f;
            playerDeco.anchoredPosition = playerBasePos + new Vector2(0f, hop);
        }

        // Goomba berjalan bolak-balik di sisi kanan
        if (goombaDeco != null)
        {
            float patrol = Mathf.Sin(t * 1.4f) * 70f;
            goombaDeco.anchoredPosition = goombaBasePos + new Vector2(patrol, 0f);
            float facing = Mathf.Cos(t * 1.4f) >= 0f ? -1f : 1f;
            goombaDeco.localScale = new Vector3(facing, 1f, 1f);
        }

        // Koin berayun lembut
        if (coinDeco != null)
        {
            float bob = Mathf.Sin(t * 3.5f) * 10f;
            coinDeco.anchoredPosition = coinBasePos + new Vector2(0f, bob);
        }
    }
}
