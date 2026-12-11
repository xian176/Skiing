using UnityEngine;
using Mirror;

public class PlayerNetWork : NetworkBehaviour
{
    public Camera playerCamera;

    void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>(true);
        }

        if (playerCamera != null)
        {
            playerCamera.gameObject.SetActive(false);
            Debug.Log($"[{gameObject.name}] Awake: 摄像头已禁用, isLocalPlayer={isLocalPlayer}");
        }
        else
        {
            Debug.LogError($"[{gameObject.name}] 未找到摄像头！请在 Inspector 中拖拽赋值，或将摄像头作为子物体");
        }
    }

    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();

        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>(true);
        }

        if (playerCamera != null)
        {
            playerCamera.gameObject.SetActive(true);
            Debug.Log($"[{gameObject.name}] OnStartLocalPlayer: 摄像头已启用");
        }
    }
}