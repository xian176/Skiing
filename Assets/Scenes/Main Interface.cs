using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainInterface : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // 单人模式按钮点击事件
    public void OnSinglePlayerButton()
    {
        // 加载单人模式场景（请替换为实际场景名称）
        SceneManager.LoadScene("SampleScene（1）");
    }

    // 多人模式按钮点击事件
    public void OnMultiPlayerButton()
    {
        // 加载多人模式场景（请替换为实际场景名称）
        SceneManager.LoadScene("SampleScene（2）");
    }

    // 退出游戏按钮点击事件
    public void OnQuitButton()
    {
        // 退出游戏
        Application.Quit();

#if UNITY_EDITOR
        // 在Unity编辑器中停止运行
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}