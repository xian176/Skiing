using UnityEngine;

public class Snow : MonoBehaviour
{
    public RenderTexture rt;  // 目标 RenderTexture
    public Texture drawImg;   // 要绘制的纹理
    public float drawRadius = 10f; // 绘制半径（像素单位）

    private Collider snowCollider; // 当前物体的Collider（用于计算碰撞点）

    void Start()
    {
        snowCollider = GetComponent<Collider>();
        if (snowCollider == null)
        {
            Debug.LogError("Collider component missing!");
            enabled = false;
        }
    }

    // 当其他碰撞体进入触发器时持续调用
    private void OnTriggerStay(Collider other)
    {
        // 计算 other 碰撞体与当前碰撞体的最近点（近似碰撞点）
        Vector3 closestPoint = snowCollider.ClosestPoint(other.transform.position);

        // 转换为局部坐标
        Vector3 localPoint = transform.InverseTransformPoint(closestPoint);

        // 计算 UV 坐标（0~1 范围）
        // 假设物体尺寸是 1x1，如果是其他尺寸需要调整
        float u = (localPoint.x + 0.5f);
        float v = (localPoint.z + 0.5f);

        // 确保 UV 在 0~1 范围内
        u = Mathf.Clamp01(u);
        v = Mathf.Clamp01(v);

        // 转换为 RenderTexture 的像素坐标
        int x = (int)(u * rt.width);
        int y = (int)(v * rt.height);

        // 绘制
        Draw(x, y);
    }

    // 在指定位置绘制纹理
    public void Draw(int x, int y)
    {
        RenderTexture.active = rt;
        GL.PushMatrix();
        GL.LoadPixelMatrix(0, rt.width, rt.height, 0);

        // 调整绘制区域（以 x,y 为中心，drawRadius 为半径）
        Rect rect = new Rect(
            x - drawRadius / 2,
            y - drawRadius / 2,
            drawRadius,
            drawRadius
        );

        Graphics.DrawTexture(rect, drawImg);
        GL.PopMatrix();
        RenderTexture.active = null;
    }
}