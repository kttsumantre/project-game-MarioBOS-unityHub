using UnityEngine;

// Menjaga latar belakang bertema (Siang / Senja / Malam) tetap menutupi seluruh kamera di berbagai rasio layar (16:9, dll).
[RequireComponent(typeof(SpriteRenderer))]
public class ParallaxBackground : MonoBehaviour
{
    public Transform cameraTransform;
    [Range(0f, 1f)] public float parallaxFactorX = 0.15f;
    public float verticalOffset = 0.2f;

    private SpriteRenderer sr;
    private Vector3 startPos;
    private float spriteWidth;
    private float spriteHeight;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
        startPos = transform.position;
        if (sr.sprite != null)
        {
            spriteWidth = sr.sprite.bounds.size.x;
            spriteHeight = sr.sprite.bounds.size.y;
        }
        FitToCamera();
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;
        FitToCamera();

        float camX = cameraTransform.position.x;
        float camY = cameraTransform.position.y;
        float parallaxShift = (camX - startPos.x) * parallaxFactorX;

        // Tetap mengikuti kamera dan mengulang halus jika sprite tiled/bergeser
        float worldW = spriteWidth * transform.localScale.x;
        float offsetX = 0f;
        if (worldW > 0.01f && parallaxFactorX > 0.001f)
        {
            offsetX = -Mathf.Repeat(parallaxShift, worldW * 0.25f) * 0.25f;
        }

        transform.position = new Vector3(camX + offsetX, camY + verticalOffset, 10f);
    }

    void FitToCamera()
    {
        Camera cam = cameraTransform != null ? cameraTransform.GetComponent<Camera>() : Camera.main;
        if (cam == null || !cam.orthographic || spriteWidth <= 0.001f || spriteHeight <= 0.001f) return;

        float viewHeight = cam.orthographicSize * 2f;
        float viewWidth = viewHeight * cam.aspect;

        // Margin 1.25x agar tidak pernah terlihat celah saat parallax bergerak
        float scaleX = (viewWidth * 1.25f) / spriteWidth;
        float scaleY = (viewHeight * 1.15f) / spriteHeight;
        float uniformScale = Mathf.Max(scaleX, scaleY);
        transform.localScale = new Vector3(uniformScale, uniformScale, 1f);
    }
}
