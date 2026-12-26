using System.Collections;
using TMPro;
using UnityEngine;

// Mini-Boss di akhir Level 3: patroli & melompat, butuh 3x injakan dari atas, memberi +2000 skor & membuka gerbang menuju Flagpole.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class MiniBoss : MonoBehaviour
{
    [Header("Statistik Boss")]
    public int maxHealth = 3;
    public float moveSpeed = 2.6f;
    public float jumpForce = 11.5f;
    public float jumpInterval = 2.6f;
    public float patrolMinX = 57.5f;
    public float patrolMaxX = 68.0f;
    public float activationDistance = 12f;
    public LayerMask groundLayer;

    [Header("Gerbang yang Dibuka Setelah Kalah")]
    public GameObject bossGate;

    private int currentHealth;
    private int direction = -1;
    private bool bossActive;
    private bool isDead;
    private bool isHurtStunned;
    private float jumpTimer;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector3 initialScale;
    private Color baseColor = Color.white;
    private Transform playerTransform;
    private TextMeshPro hpLabel;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        initialScale = transform.localScale;
        if (sr != null) baseColor = sr.color;
        currentHealth = maxHealth;

        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (groundLayer.value == 0) groundLayer = LayerMask.GetMask("Ground");
    }

    void Start()
    {
        PlayerController pc = FindObjectOfType<PlayerController>();
        if (pc != null) playerTransform = pc.transform;
        CreateHpLabel();
        UpdateHpLabel();
    }

    void CreateHpLabel()
    {
        GameObject lblObj = new GameObject("BossHPLabel");
        lblObj.transform.SetParent(transform, false);
        lblObj.transform.localPosition = new Vector3(0f, 1.32f, 0f);

        hpLabel = lblObj.AddComponent<TextMeshPro>();
        hpLabel.fontSize = 4.2f;
        hpLabel.fontStyle = FontStyles.Bold;
        hpLabel.alignment = TextAlignmentOptions.Center;
        hpLabel.sortingOrder = 14;
        hpLabel.color = new Color(1f, 0.34f, 0.32f, 1f);
        hpLabel.outlineWidth = 0.22f;
        hpLabel.outlineColor = new Color32(18, 12, 24, 255);
    }

    void UpdateHpLabel()
    {
        if (hpLabel == null) return;
        string hearts = "";
        for (int i = 0; i < maxHealth; i++)
        {
            hearts += (i < currentHealth) ? "♦ " : "◇ ";
        }
        hpLabel.text = "KING GOOMBA\n" + hearts.TrimEnd();
    }

    void Update()
    {
        if (isDead || Time.timeScale <= 0f) return;

        // Aktifkan pertarungan + musik Boss saat Player mendekati arena
        if (!bossActive && playerTransform != null)
        {
            if (Mathf.Abs(playerTransform.position.x - transform.position.x) <= activationDistance)
            {
                bossActive = true;
                AudioManager.TransitionToBossMusic(0.45f);
                FloatingText.Spawn("MINI-BOSS!", transform.position + Vector3.up * 1.85f, new Color(1f, 0.35f, 0.28f, 1f), 5.0f);
            }
            return;
        }

        // Jaga orientasi teks HP agar tidak terbalik saat Boss membalik arah
        if (hpLabel != null)
        {
            float sx = transform.localScale.x < 0f ? -1f : 1f;
            hpLabel.transform.localScale = new Vector3(sx, 1f, 1f);
        }

        if (isHurtStunned) return;

        // Lompatan berkala untuk memberi variasi pola serangan
        jumpTimer += Time.deltaTime;
        float adjustedInterval = jumpInterval - (maxHealth - currentHealth) * 0.35f;
        if (jumpTimer >= Mathf.Max(1.4f, adjustedInterval) && Mathf.Abs(rb.velocity.y) < 0.1f)
        {
            jumpTimer = 0f;
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            AudioManager.Play("jump", 0.65f);
        }
    }

    void FixedUpdate()
    {
        if (isDead || !bossActive || isHurtStunned)
        {
            if (!isDead && !bossActive) rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }

        // Kecepatan meningkat sedikit setiap kali kena injak
        float speed = moveSpeed + (maxHealth - currentHealth) * 0.65f;
        rb.velocity = new Vector2(direction * speed, rb.velocity.y);

        if (transform.position.x <= patrolMinX && direction < 0) Flip();
        else if (transform.position.x >= patrolMaxX && direction > 0) Flip();
    }

    void Flip()
    {
        direction *= -1;
        float sign = direction < 0 ? 1f : -1f;
        transform.localScale = new Vector3(Mathf.Abs(initialScale.x) * sign, initialScale.y, initialScale.z);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            ContactPoint2D contact = collision.GetContact(0);
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();

            // Injakan dari atas
            if (contact.normal.y < -0.2f && !isHurtStunned)
            {
                if (playerRb != null)
                {
                    playerRb.velocity = new Vector2(playerRb.velocity.x, 12.8f); // pantulan tinggi & aman
                }
                TakeStompDamage();
            }
            else if (!isHurtStunned)
            {
                PlayerController pc = collision.gameObject.GetComponent<PlayerController>();
                if (pc != null) pc.TakeEnemyHit(transform.position);
                else GameManager.Instance?.PlayerDied(collision.gameObject);
            }
            return;
        }

        if (collision.contactCount > 0 && Mathf.Abs(collision.GetContact(0).normal.x) > 0.5f)
        {
            if (collision.gameObject.CompareTag("Ground") || ((groundLayer.value & (1 << collision.gameObject.layer)) != 0))
            {
                Flip();
            }
        }
    }

    void TakeStompDamage()
    {
        currentHealth--;
        UpdateHpLabel();
        CinemachineScreenShake.Shake(0.24f, 0.20f);

        if (currentHealth <= 0)
        {
            StartCoroutine(DefeatRoutine());
        }
        else
        {
            AudioManager.Play("boss_hit");
            FloatingText.Spawn("HIT! (" + currentHealth + "/" + maxHealth + ")",
                transform.position + Vector3.up * 1.4f, new Color(1f, 0.78f, 0.25f, 1f), 4.6f);
            VFXManager.SpawnSparkle(transform.position + Vector3.up * 0.6f, new Color(1f, 0.52f, 0.25f, 1f), 10);
            StartCoroutine(HurtFlashRoutine());
        }
    }

    IEnumerator HurtFlashRoutine()
    {
        isHurtStunned = true;
        rb.velocity = new Vector2(-direction * 2.5f, 3.5f);

        float dur = 0.55f;
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            if (sr != null)
            {
                bool flash = Mathf.FloorToInt(t * 20f) % 2 == 0;
                sr.color = flash ? new Color(1f, 0.35f, 0.35f, 1f) : Color.white;
            }
            yield return null;
        }

        if (sr != null) sr.color = baseColor;
        isHurtStunned = false;
    }

    IEnumerator DefeatRoutine()
    {
        isDead = true;
        AudioManager.Play("boss_defeat");
        GameManager.Instance?.AddScore(2000);
        FloatingText.Spawn("+2000 BOSS KALAH!", transform.position + Vector3.up * 1.6f, new Color(1f, 0.90f, 0.22f, 1f), 5.2f);
        VFXManager.SpawnSparkle(transform.position, new Color(1f, 0.85f, 0.28f, 1f), 20);
        CinemachineScreenShake.Shake(0.32f, 0.30f);

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;
        if (hpLabel != null) hpLabel.gameObject.SetActive(false);

        // Buka gerbang menuju Flagpole dengan efek larut + kilau
        if (bossGate != null)
        {
            StartCoroutine(OpenGateRoutine(bossGate));
        }

        // Kembalikan musik level malam setelah Boss tumbang
        AudioManager.TransitionToTrack("bgm_night", 0.6f);

        // Animasi gepeng & memudar
        Vector3 startScale = transform.localScale;
        transform.localScale = new Vector3(startScale.x * 1.32f, startScale.y * 0.32f, startScale.z);
        transform.position += Vector3.down * 0.55f;

        yield return new WaitForSeconds(0.28f);

        float fadeDur = 0.32f;
        float t = 0f;
        while (t < fadeDur)
        {
            t += Time.deltaTime;
            if (sr != null)
            {
                sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, Mathf.Lerp(1f, 0f, t / fadeDur));
            }
            yield return null;
        }

        Destroy(gameObject);
    }

    static IEnumerator OpenGateRoutine(GameObject gate)
    {
        if (gate == null) yield break;
        Collider2D gCol = gate.GetComponent<Collider2D>();
        if (gCol != null) gCol.enabled = false;
        SpriteRenderer gSr = gate.GetComponent<SpriteRenderer>();

        VFXManager.SpawnSparkle(gate.transform.position, new Color(0.45f, 0.92f, 1f, 1f), 14);
        FloatingText.Spawn("JALAN TERBUKA!", gate.transform.position + Vector3.up * 1.2f, new Color(0.45f, 0.96f, 1f, 1f), 4.4f);

        Vector3 start = gate.transform.position;
        Vector3 end = start + Vector3.up * 2.5f;
        float t = 0f;
        while (t < 0.45f && gate != null)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / 0.45f);
            gate.transform.position = Vector3.Lerp(start, end, p);
            if (gSr != null) gSr.color = new Color(1f, 1f, 1f, 1f - p);
            yield return null;
        }
        if (gate != null) Destroy(gate);
    }
}
