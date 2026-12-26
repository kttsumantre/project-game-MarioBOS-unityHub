using UnityEngine;
using UnityEngine.EventSystems;

// Memberikan efek scale hover & press yang halus pada tombol UI.
public class UIButtonFX : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float hoverScale = 1.06f;
    public float pressScale = 0.95f;
    public float lerpSpeed = 14f;

    private Vector3 targetScale = Vector3.one;
    private bool isHovered;

    void OnEnable()
    {
        isHovered = false;
        targetScale = Vector3.one;
        transform.localScale = Vector3.one;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * lerpSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        targetScale = Vector3.one * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        targetScale = Vector3.one;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = Vector3.one * pressScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = Vector3.one * (isHovered ? hoverScale : 1f);
    }
}
