using TMPro;
using UnityEngine;

// Pop-up teks melayang di dunia game (+200, +100, +20, +1000, CHECKPOINT!) yang naik dan memudar otomatis.
public class FloatingText : MonoBehaviour
{
    public float riseSpeed = 1.45f;
    public float duration = 0.85f;

    private TextMeshPro tmp;
    private float elapsed;
    private Color startColor;

    public static void Spawn(string message, Vector3 worldPosition, Color color, float fontSize = 4.2f)
    {
        GameObject go = new GameObject("FloatingText_" + message);
        go.transform.position = worldPosition;

        TextMeshPro textMesh = go.AddComponent<TextMeshPro>();
        textMesh.text = message;
        textMesh.fontSize = fontSize;
        textMesh.fontStyle = FontStyles.Bold;
        textMesh.alignment = TextAlignmentOptions.Center;
        textMesh.color = color;
        textMesh.sortingOrder = 15;
        textMesh.outlineWidth = 0.22f;
        textMesh.outlineColor = new Color32(18, 18, 28, 255);

        RectTransform rt = go.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.sizeDelta = new Vector2(6f, 1.5f);
        }

        FloatingText ft = go.AddComponent<FloatingText>();
        ft.tmp = textMesh;
        ft.startColor = color;
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);

        // Naik cepat di awal lalu melambat halus
        float speedCurve = 1f - t * 0.65f;
        transform.position += Vector3.up * (riseSpeed * speedCurve * Time.deltaTime);

        // Pop scale singkat di 18% awal
        float scale = t < 0.18f
            ? Mathf.Lerp(0.65f, 1.12f, t / 0.18f)
            : Mathf.Lerp(1.12f, 0.96f, (t - 0.18f) / 0.82f);
        transform.localScale = Vector3.one * scale;

        // Memudar di separuh akhir
        if (tmp != null)
        {
            float alpha = t < 0.45f ? 1f : Mathf.Lerp(1f, 0f, (t - 0.45f) / 0.55f);
            tmp.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
        }

        if (elapsed >= duration)
        {
            Destroy(gameObject);
        }
    }
}
