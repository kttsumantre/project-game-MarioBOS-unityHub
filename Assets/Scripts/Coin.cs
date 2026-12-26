using System.Collections;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Animasi Idle")]
    public bool animateBob = true;
    public float bobAmplitude = 0.08f;
    public float bobSpeed = 3.2f;

    private bool isCollected;
    private bool isPopping;
    private Vector3 basePosition;
    private float phaseOffset;

    void Start()
    {
        basePosition = transform.position;
        phaseOffset = (transform.position.x + transform.position.y) * 0.65f;
    }

    void Update()
    {
        if (!animateBob || isCollected || isPopping) return;
        float offsetY = Mathf.Sin(Time.time * bobSpeed + phaseOffset) * bobAmplitude;
        transform.position = new Vector3(basePosition.x, basePosition.y + offsetY, basePosition.z);
    }

    public void PopOut(float height = 0.7f, float duration = 0.28f)
    {
        StartCoroutine(PopRoutine(height, duration));
    }

    IEnumerator PopRoutine(float height, float duration)
    {
        isPopping = true;
        Vector3 start = transform.position;
        Vector3 peak = start + Vector3.up * height;
        float half = duration * 0.5f;

        float t = 0f;
        while (t < half)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / half);
            transform.position = Vector3.Lerp(start, peak, 1f - (1f - p) * (1f - p));
            yield return null;
        }

        Vector3 settle = start + Vector3.up * (height * 0.45f);
        t = 0f;
        while (t < half)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / half);
            transform.position = Vector3.Lerp(peak, settle, p * p);
            yield return null;
        }

        basePosition = settle;
        transform.position = settle;
        isPopping = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isCollected && other.CompareTag("Player"))
        {
            isCollected = true;
            AudioManager.Play("coin");
            GameManager.Instance?.AddCoin(1, 200);
            FloatingText.Spawn("+200", transform.position + Vector3.up * 0.5f, new Color(1f, 0.90f, 0.25f, 1f), 4.0f);
            VFXManager.SpawnSparkle(transform.position, new Color(1f, 0.88f, 0.28f, 1f), 7);
            Destroy(gameObject);
        }
    }
}
