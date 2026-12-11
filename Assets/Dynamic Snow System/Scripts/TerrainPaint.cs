using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(CharacterController))] // 强制要求角色控制器
public class FootprintController : MonoBehaviour
{
    [Header("Terrain Settings")]
    public Terrain terrain;
    [Range(0.1f, 2f)] public float footprintRadius = 0.5f;
    [Range(0.01f, 0.2f)] public float footprintDepth = 0.05f;

    [Header("Recovery Settings")]
    [Range(3f, 15f)] public float recoveryTime = 8f;
    [Range(0.5f, 3f)] public float recoverySmoothness = 1.5f;

    [Header("Detection Settings")]
    [Range(0.1f, 1f)] public float updateInterval = 0.3f;
    [Range(0.1f, 1f)] public float groundCheckDistance = 0.2f;

    private CharacterController controller;
    private List<FootprintData> activeFootprints = new List<FootprintData>();
    private float timer;
    private bool isGrounded;

    private class FootprintData
    {
        public int originX;           // 高度图起点X
        public int originZ;           // 高度图起点Z
        public int size;              // 数据尺寸
        public float[,] originalHeights;
        public float startTime;
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        ValidateTerrainCollider();
    }

    void ValidateTerrainCollider()
    {
        if (terrain.GetComponent<TerrainCollider>() == null)
        {
            Debug.LogError("Terrain missing collider!");
            enabled = false;
        }
    }

    void Update()
    {
        CheckGroundStatus();
        //UpdateFootprints();
        UpdateRecovery();
    }

    void CheckGroundStatus()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && controller.velocity.magnitude > 0.1f)
        {
            timer += Time.deltaTime;
            if (timer >= updateInterval)
            {
                timer = 0;
                CreateFootprint();
            }
        }
    }

    void CreateFootprint()
    {
        Vector3 rayOrigin = transform.position + Vector3.up * 0.1f;
        if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, groundCheckDistance + 0.1f))
        {
            if (hit.collider is TerrainCollider)
            {
                Vector3 hitPoint = hit.point;
                ModifyTerrain(hitPoint);
            }
        }
    }

    void ModifyTerrain(Vector3 worldPos)
    {
        TerrainData terrainData = terrain.terrainData;
        Vector3 terrainLocalPos = worldPos - terrain.transform.position;

        int heightmapWidth = terrainData.heightmapResolution;
        int heightmapHeight = terrainData.heightmapResolution;

        // 计算影响区域
        int centerX = (int)(terrainLocalPos.x / terrainData.size.x * heightmapWidth);
        int centerZ = (int)(terrainLocalPos.z / terrainData.size.z * heightmapHeight);
        int radius = Mathf.RoundToInt(footprintRadius / terrainData.size.x * heightmapWidth);

        // 边界约束
        int startX = Mathf.Clamp(centerX - radius, 0, heightmapWidth);
        int startZ = Mathf.Clamp(centerZ - radius, 0, heightmapHeight);
        int size = Mathf.Clamp(radius * 2, 0, Mathf.Min(heightmapWidth - startX, heightmapHeight - startZ));

        // 存储原始高度
        float[,] originalHeights = terrainData.GetHeights(startX, startZ, size, size);
        activeFootprints.Add(new FootprintData
        {
            originX = startX,
            originZ = startZ,
            size = size,
            originalHeights = (float[,])originalHeights.Clone(),
            startTime = Time.time
        });

        // 应用凹陷
        float[,] modifiedHeights = CalculateDepression(originalHeights, radius);
        terrainData.SetHeights(startX, startZ, modifiedHeights);
    }

    float[,] CalculateDepression(float[,] heights, int radius)
    {
        int size = heights.GetLength(0);
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float maxDepth = footprintDepth / terrain.terrainData.size.y;

        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                float distance = Vector2.Distance(new Vector2(x, z), center);
                if (distance <= radius)
                {
                    float attenuation = 1 - Mathf.Pow(distance / radius, 2);
                    heights[x, z] = Mathf.Max(heights[x, z] - maxDepth * attenuation, 0);
                }
            }
        }
        return heights;
    }

    void UpdateRecovery()
    {
        float currentTime = Time.time;

        for (int i = activeFootprints.Count - 1; i >= 0; i--)
        {
            FootprintData data = activeFootprints[i];
            float elapsed = currentTime - data.startTime;

            if (elapsed >= recoveryTime)
            {
                RestoreTerrain(data);
                activeFootprints.RemoveAt(i);
            }
            else if (elapsed > recoveryTime - recoverySmoothness)
            {
                SmoothRestore(data, elapsed);
            }
        }
    }

    void RestoreTerrain(FootprintData data)
    {
        terrain.terrainData.SetHeights(data.originX, data.originZ, data.originalHeights);
    }

    void SmoothRestore(FootprintData data, float elapsed)
    {
        float t = (elapsed - (recoveryTime - recoverySmoothness)) / recoverySmoothness;
        float[,] currentHeights = terrain.terrainData.GetHeights(data.originX, data.originZ, data.size, data.size);

        for (int x = 0; x < data.size; x++)
        {
            for (int z = 0; z < data.size; z++)
            {
                currentHeights[x, z] = Mathf.Lerp(currentHeights[x, z], data.originalHeights[x, z], t);
            }
        }

        terrain.terrainData.SetHeights(data.originX, data.originZ, currentHeights);
    }

    void OnDrawGizmosSelected()
    {
        if (controller != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, footprintRadius);
        }
    }
}