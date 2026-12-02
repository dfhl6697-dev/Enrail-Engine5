using UnityEngine;

// ساخت Terrain واقعی Unity با ارتفاع‌های RaskWorld.HeightAt و تکسچر چمن
public static class TerrainBuilder
{
    public const int Resolution = 513;
    public const float SizeXZ = 3000f;
    public const float SizeY = 200f;
    public const float BaseY = -100f;

    public static Terrain Build(Texture2D grass)
    {
        var data = new TerrainData
        {
            heightmapResolution = Resolution,
            size = new Vector3(SizeXZ, SizeY, SizeXZ)
        };

        float[,] heights = new float[Resolution, Resolution];
        float step = SizeXZ / (Resolution - 1);
        for (int z = 0; z < Resolution; z++)
        {
            for (int x = 0; x < Resolution; x++)
            {
                float wx = -RaskWorld.MapHalf + x * step;
                float wz = -RaskWorld.MapHalf + z * step;
                float h = RaskWorld.HeightAt(wx, wz);
                heights[z, x] = (h - BaseY) / SizeY; // مقادیر نرمال‌شده‌ی 0..1
            }
        }
        data.SetHeights(0, 0, heights);

        if (grass != null)
        {
            var layer = new TerrainLayer
            {
                diffuseTexture = grass,
                tileSize = new Vector2(12f, 12f)
            };
            data.terrainLayers = new[] { layer };
        }

        var go = new GameObject("Terrain");
        go.transform.position = new Vector3(-RaskWorld.MapHalf, BaseY, -RaskWorld.MapHalf);
        var terrain = go.AddComponent<Terrain>();
        terrain.terrainData = data;
        var col = go.AddComponent<TerrainCollider>();
        col.terrainData = data;
        return terrain;
    }
}
