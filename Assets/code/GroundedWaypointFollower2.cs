using UnityEngine;
using UnityEngine.UI;


public class GroundedWaypointFollower2 : MonoBehaviour
{
    [Header("路径点设置")]
    public Transform[] waypoints;          // 移动路径点数组
    public float moveSpeed = 5f;           // 初始移动速度
    public float maxSpeed = 15f;           // 最大移动速度
    public float acceleration = .05f;        // 加速度
    public float deceleration = 3f;        // 减速度
    public float rotationSpeed = 3f;       // 旋转速度
    public float gravity = 9.81f;          // 重力强度
    public float arrivalThreshold = 0.5f;  // 到达路径点的判定阈值

    [Header("转向设置"), Tooltip("数值越大转向越直接")]
    public float turnSharpness = 1f;       // 转向锐度系数

    private CharacterController controller;          // 角色控制器组件
    private int currentWaypointIndex = 0;           // 当前目标路径点索引
    private Vector3 verticalVelocity;               // 垂直方向速度（用于重力模拟）
    private Vector3 currentDirection;               // 当前移动方向
    public float timeScale;

    [Header("加速和减速幅度")]
    public float speedScale;

    public bool begin = false;
    public Text speedText;

    void Start()
    {
        // 获取角色控制器组件
        controller = GetComponent<CharacterController>();

        // 初始化时设置第一个移动方向
        if (waypoints.Length > 0)
        {
            currentDirection = (waypoints[currentWaypointIndex].position - transform.position).normalized;
            currentDirection.y = 0;  // 忽略垂直方向分量
        }
        
    }

    void Update()
    {
        speedText.text = "Speed: " + (moveSpeed*4).ToString("F2")+" km/h";
        Time.timeScale = timeScale;
        // 如果没有设置路径点则直接返回
        if (waypoints.Length == 0) return;

        // 获取当前目标路径点
        Transform targetWaypoint = waypoints[currentWaypointIndex];

        // 计算期望移动方向（忽略Y轴）
        Vector3 desiredDirection = (targetWaypoint.position - transform.position);
        desiredDirection.y = 0;

        // 如果尚未到达目标点
        if (desiredDirection.magnitude > arrivalThreshold)
        {
            desiredDirection.Normalize();
            // 平滑插值计算当前移动方向（实现渐进式转向）
            currentDirection = Vector3.Lerp(currentDirection, desiredDirection,
                                         turnSharpness * Time.deltaTime).normalized;
        }

        // 重力模拟
        if (controller.isGrounded)
        {
            verticalVelocity.y = -0.5f;  // 轻微向下的力确保贴地
        }
        else
        {
            verticalVelocity.y -= gravity * Time.deltaTime;  // 应用重力加速度
        }

        // 旋转朝向当前移动方向
        if (currentDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(currentDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
                                               rotationSpeed * Time.deltaTime);
        }

        // 处理加速和减速逻辑
        if (Input.GetKey(KeyCode.M))
        {
            // 持续加速直到达到最大速度
            moveSpeed = Mathf.Min(moveSpeed + acceleration * Time.deltaTime, maxSpeed);
        }
        else
        {
            // 逐渐减速到0
            moveSpeed = Mathf.Max(moveSpeed - deceleration * Time.deltaTime, 0f);
        }

        // 计算并执行移动（水平移动+垂直速度）
        Vector3 movement = currentDirection * moveSpeed * Time.deltaTime;
        controller.Move(movement + verticalVelocity * Time.deltaTime);

        // 检查是否到达当前路径点（忽略Y轴距离）
        if (Vector3.Distance(
            new Vector3(transform.position.x, 0, transform.position.z),
            new Vector3(targetWaypoint.position.x, 0, targetWaypoint.position.z)) < arrivalThreshold)
        {
            if(targetWaypoint.gameObject.CompareTag("Slow"))
            {
                timeScale *= 1/speedScale;
            }
            if (targetWaypoint.gameObject.CompareTag("Fast"))
            {
                timeScale *= speedScale;
            }
            // 切换到下一个路径点（循环）
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }
}