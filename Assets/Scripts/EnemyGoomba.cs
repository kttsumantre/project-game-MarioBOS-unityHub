using System.Collections;
using UnityEngine;

// Tempelkan ke GameObject Goomba.
// Goomba butuh: Rigidbody2D (Gravity Scale > 0), BoxCollider2D/CircleCollider2D, SpriteRenderer.
public class EnemyGoomba : MonoBehaviour
{
    public float moveSpeed = 2f;
    public Transform wallCheck;
    public float wallCheckDistance = 0.35f;
    public LayerMask groundLayer;

    private int direction = -1; // mulai jalan ke kiri (-1)
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool isDead;
    private Vector3 initialScale;
    private float lastFlipTime = -10f;
    private const float FlipCooldown = 0.15f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        initialScale = transform.localScale;
        if (rb != null)
        {
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;

        if (transform.position.y < -15f)
        {
            Destroy(gameObject);
            return;
        }

        rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);

        // Balik arah pakai Raycast jika wallCheck diisi
        if (wallCheck != null && groundLayer.value != 0)
        {
            RaycastHit2D hit = Physics2D.Raycast(wallCheck.position, Vector2.right * direction, wallCheckDistance, groundLayer);
            if (hit.collider != null && hit.collider.gameObject != gameObject)
            {
                TryFlip();
            }
        }
    }

    void TryFlip()
    {
        if (Time.time - lastFlipTime < FlipCooldown) return;
        lastFlipTime = Time.time;
        Flip();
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

            // Jika player datang dari atas -> Goomba diinjak
            if (contact.normal.y < -0.1f)
            {
                Die();
                Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    playerRb.velocity = new Vector2(playerRb.velocity.x, 10.5f); // pantulan ke atas
                }
            }
            else
            {
                // Player tertabrak dari samping -> delegasikan ke PlayerController (Super mengecil, Kecil mati)
                PlayerController pc = collision.gameObject.GetComponent<PlayerController>();
                if (pc != null)
                {
                    pc.TakeEnemyHit(transform.position);
                }
                else if (GameManager.Instance != null)
                {
                    GameManager.Instance.PlayerDied(collision.gameObject);
                }
                else
                {
                    AudioManager.Play("die");
                    Destroy(collision.gameObject);
                }
            }
            return;
        }

        // Balik arah jika menabrak tembok/pipa/ground atau sesama musuh dari samping
        bool isSolidObstacle =
            collision.gameObject.CompareTag("Ground") ||
            collision.gameObject.CompareTag("goomba") ||
            collision.gameObject.CompareTag("Enemy") ||
            ((groundLayer.value & (1 << collision.gameObject.layer)) != 0);

        if (isSolidObstacle && collision.contactCount > 0)
        {
            ContactPoint2D contact = collision.GetContact(0);
            if (Mathf.Abs(contact.normal.x) > 0.5f)
            {
                TryFlip();
            }
        }
    }

    void Die()
    {
        isDead = true;
        AudioManager.Play("stomp");
        GameManager.Instance?.AddScore(100);
        FloatingText.Spawn("+100", transform.position + Vector3.up * 0.65f, new Color(1f, 0.96f, 0.65f, 1f), 4.2f);
        CinemachineScreenShake.Shake(0.13f, 0.12f);

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        rb.velocity = Vector2.zero;
        rb.isKinematic = true;

        StartCoroutine(SquashAndFadeRoutine());
    }

    IEnumerator SquashAndFadeRoutine()
    {
        // Memipih gepeng sesaat di atas tanah sebelum memudar dan menghilang
        Vector3 startScale = transform.localScale;
        Vector3 squashedScale = new Vector3(startScale.x * 1.28f, startScale.y * 0.28f, startScale.z);
        transform.localScale = squashedScale;
        transform.position += Vector3.down * 0.36f;

        yield return new WaitForSeconds(0.16f);

        float fadeDur = 0.12f;
        float t = 0f;
        Color startColor = sr != null ? sr.color : Color.white;
        while (t < fadeDur)
        {
            t += Time.deltaTime;
            if (sr != null)
            {
                float a = Mathf.Lerp(startColor.a, 0f, t / fadeDur);
                sr.color = new Color(startColor.r, startColor.g, startColor.b, a);
            }
            yield return null;
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        if (wallCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + Vector3.right * direction * wallCheckDistance);
        }
    }
}
