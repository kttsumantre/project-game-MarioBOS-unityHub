using System.Collections;
using UnityEngine;

// Mengontrol Player: gerakan, lompat (coyote time + jump buffer), animasi sprite 6 frame, squash & stretch visual,
// debu lari/mendarat, status Super Mario (Jamur), dan invincibility frames.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Gerakan")]
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Batas Mati (jatuh ke jurang)")]
    public float fallDeathY = -10f;

    [Header("Responsivitas Lompat")]
    public float coyoteTime = 0.08f;
    public float jumpBufferTime = 0.08f;

    [Header("Animasi Sprite & Visual Squash/Stretch")]
    public Transform visualTransform;
    public Sprite idleSprite;
    public Sprite[] walkSprites;
    public Sprite jumpSprite;
    public Sprite fallSprite;
    public float walkFrameRate = 10f;

    [Header("Power-Up Super Mario")]
    public Vector3 superScale = new Vector3(1.20f, 1.28f, 1f);
    public float invincibilityDuration = 1.5f;

    public bool IsSuper { get; private set; }
    public bool IsInvincible { get; private set; }

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Collider2D playerCollider;
    private Vector3 normalScale;
    private Color baseColor = Color.white;

    private bool isGrounded;
    private bool wasGrounded;
    private float lastAirVelocityY;
    private float moveInput;
    private float lastFacingDir = 1f;
    private float skidDustCooldown;
    private float walkAnimTimer;
    private int walkAnimIndex;
    private float coyoteCounter;
    private float jumpBufferCounter;
    private Vector3 targetVisualScale = Vector3.one;
    private Coroutine scaleFlashRoutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();

        if (visualTransform != null)
            sr = visualTransform.GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = GetComponentInChildren<SpriteRenderer>();
        if (visualTransform == null && sr != null && sr.transform != transform)
            visualTransform = sr.transform;

        normalScale = transform.localScale;
        if (sr != null) baseColor = sr.color;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void Start()
    {
        if (GameManager.IsPlayerSuperSaved())
        {
            IsSuper = true;
            transform.localScale = superScale;
        }
    }

    void Update()
    {
        if (Time.timeScale <= 0f) return;

        moveInput = Input.GetAxisRaw("Horizontal");

        // Cek berbalik arah mendadak saat sedang berlari di tanah -> kepulan debu skid!
        if (skidDustCooldown > 0f) skidDustCooldown -= Time.deltaTime;
        if (isGrounded && Mathf.Abs(moveInput) > 0.1f && Mathf.Sign(moveInput) != Mathf.Sign(lastFacingDir))
        {
            if (Mathf.Abs(rb.velocity.x) > 1.8f && skidDustCooldown <= 0f && groundCheck != null)
            {
                VFXManager.SpawnSkidDust(groundCheck.position, -moveInput);
                skidDustCooldown = 0.22f;
            }
        }

        if (moveInput > 0.01f)
        {
            lastFacingDir = 1f;
            if (sr != null) sr.flipX = false;
        }
        else if (moveInput < -0.01f)
        {
            lastFacingDir = -1f;
            if (sr != null) sr.flipX = true;
        }

        wasGrounded = isGrounded;
        if (groundCheck != null)
        {
            Vector2 boxSize = new Vector2(0.68f * Mathf.Abs(transform.localScale.x), 0.16f);
            isGrounded = Physics2D.OverlapBox(groundCheck.position, boxSize, 0f, groundLayer) != null;
        }

        // Mendarat: efek squash visual halus + debu mendarat jika jatuh dari ketinggian
        if (!wasGrounded && isGrounded)
        {
            if (lastAirVelocityY < -5.0f)
            {
                TriggerVisualSquash(new Vector3(1.18f, 0.84f, 1f));
            }
            if (lastAirVelocityY < -9.0f && groundCheck != null)
            {
                VFXManager.SpawnLandingDust(groundCheck.position);
            }
        }

        if (!isGrounded) lastAirVelocityY = rb.velocity.y;
        else lastAirVelocityY = 0f;

        if (isGrounded) coyoteCounter = coyoteTime;
        else coyoteCounter -= Time.deltaTime;

        if (Input.GetButtonDown("Jump")) jumpBufferCounter = jumpBufferTime;
        else jumpBufferCounter -= Time.deltaTime;

        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            AudioManager.Play("jump");
            TriggerVisualSquash(new Vector3(0.86f, 1.16f, 1f));
            coyoteCounter = 0f;
            jumpBufferCounter = 0f;
        }

        UpdateSpriteAnimation();
        UpdateVisualSquashRecovery();

        if (transform.position.y < fallDeathY)
        {
            GameManager.Instance?.PlayerDied(gameObject);
        }
    }

    void FixedUpdate()
    {
        if (Time.timeScale <= 0f) return;
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }

    void TriggerVisualSquash(Vector3 squashScale)
    {
        if (visualTransform == null) return;
        visualTransform.localScale = squashScale;
        targetVisualScale = Vector3.one;
    }

    void UpdateVisualSquashRecovery()
    {
        if (visualTransform == null) return;
        visualTransform.localScale = Vector3.Lerp(visualTransform.localScale, targetVisualScale, Time.deltaTime * 14f);
    }

    void UpdateSpriteAnimation()
    {
        if (sr == null) return;

        if (!isGrounded)
        {
            if (rb.velocity.y > 0.25f && jumpSprite != null)
                sr.sprite = jumpSprite;
            else if (fallSprite != null)
                sr.sprite = fallSprite;
            else if (jumpSprite != null)
                sr.sprite = jumpSprite;
            return;
        }

        if (Mathf.Abs(moveInput) > 0.05f && walkSprites != null && walkSprites.Length > 0)
        {
            walkAnimTimer += Time.deltaTime * walkFrameRate;
            if (walkAnimTimer >= 1f)
            {
                walkAnimTimer -= 1f;
                walkAnimIndex = (walkAnimIndex + 1) % walkSprites.Length;
            }
            if (walkSprites[walkAnimIndex] != null)
                sr.sprite = walkSprites[walkAnimIndex];
        }
        else
        {
            walkAnimTimer = 0f;
            walkAnimIndex = 0;
            if (idleSprite != null) sr.sprite = idleSprite;
        }
    }

    public void PowerUpSuper()
    {
        AudioManager.Play("powerup");
        GameManager.SetPlayerSuperSaved(true);

        if (!IsSuper)
        {
            IsSuper = true;
            transform.position += Vector3.up * 0.16f;
            if (scaleFlashRoutine != null) StopCoroutine(scaleFlashRoutine);
            scaleFlashRoutine = StartCoroutine(PowerUpGrowRoutine());
        }
        else
        {
            if (scaleFlashRoutine != null) StopCoroutine(scaleFlashRoutine);
            scaleFlashRoutine = StartCoroutine(GoldFlashRoutine(0.35f));
        }
    }

    public void TakeEnemyHit(Vector3 enemyPosition)
    {
        if (IsInvincible) return;

        if (IsSuper)
        {
            IsSuper = false;
            GameManager.SetPlayerSuperSaved(false);
            AudioManager.Play("powerdown");
            CinemachineScreenShake.Shake(0.20f, 0.16f);

            float knockDir = transform.position.x < enemyPosition.x ? -1f : 1f;
            rb.velocity = new Vector2(knockDir * 4.5f, 7.5f);

            if (scaleFlashRoutine != null) StopCoroutine(scaleFlashRoutine);
            scaleFlashRoutine = StartCoroutine(ShrinkAndInvincibleRoutine());
        }
        else
        {
            GameManager.Instance?.PlayerDied(gameObject);
        }
    }

    IEnumerator PowerUpGrowRoutine()
    {
        float duration = 0.40f;
        float t = 0f;
        Vector3 startScale = transform.localScale;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            float ease = 1f - Mathf.Pow(1f - p, 3f);
            transform.localScale = Vector3.Lerp(startScale, superScale, ease);

            if (sr != null)
            {
                bool flash = Mathf.FloorToInt(t * 20f) % 2 == 0;
                sr.color = flash ? new Color(1f, 0.95f, 0.55f, 1f) : baseColor;
            }
            yield return null;
        }

        transform.localScale = superScale;
        if (sr != null) sr.color = baseColor;
    }

    IEnumerator GoldFlashRoutine(float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            if (sr != null)
            {
                bool flash = Mathf.FloorToInt(t * 18f) % 2 == 0;
                sr.color = flash ? new Color(1f, 0.94f, 0.5f, 1f) : baseColor;
            }
            yield return null;
        }
        if (sr != null) sr.color = baseColor;
    }

    IEnumerator ShrinkAndInvincibleRoutine()
    {
        IsInvincible = true;

        // Abaikan tabrakan sementara dengan musuh selama invincibility frames
        if (playerCollider != null)
        {
            foreach (EnemyGoomba g in FindObjectsOfType<EnemyGoomba>())
            {
                Collider2D gc = g != null ? g.GetComponent<Collider2D>() : null;
                if (gc != null) Physics2D.IgnoreCollision(playerCollider, gc, true);
            }
            foreach (MiniBoss b in FindObjectsOfType<MiniBoss>())
            {
                Collider2D bc = b != null ? b.GetComponent<Collider2D>() : null;
                if (bc != null) Physics2D.IgnoreCollision(playerCollider, bc, true);
            }
        }

        float elapsed = 0f;
        float shrinkDur = 0.25f;
        Vector3 startScale = transform.localScale;

        while (elapsed < invincibilityDuration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = elapsed <= shrinkDur
                ? Vector3.Lerp(startScale, normalScale, elapsed / shrinkDur)
                : normalScale;

            if (sr != null)
            {
                bool dim = Mathf.FloorToInt(elapsed * 16f) % 2 == 0;
                sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, dim ? 0.35f : 1f);
            }
            yield return null;
        }

        transform.localScale = normalScale;
        if (sr != null) sr.color = baseColor;

        if (playerCollider != null)
        {
            foreach (EnemyGoomba g in FindObjectsOfType<EnemyGoomba>())
            {
                Collider2D gc = g != null ? g.GetComponent<Collider2D>() : null;
                if (gc != null) Physics2D.IgnoreCollision(playerCollider, gc, false);
            }
            foreach (MiniBoss b in FindObjectsOfType<MiniBoss>())
            {
                Collider2D bc = b != null ? b.GetComponent<Collider2D>() : null;
                if (bc != null) Physics2D.IgnoreCollision(playerCollider, bc, false);
            }
        }

        IsInvincible = false;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(groundCheck.position, new Vector3(0.68f * Mathf.Abs(transform.localScale.x), 0.16f, 0f));
        }
    }
}
