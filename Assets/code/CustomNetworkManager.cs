using System;
using UnityEngine;
using Mirror;

public class CustomNetworkManager : NetworkManager
{
    public static CustomNetworkManager Instance { get; private set; }

    public event Action OnClientDisconnectEvent;

    public override void Awake()
    {
        base.Awake();
        Instance = this;
    }

    public override void OnClientDisconnect()
    {
        base.OnClientDisconnect();
        OnClientDisconnectEvent?.Invoke();
    }
}