using System.Collections;
using UnityEngine;

// Power-Up Jamur klasik (Super Mushroom): keluar dari QuestionBlock, berjalan horizontal, balik arah saat kena tembok/pipa.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PowerUpMushroom : MonoBehaviour
{
    public float moveSpeed = 2.6f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer sr;
    private int direction = 1; // mulai bergerak ke kanan
    private bool isEmerging;
    private bool isCollected;
    private float lastFlipTime = -10f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();

        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (groundLayer.value == 0)
        {
            groundLayer = LayerMask.GetMask("Ground");
        }
    }

    public void EmergeFromBlock(Vector3 targetPosition)
    {
        StartCoroutine(EmergeRoutine(targetPosition));
    }

    IEnumerator EmergeRoutine(Vector3 targetPosition)
    {
        isEmerging = true;
        if (col != null) col.enabled = false;
        rb.isKinematic = true;
        rb.velocity = Vector2.zero;

        int originalOrder = sr != null ? sr.sortingOrder : 2;
        if (sr != null) sr.sortingOrder = 0; // muncul dari belakang blok

        Vector3 startPos = transform.position;
        float duration = 0.42f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            transform.position = Vector3.Lerp(startPos, targetPosition, p);
            yield return null;
        }

        transform.position = targetPosition;
        if (sr != null) sr.sortingOrder = originalOrder;
        rb.isKinematic = false;
        if (col != null) col.enabled = true;
        isEmerging = false;
    }

    void FixedUpdate()
    {
        if (isEmerging || isCollected) return;

        if (transform.position.y < -15f)
        {
            Destroy(gameObject);
            return;
        }

        rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isEmerging || isCollected) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Collect(collision.gameObject);
            return;
        }

        bool isObstacle =
            collision.gameObject.CompareTag("Ground") ||
            ((groundLayer.value & (1 << collision.gameObject.layer)) != 0);

        if (isObstacle && collision.contactCount > 0 && Time.time - lastFlipTime > 0.12f)
        {
            ContactPoint2D contact = collision.GetContact(0);
            if (Mathf.Abs(contact.normal.x) > 0.5f)
            {
                direction *= -1;
                lastFlipTime = Time.time;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isEmerging || isCollected) return;
        if (other.CompareTag("Player"))
        {
            Collect(other.gameObject);
        }
    }

    void Collect(GameObject playerObj)
    {
        isCollected = true;

        PlayerController pc = playerObj.GetComponent<PlayerController>();
        if (pc != null)
        {
            pc.PowerUpSuper();
        }
        else
        {
            AudioManager.Play("powerup");
        }

        GameManager.Instance?.AddScore(1000);
        FloatingText.Spawn("+1000", transform.position + Vector3.up * 0.7f, new Color(1f, 0.92f, 0.25f, 1f), 4.8f);
        VFXManager.SpawnSparkle(transform.position, new Color(1f, 0.85f, 0.25f, 1f), 12);

        Destroy(gameObject);
    }
}
