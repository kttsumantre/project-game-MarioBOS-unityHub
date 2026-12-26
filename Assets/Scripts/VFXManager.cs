using UnityEngine;

// Efek partikel pixel ringan (debu mendarat & kilau koin/jamur/checkpoint) tanpa butuh prefab tambahan.
public static class VFXManager
{
    private static Sprite pixelSquareSprite;
    private static Sprite pixelStarSprite;

    static Sprite GetPixelSquare()
    {
        if (pixelSquareSprite != null) return pixelSquareSprite;
        Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color[] cols = new Color[16];
        for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
        tex.SetPixels(cols);
        tex.Apply();
        pixelSquareSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 32f);
        return pixelSquareSprite;
    }

    static Sprite GetPixelStar()
    {
        if (pixelStarSprite != null) return pixelStarSprite;
        Texture2D tex = new Texture2D(7, 7, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color clear = new Color(0, 0, 0, 0);
        for (int y = 0; y < 7; y++)
        {
            for (int x = 0; x < 7; x++)
            {
                bool isStar = (x == 3) || (y == 3) || (Mathf.Abs(x - 3) <= 1 && Mathf.Abs(y - 3) <= 1);
                tex.SetPixel(x, y, isStar ? Color.white : clear);
            }
        }
        tex.Apply();
        pixelStarSprite = Sprite.Create(tex, new Rect(0, 0, 7, 7), new Vector2(0.5f, 0.5f), 28f);
        return pixelStarSprite;
    }

    public static void SpawnLandingDust(Vector3 footPosition)
    {
        Sprite sprite = GetPixelSquare();
        Color dustColor = new Color(0.95f, 0.92f, 0.86f, 0.9f);

        for (int i = 0; i < 6; i++)
        {
            float side = (i % 2 == 0) ? -1f : 1f;
            float spread = Random.Range(0.7f, 2.2f);
            Vector2 vel = new Vector2(side * spread, Random.Range(0.5f, 1.8f));
            Vector3 spawnPos = footPosition + new Vector3(side * Random.Range(0.08f, 0.35f), 0.06f, 0f);
            float scale = Random.Range(0.75f, 1.35f);
            SpawnParticle(sprite, spawnPos, vel, dustColor, scale, 0.28f, 4.5f, 0f);
        }
    }

    public static void SpawnSkidDust(Vector3 footPosition, float awayDirection)
    {
        Sprite sprite = GetPixelSquare();
        Color dustColor = new Color(0.95f, 0.92f, 0.85f, 0.85f);
        float dir = awayDirection >= 0f ? 1f : -1f;

        for (int i = 0; i < 4; i++)
        {
            Vector2 vel = new Vector2(dir * Random.Range(0.9f, 2.3f), Random.Range(0.5f, 1.6f));
            Vector3 spawnPos = footPosition + new Vector3(Random.Range(-0.12f, 0.12f), 0.06f, 0f);
            SpawnParticle(sprite, spawnPos, vel, dustColor, Random.Range(0.65f, 1.15f), 0.24f, 3.8f, 0f);
        }
    }

    public static void SpawnSparkle(Vector3 center, Color color, int count = 8)
    {
        Sprite sprite = GetPixelStar();
        for (int i = 0; i < count; i++)
        {
            float angle = (360f / count) * i + Random.Range(-15f, 15f);
            float rad = angle * Mathf.Deg2Rad;
            float speed = Random.Range(1.6f, 3.6f);
            Vector2 vel = new Vector2(Mathf.Cos(rad) * speed, Mathf.Sin(rad) * speed + 0.6f);
            float scale = Random.Range(0.7f, 1.25f);
            Color tint = (i % 2 == 0) ? color : Color.Lerp(color, Color.white, 0.55f);
            SpawnParticle(sprite, center, vel, tint, scale, Random.Range(0.30f, 0.48f), 2.2f, Random.Range(-240f, 240f));
        }
    }

    static void SpawnParticle(Sprite sprite, Vector3 pos, Vector2 velocity, Color color,
        float startScale, float lifetime, float gravity, float spin)
    {
        GameObject go = new GameObject("VFX_Particle");
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * startScale;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = 9;

        SimplePixelParticle p = go.AddComponent<SimplePixelParticle>();
        p.Init(sr, velocity, color, startScale, lifetime, gravity, spin);
    }
}

public class SimplePixelParticle : MonoBehaviour
{
    private SpriteRenderer sr;
    private Vector2 velocity;
    private Color baseColor;
    private float startScale;
    private float lifetime;
    private float gravity;
    private float spin;
    private float elapsed;

    public void Init(SpriteRenderer renderer, Vector2 vel, Color color, float scale, float dur, float grav, float rot)
    {
        sr = renderer;
        velocity = vel;
        baseColor = color;
        startScale = scale;
        lifetime = dur;
        gravity = grav;
        spin = rot;
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / lifetime);

        velocity.y -= gravity * Time.deltaTime;
        velocity.x *= (1f - 2.2f * Time.deltaTime);
        transform.position += (Vector3)(velocity * Time.deltaTime);
        if (Mathf.Abs(spin) > 0.01f) transform.Rotate(0f, 0f, spin * Time.deltaTime);

        transform.localScale = Vector3.one * Mathf.Lerp(startScale, startScale * 0.25f, t);
        if (sr != null)
        {
            sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * (1f - t));
        }

        if (elapsed >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
