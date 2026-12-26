using System.Collections;
using UnityEngine;

// Musuh Piranha Plant: naik-turun secara berkala dari dalam pipa dan melukai/mengecilkan Player saat tersentuh.
[RequireComponent(typeof(Collider2D))]
public class PiranhaPlant : MonoBehaviour
{
    [Header("Gerakan Naik-Turun")]
    public float riseHeight = 1.25f;
    public float moveDuration = 0.65f;
    public float stayUpDuration = 1.55f;
    public float stayHiddenDuration = 1.65f;
    public float startDelay = 0.4f;
    public float playerSafeDistance = 1.35f;

    [Header("Animasi Menggigit")]
    public Sprite closedSprite;
    public Sprite openSprite;
    public float chompInterval = 0.22f;

    private Vector3 hiddenPos;
    private Vector3 shownPos;
    private SpriteRenderer sr;
    private Collider2D col;
    private Transform playerTransform;
    private float chompTimer;
    private bool isOpen;
    private bool isVisible;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    void Start()
    {
        hiddenPos = transform.position;
        shownPos = hiddenPos + Vector3.up * riseHeight;

        PlayerController pc = FindObjectOfType<PlayerController>();
        if (pc != null) playerTransform = pc.transform;

        StartCoroutine(CycleRoutine());
    }

    void Update()
    {
        if (!isVisible || sr == null || openSprite == null || closedSprite == null) return;

        chompTimer += Time.deltaTime;
        if (chompTimer >= chompInterval)
        {
            chompTimer = 0f;
            isOpen = !isOpen;
            sr.sprite = isOpen ? openSprite : closedSprite;
        }
    }

    IEnumerator CycleRoutine()
    {
        SetActiveState(false);
        if (startDelay > 0f) yield return new WaitForSeconds(startDelay);

        while (true)
        {
            // Sembunyi di dalam pipa
            SetActiveState(false);
            transform.position = hiddenPos;
            yield return new WaitForSeconds(stayHiddenDuration);

            // Jangan keluar mendadak jika Player sedang berdiri tepat di atas pipa (fairness klasik Mario!)
            while (IsPlayerTooClose())
            {
                yield return new WaitForSeconds(0.25f);
            }

            // Muncul naik
            SetActiveState(true);
            yield return MoveBetween(hiddenPos, shownPos, moveDuration);

            // Berhenti & menggigit di atas
            yield return new WaitForSeconds(stayUpDuration);

            // Turun masuk kembali ke pipa
            yield return MoveBetween(shownPos, hiddenPos, moveDuration);
        }
    }

    IEnumerator MoveBetween(Vector3 from, Vector3 to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration));
            transform.position = Vector3.Lerp(from, to, p);
            yield return null;
        }
        transform.position = to;
    }

    bool IsPlayerTooClose()
    {
        if (playerTransform == null) return false;
        return Mathf.Abs(playerTransform.position.x - hiddenPos.x) < playerSafeDistance &&
               playerTransform.position.y >= hiddenPos.y - 0.5f;
    }

    void SetActiveState(bool visible)
    {
        isVisible = visible;
        if (col != null) col.enabled = visible;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isVisible || !other.CompareTag("Player")) return;

        PlayerController pc = other.GetComponent<PlayerController>();
        if (pc != null)
        {
            pc.TakeEnemyHit(transform.position);
        }
        else
        {
            GameManager.Instance?.PlayerDied(other.gameObject);
        }
    }
}
