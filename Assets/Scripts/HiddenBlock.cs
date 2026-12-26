using System.Collections;
using UnityEngine;

// Blok Rahasia (Hidden Block): tak terlihat & non-solid sampai disundul Player dari bawah, berisi banyak koin atau 1-UP (+1 Nyawa).
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class HiddenBlock : MonoBehaviour
{
    public enum SecretReward
    {
        MultiCoin,
        OneUp
    }

    public SecretReward reward = SecretReward.MultiCoin;
    public int multiCoinCount = 4;
    public Sprite revealedSprite;
    public Sprite oneUpIconSprite;

    private SpriteRenderer sr;
    private BoxCollider2D col;
    private bool revealed;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();

        // Tersembunyi & Trigger saat awal -> Player tidak pernah nabrak dari samping atau berdiri di udara!
        sr.enabled = false;
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (revealed || !other.CompareTag("Player")) return;

        Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
        if (playerRb == null) return;

        // Hanya aktif jika Player melompat ke atas dari bawah blok
        if (playerRb.velocity.y > 0.1f && other.transform.position.y < transform.position.y - 0.15f)
        {
            Reveal(playerRb);
        }
    }

    void Reveal(Rigidbody2D playerRb)
    {
        revealed = true;

        // Hentikan kecepatan naik Player agar terasa benar-benar menyundul blok solid
        playerRb.velocity = new Vector2(playerRb.velocity.x, -1.5f);

        // Ubah menjadi solid & terlihat
        col.isTrigger = false;
        gameObject.layer = LayerMask.NameToLayer("Ground");
        gameObject.tag = "Ground";

        if (revealedSprite != null) sr.sprite = revealedSprite;
        sr.enabled = true;

        AudioManager.Play("bump");
        CinemachineScreenShake.Shake(0.14f, 0.12f);
        StartCoroutine(BounceRoutine());

        if (reward == SecretReward.OneUp)
        {
            GrantOneUp();
        }
        else
        {
            StartCoroutine(MultiCoinBurstRoutine());
        }
    }

    void GrantOneUp()
    {
        AudioManager.Play("1up");
        bool gainedLife = GameManager.Instance != null && GameManager.Instance.AddLife(1);
        if (gainedLife)
        {
            FloatingText.Spawn("1-UP!", transform.position + Vector3.up * 1.15f, new Color(0.32f, 1f, 0.48f, 1f), 4.8f);
        }
        else
        {
            // Jika nyawa sudah penuh (3/3), beri bonus skor besar agar tetap memuaskan!
            GameManager.Instance?.AddScore(1000);
            FloatingText.Spawn("1-UP +1000!", transform.position + Vector3.up * 1.15f, new Color(0.38f, 1f, 0.56f, 1f), 4.6f);
        }

        VFXManager.SpawnSparkle(transform.position + Vector3.up * 0.9f, new Color(0.35f, 1f, 0.52f, 1f), 14);
        if (oneUpIconSprite != null)
        {
            StartCoroutine(FloatOneUpVisual());
        }
    }

    IEnumerator FloatOneUpVisual()
    {
        GameObject icon = new GameObject("OneUpVisual");
        icon.transform.position = transform.position + Vector3.up * 0.65f;
        SpriteRenderer iconSr = icon.AddComponent<SpriteRenderer>();
        iconSr.sprite = oneUpIconSprite;
        iconSr.sortingOrder = 6;

        Vector3 start = icon.transform.position;
        Vector3 end = start + Vector3.up * 1.25f;
        float dur = 0.75f;
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / dur);
            icon.transform.position = Vector3.Lerp(start, end, 1f - (1f - p) * (1f - p));
            if (p > 0.55f)
            {
                iconSr.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0f, (p - 0.55f) / 0.45f));
            }
            yield return null;
        }
        Destroy(icon);
    }

    IEnumerator MultiCoinBurstRoutine()
    {
        FloatingText.Spawn("SECRET!", transform.position + Vector3.up * 1.35f, new Color(1f, 0.90f, 0.25f, 1f), 4.4f);

        for (int i = 0; i < multiCoinCount; i++)
        {
            AudioManager.Play("coin", 0.85f);
            GameManager.Instance?.AddCoin(1, 200);
            VFXManager.SpawnSparkle(transform.position + Vector3.up * 0.85f, new Color(1f, 0.88f, 0.26f, 1f), 6);
            FloatingText.Spawn("+200", transform.position + new Vector3(Random.Range(-0.35f, 0.35f), 0.9f, 0f),
                new Color(1f, 0.92f, 0.30f, 1f), 3.8f);
            yield return new WaitForSeconds(0.11f);
        }
    }

    IEnumerator BounceRoutine()
    {
        Vector3 orig = transform.position;
        Vector3 up = orig + Vector3.up * 0.22f;
        float t = 0f;
        while (t < 0.09f)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(orig, up, t / 0.09f);
            yield return null;
        }
        t = 0f;
        while (t < 0.09f)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(up, orig, t / 0.09f);
            yield return null;
        }
        transform.position = orig;
    }
}
