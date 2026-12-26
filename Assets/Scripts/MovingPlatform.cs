using UnityEngine;

// Platform bergerak horizontal atau vertikal yang membawa Player secara mulus tanpa merusak skala Super Mario.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class MovingPlatform : MonoBehaviour
{
    public Vector2 moveOffset = new Vector2(3.5f, 0f);
    public float cycleSpeed = 0.85f;
    public float phaseOffset = 0f;

    private Rigidbody2D rb;
    private Vector2 startPos;
    private Vector2 lastPos;
    private Rigidbody2D carriedPlayerRb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        startPos = transform.position;
        lastPos = startPos;
    }

    void FixedUpdate()
    {
        float t = (Mathf.Sin(Time.fixedTime * cycleSpeed + phaseOffset) + 1f) * 0.5f;
        Vector2 targetPos = startPos + moveOffset * t;
        Vector2 delta = targetPos - lastPos;

        rb.MovePosition(targetPos);

        // Bawa Player secara mulus mengikuti pergerakan platform
        if (carriedPlayerRb != null)
        {
            carriedPlayerRb.position += delta;
        }

        lastPos = targetPos;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (collision.contactCount > 0 && collision.GetContact(0).normal.y < -0.35f)
        {
            carriedPlayerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (collision.contactCount > 0 && collision.GetContact(0).normal.y < -0.35f)
        {
            carriedPlayerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        Rigidbody2D rbOther = collision.gameObject.GetComponent<Rigidbody2D>();
        if (rbOther == carriedPlayerRb)
        {
            carriedPlayerRb = null;
        }
    }

    void OnDrawGizmosSelected()
    {
        Vector3 a = Application.isPlaying ? (Vector3)startPos : transform.position;
        Vector3 b = a + (Vector3)moveOffset;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(a, b);
        Gizmos.DrawWireCube(b, new Vector3(2.4f, 0.6f, 0f));
    }
}
