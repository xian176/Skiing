using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Set : MonoBehaviour
{
    public RectTransform setPanel;
    public GroundedWaypointFollower player; // 可能不再需要引用

    private Button button;
    public TextMeshProUGUI text;
    private float restoreTimeScale; // 保存游戏原来的时间缩放值

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(ShowSetPanel);
    }

    private void ShowSetPanel()
    {
        if (!setPanel.gameObject.activeSelf)
        {
            setPanel.gameObject.SetActive(true);
            restoreTimeScale = Time.timeScale; // 保存当前全局时间缩放
            Time.timeScale = 0f;               // 暂停游戏
            text.text = "Esc";
        }
        else
        {
            setPanel.gameObject.SetActive(false);
            Time.timeScale = restoreTimeScale; // 恢复原来的时间缩放
            text.text = "Set";
        }
    }
}