using UnityEngine;
using TMPro;
using Mirror;

public class DisconnectPopup : MonoBehaviour
{
    [Header("UI引用")]
    public RectTransform popupPanel;
    public TextMeshProUGUI messageText;
    public string disconnectMessage = "与主机断开连接";

    void Start()
    {
        if (popupPanel != null)
            popupPanel.gameObject.SetActive(false);

        if (CustomNetworkManager.Instance != null)
        {
            CustomNetworkManager.Instance.OnClientDisconnectEvent += ShowPopup;
        }
    }

    void ShowPopup()
    {
        if (popupPanel != null)
        {
            popupPanel.gameObject.SetActive(true);
        }
        if (messageText != null)
        {
            messageText.text = disconnectMessage;
        }
    }

    void OnDestroy()
    {
        if (CustomNetworkManager.Instance != null)
        {
            CustomNetworkManager.Instance.OnClientDisconnectEvent -= ShowPopup;
        }
    }
}