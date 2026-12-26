using System.Collections;
using UnityEngine;

// Tempelkan ke GameObject Question Block.
// Mendukung hadiah Koin maupun Power-Up Super Mushroom.
public class QuestionBlock : MonoBehaviour
{
    public enum RewardType
    {
        Coin,
        Mushroom
    }

    public RewardType rewardType = RewardType.Coin;
    public GameObject coinPrefab;
    public GameObject mushroomPrefab;
    public Sprite usedSprite;

    private bool used;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (used) return;
        if (!collision.gameObject.CompareTag("Player")) return;

        ContactPoint2D contact = collision.GetContact(0);
        if (contact.normal.y > 0.5f)
        {
            Hit();
        }
    }

    void Hit()
    {
        used = true;
        AudioManager.Play("bump");

        if (rewardType == RewardType.Mushroom && mushroomPrefab != null)
        {
            GameObject spawned = Instantiate(mushroomPrefab, transform.position + Vector3.up * 0.2f, Quaternion.identity);
            PowerUpMushroom mushroom = spawned.GetComponent<PowerUpMushroom>();
            if (mushroom != null)
            {
                mushroom.EmergeFromBlock(transform.position + Vector3.up * 1.26f);
            }
            VFXManager.SpawnSparkle(transform.position + Vector3.up * 0.7f, new Color(1f, 0.45f, 0.35f, 1f), 7);
        }
        else
        {
            if (coinPrefab != null)
            {
                GameObject spawned = Instantiate(coinPrefab, transform.position + Vector3.up * 0.95f, Quaternion.identity);
                Coin coinScript = spawned.GetComponent<Coin>();
                if (coinScript != null)
                {
                    coinScript.PopOut(0.75f, 0.28f);
                }
            }
            GameManager.Instance?.AddScore(50);
            FloatingText.Spawn("+50", transform.position + Vector3.up * 0.85f, new Color(1f, 0.92f, 0.45f, 1f), 3.8f);
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            if (usedSprite != null)
                sr.sprite = usedSprite;
            else
                sr.color = new Color(0.62f, 0.52f, 0.44f, 1f);
        }

        StartCoroutine(BounceEffect());
    }

    IEnumerator BounceEffect()
    {
        Vector3 originalPos = transform.position;
        Vector3 up = originalPos + Vector3.up * 0.18f;
        float t = 0f;
        while (t < 0.09f)
        {
            transform.position = Vector3.Lerp(originalPos, up, t / 0.09f);
            t += Time.deltaTime;
            yield return null;
        }
        t = 0f;
        while (t < 0.09f)
        {
            transform.position = Vector3.Lerp(up, originalPos, t / 0.09f);
            t += Time.deltaTime;
            yield return null;
        }
        transform.position = originalPos;
    }
}
