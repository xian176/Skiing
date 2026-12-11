using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Mirror;

public class GroundedWaypointFollower : NetworkBehaviour
{
    [Header("路径点设置")]
    public Transform[] waypoints;
    public Transform waypointParent;
    [SyncVar] public float moveSpeed = 0f;
    public float maxSpeed = 4f;
    public float acceleration = 1f;
    public float deceleration = .05f;
    public float rotationSpeed = 4.5f;
    public float gravity = 9.81f;
    public float arrivalThreshold = 0.5f;
    public bool isBluetoothConnected = false;

    [Header("转向设置")]
    public float turnSharpness = 1f;

    private CharacterController controller;
    private int currentWaypointIndex = 0;
    private Vector3 verticalVelocity;
    private Vector3 currentDirection;

    public float timeScale = 1f;
    [Header("加速和减速幅度")]
    public float speedScale = 1.25f;
    public bool begin = false;
    public Text speedText;

    //private float lastSpeed = 0f;  

    // 服务器端缓存的输入
    private float serverH, serverV;

    // 服务端追踪所有玩家的碰撞体，用于忽略玩家间碰撞
    private static HashSet<Collider> allPlayerColliders = new HashSet<Collider>();

    void Start()
    {
        // 缓存UI引用，避免每帧查找
        speedText = GameObject.Find("v")?.GetComponent<Text>();

        // 查找路径点（服务器和客户端都查找，保证一致性）
        if (waypointParent == null)
        {
            GameObject parentObj = GameObject.Find("TargetList1");
            if (parentObj != null)
                waypointParent = parentObj.transform;
        }
        if (waypointParent != null)
        {
            List<Transform> childList = new List<Transform>();
            foreach (Transform child in waypointParent)
            {
                childList.Add(child);
            }
            waypoints = childList.ToArray();
        }

        controller = GetComponent<CharacterController>();
        if (controller == null)
        {
            Debug.LogError($"[{gameObject.name}] 缺少CharacterController组件，巡逻脚本已禁用");
            enabled = false;
            return;
        }

        // 初始化第一个移动方向
        if (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
        {
            currentDirection = (waypoints[currentWaypointIndex].position - transform.position).normalized;
            currentDirection.y = 0;
        }

        // 服务端：让所有玩家之间忽略碰撞，可以互相穿过
        if (isServer)
        {
            Collider[] myColliders = GetComponentsInChildren<Collider>(true);
            foreach (Collider myCol in myColliders)
            {
                foreach (Collider otherCol in allPlayerColliders)
                {
                    if (otherCol != null && otherCol != myCol)
                        Physics.IgnoreCollision(myCol, otherCol);
                }
                allPlayerColliders.Add(myCol);
            }
        }
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        // 客户端不需要任何碰撞体，移动由服务器通过 NetworkTransform 同步
        // 禁用所有 Collider（包括 CharacterController）避免玩家之间互相阻挡
        if (!isServer)
        {
            foreach (var col in GetComponentsInChildren<Collider>(true))
            {
                col.enabled = false;
            }
            if (controller != null)
            {
                controller.enabled = false;
            }
        }
    }

    void OnDestroy()
    {
        if (isServer)
        {
            Collider[] myColliders = GetComponentsInChildren<Collider>(true);
            foreach (Collider myCol in myColliders)
            {
                allPlayerColliders.Remove(myCol);
            }
        }
    }

    void Update()
    {
        // ========== 本地玩家发送输入 ==========
        if (isLocalPlayer)
        {
            float h = 0f, v = 0f;

            if (!isBluetoothConnected)
            {
                if (Input.GetKey(KeyCode.W)) v = 1f;
                h = Input.GetAxis("Horizontal");
            }
            else
            {
                try
                {
                    v = Demo.Speed > 0 ? 1f : 0f;
                    h = 0f;
                }
                catch
                {
                    v = 0f;
                    h = 0f;
                }
            }

            CmdSetInput(h, v);
        }

        // ========== UI更新（仅本地玩家） ==========
        if (isLocalPlayer && speedText != null)
        {
            speedText.text = "Speed: " + (moveSpeed * 4).ToString("F2") + " km/h";
        }
    }

    void FixedUpdate()
    {
        // ========== 服务器执行移动（CharacterController 应在 FixedUpdate 中使用） ==========
        if (isServer)
        {
            ServerMove(serverH, serverV);
        }
    }

    [Command]
    void CmdSetInput(float h, float v)
    {
        serverH = h;
        serverV = v;
    }

    [Server]
    void ServerMove(float h, float v)
    {
        if (waypoints == null || waypoints.Length == 0) return;
        Transform targetWaypoint = waypoints[currentWaypointIndex];
        if (targetWaypoint == null) return;

        // 计算期望方向
        Vector3 desiredDirection = targetWaypoint.position - transform.position;
        desiredDirection.y = 0;
        if (desiredDirection.magnitude > arrivalThreshold)
        {
            desiredDirection.Normalize();
            currentDirection = Vector3.Lerp(currentDirection, desiredDirection, turnSharpness * Time.deltaTime).normalized;
        }

        // 重力
        if (controller.isGrounded)
            verticalVelocity.y = -0.5f;
        else
            verticalVelocity.y -= gravity * Time.deltaTime;

        // 旋转
        if (currentDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(currentDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // 加速/减速
        if (v > 0)
        {
            moveSpeed = Mathf.Min(moveSpeed + acceleration * Time.deltaTime, maxSpeed);
        }
        else
        {
            moveSpeed = Mathf.Max(moveSpeed - deceleration * Time.deltaTime, 0f);
        }

        // 移动
        Vector3 movement = currentDirection * moveSpeed * Time.deltaTime;
        controller.Move(movement + verticalVelocity * Time.deltaTime);

        // 路径点到达检测
        if (Vector3.Distance(
            new Vector3(transform.position.x, 0, transform.position.z),
            new Vector3(targetWaypoint.position.x, 0, targetWaypoint.position.z)) < arrivalThreshold)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }
}