using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PermissionUI : MonoBehaviour
{
    [Header("Panel & Buttons")]
    public GameObject panel;
    public Button openSettingsButton;
    // (TryAgainButton is removed as per cleanup)

    [Header("Messages")]
    public TMP_Text tmpMessage;
    public Text legacyMessage; // optional fallback if TMP not assigned
    public CanvasGroup canvasGroup;

    private void Awake()
    {
        HidePanel(); // Ensure UI is hidden by default
    }

    /// <summary>
    /// Displays a message on the permission panel and enables it.
    /// </summary>
    public void ShowPanel(string message)
    {
        if (panel) panel.SetActive(true);
        if (canvasGroup)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        // Set message text
        if (tmpMessage) tmpMessage.text = message;
        if (legacyMessage) legacyMessage.text = message;
    }

    /// <summary>
    /// Hides the permission panel completely.
    /// </summary>
    public void HidePanel()
    {
        if (panel) panel.SetActive(false);
        if (canvasGroup)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }
}
