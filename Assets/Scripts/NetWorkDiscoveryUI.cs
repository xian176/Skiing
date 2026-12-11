using UnityEngine;
using UnityEngine.UI;
using Mirror;
using Mirror.Discovery;
using System.Collections.Generic;

public class NetworkDiscoveryUI : MonoBehaviour
{
    [Header("UI 引用")]
    public Button hostButton;
    public Button refreshButton;
    public Button joinButton;
    public Text serverListText;

    [Header("网络组件")]
    public NetworkManager networkManager;
    public NetworkDiscovery networkDiscovery;

    private List<ServerResponse> discoveredServers = new List<ServerResponse>();

    void Start()
    {
        // 绑定按钮事件
        hostButton.onClick.AddListener(StartHost);
        refreshButton.onClick.AddListener(RefreshServers);
        joinButton.onClick.AddListener(JoinServer);

        // 监听服务器发现事件
        networkDiscovery.OnServerFound.AddListener(OnServerFound);

        // 初始化文本
        serverListText.text = "点击刷新搜索局域网服务器";
        RefreshLayout();
    }

    // 创建主机并广播
    public void StartHost()
    {
        discoveredServers.Clear();
        if (NetworkClient.isConnected && NetworkServer.active)
        {
            serverListText.text = "已经是主机状态";
            RefreshLayout();
            return;
        }

        networkManager.StartHost();
        networkDiscovery.AdvertiseServer();
        serverListText.text = "主机已创建，等待玩家加入...";
        RefreshLayout();
    }

    // 刷新服务器列表
    public void RefreshServers()
    {
        discoveredServers.Clear();
        serverListText.text = "正在搜索局域网中的主机...";
        RefreshLayout();
        networkDiscovery.StartDiscovery();
    }

    // 加入第一个发现的服务器
    public void JoinServer()
    {
        if (discoveredServers.Count == 0)
        {
            serverListText.text = "没有找到服务器，请先刷新";
            RefreshLayout();
            return;
        }

        networkDiscovery.StopDiscovery();
        string address = discoveredServers[0].EndPoint.Address.ToString();
        networkManager.networkAddress = address;
        networkManager.StartClient();
        serverListText.text = "正在连接 " + address + " ...";
        RefreshLayout();
    }

    // 当发现服务器时调用
    private void OnServerFound(ServerResponse response)
    {
        Debug.Log("Server found: " + response.EndPoint.Address);
        if (!discoveredServers.Contains(response))
        {
            discoveredServers.Add(response);
            UpdateServerListUI();
        }
    }

    // 更新服务器列表UI，文字从上往下逐行展示
    void UpdateServerListUI()
    {
        string list = "发现服务器：\n";
        for (int i = 0; i < discoveredServers.Count; i++)
        {
            list += $"{i + 1}. {discoveredServers[i].EndPoint.Address}\n";
        }
        serverListText.text = list;
        RefreshLayout();
    }

    // 强制重建UI布局，解决文字堆叠、不刷新问题
    void RefreshLayout()
    {
        if (serverListText != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(serverListText.rectTransform);
        }
    }
}
