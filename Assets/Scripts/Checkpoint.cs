using System.Collections;
using UnityEngine;

// Bendera Checkpoint di pertengahan level (Level 2 & Level 3).
[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    public string checkpointId = "CP_1";
    public Sprite offSprite;
    public Sprite onSprite;

    private SpriteRenderer sr;
    private bool isActivated;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (GameManager.IsCheckpointActive(checkpointId))
        {
            isActivated = true;
            if (sr != null && onSprite != null) sr.sprite = onSprite;
        }
        else
        {
            if (sr != null && offSprite != null) sr.sprite = offSprite;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isActivated || !other.CompareTag("Player")) return;

        isActivated = true;
        if (sr != null && onSprite != null) sr.sprite = onSprite;

        Vector3 respawnPos = transform.position + new Vector3(0f, 0.35f, 0f);
        GameManager.Instance?.ActivateCheckpoint(checkpointId, respawnPos);

        AudioManager.Play("checkpoint");
        VFXManager.SpawnSparkle(transform.position + Vector3.up * 0.6f, new Color(0.32f, 1f, 0.58f, 1f), 14);
        FloatingText.Spawn("CHECKPOINT!", transform.position + Vector3.up * 1.45f, new Color(0.36f, 1f, 0.60f, 1f), 4.6f);

        StartCoroutine(ActivateBounce());
    }

    IEnumerator ActivateBounce()
    {
        Vector3 baseScale = transform.localScale;
        Vector3 peakScale = new Vector3(baseScale.x * 1.16f, baseScale.y * 1.16f, baseScale.z);
        float t = 0f;
        while (t < 0.12f)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(baseScale, peakScale, t / 0.12f);
            yield return null;
        }
        t = 0f;
        while (t < 0.16f)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(peakScale, baseScale, t / 0.16f);
            yield return null;
        }
        transform.localScale = baseScale;
    }
}
