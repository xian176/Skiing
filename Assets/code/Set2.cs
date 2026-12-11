using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Set2 : MonoBehaviour
{
    [Header("�������")]
    public RectTransform setPanel; //�������

    [Header("���")]
    public GroundedWaypointFollower2 player; //���

    private Button button;
    public TextMeshProUGUI text;
    private float restoreTimeScale; //�ָ��ٶ�

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(ShowSetPanel);
    }

    private void ShowSetPanel ()
    {
        if(!setPanel.gameObject.activeSelf) 
        {
            setPanel.gameObject.SetActive(true);
            restoreTimeScale = player.timeScale;
            player.timeScale = 0;
            text.text = "Esc";
        }
        else 
        {
            setPanel.gameObject.SetActive(false);
            player.timeScale = restoreTimeScale;
            text.text = "Set";
        }
    }
}