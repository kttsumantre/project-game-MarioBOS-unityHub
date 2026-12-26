using UnityEngine;

// Tempelkan ke GameObject Brick Block.
// Butuh: BoxCollider2D (solid, bukan trigger).
public class BrickBlock : MonoBehaviour
{
    public bool breakable = true;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        ContactPoint2D contact = collision.GetContact(0);
        if (contact.normal.y > 0.5f && breakable)
        {
            GameManager.Instance?.AddScore(20);
            AudioManager.Play("brick_break");
            FloatingText.Spawn("+20", transform.position + Vector3.up * 0.45f, new Color(1f, 0.84f, 0.62f, 1f), 3.6f);
            CinemachineScreenShake.Shake(0.16f, 0.14f);
            SpawnDebris();
            Destroy(gameObject);
        }
    }

    void SpawnDebris()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;

        Vector2[] velocities =
        {
            new Vector2(-2.2f, 5.5f),
            new Vector2(2.2f, 5.5f),
            new Vector2(-1.4f, 3.8f),
            new Vector2(1.4f, 3.8f)
        };
        Vector3[] offsets =
        {
            new Vector3(-0.22f, 0.22f, 0f),
            new Vector3(0.22f, 0.22f, 0f),
            new Vector3(-0.22f, -0.22f, 0f),
            new Vector3(0.22f, -0.22f, 0f)
        };

        for (int i = 0; i < 4; i++)
        {
            GameObject shard = new GameObject("BrickShard");
            shard.transform.position = transform.position + offsets[i];
            shard.transform.localScale = transform.localScale * 0.35f;

            SpriteRenderer shardSr = shard.AddComponent<SpriteRenderer>();
            shardSr.sprite = sr.sprite;
            shardSr.color = sr.color;
            shardSr.sortingLayerID = sr.sortingLayerID;
            shardSr.sortingOrder = 8;

            BrickShardMotion motion = shard.AddComponent<BrickShardMotion>();
            motion.velocity = velocities[i];
            motion.spinSpeed = (i % 2 == 0 ? 1f : -1f) * 320f;
        }
    }
}

public class BrickShardMotion : MonoBehaviour
{
    public Vector2 velocity;
    public float spinSpeed = 300f;
    private float lifetime = 0.65f;

    void Update()
    {
        velocity.y -= 24f * Time.deltaTime;
        transform.position += (Vector3)(velocity * Time.deltaTime);
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);

        lifetime -= Time.deltaTime;
        if (lifetime <= 0f)
        {
            Destroy(gameObject);
        }
    }
}
