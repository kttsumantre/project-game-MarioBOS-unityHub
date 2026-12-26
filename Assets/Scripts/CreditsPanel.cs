using UnityEngine;
using UnityEngine.UI;

// Panel Credits bergulir halus untuk MainMenu maupun layar Tamat setelah Level 3.
public class CreditsPanel : MonoBehaviour
{
    public GameObject creditsRoot;
    public RectTransform scrollContent;
    public Button closeButton;

    public float scrollSpeed = 62f;
    public float startY = -360f;
    public float endY = 660f;

    public bool IsOpen => creditsRoot != null && creditsRoot.activeSelf;

    void Start()
    {
        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(Close);
        }
    }

    void Update()
    {
        if (!IsOpen) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Close();
            return;
        }

        if (scrollContent != null)
        {
            Vector2 pos = scrollContent.anchoredPosition;
            pos.y += scrollSpeed * Time.unscaledDeltaTime;
            if (pos.y > endY)
            {
                pos.y = startY;
            }
            scrollContent.anchoredPosition = pos;
        }
    }

    public void Open()
    {
        AudioManager.PlayUiClick();
        if (scrollContent != null)
        {
            scrollContent.anchoredPosition = new Vector2(0f, startY);
        }
        if (creditsRoot != null)
        {
            creditsRoot.SetActive(true);
        }
    }

    public void Close()
    {
        AudioManager.PlayUiClick();
        if (creditsRoot != null)
        {
            creditsRoot.SetActive(false);
        }
    }
}
