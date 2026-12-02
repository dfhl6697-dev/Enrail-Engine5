using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// مینی‌مپ: زمین، آب، سکو، قایق‌ها و نشانگر بازیکن. هر ۰٫۵ ثانیه به‌روز می‌شود.
public class MiniMap : MonoBehaviour
{
    public const int Size = 160;
    const float Interval = 0.5f;

    Texture2D texture;
    Transform player;
    Transform rig;
    List<BoatController> boats;
    float timer;

    public static RawImage Create(RectTransform parent, Transform player, Transform rig, List<BoatController> boats)
    {
        var go = new GameObject("MiniMap", typeof(RawImage), typeof(MiniMap));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-20f, -20f);
        rect.sizeDelta = new Vector2(Size, Size);

        var raw = go.GetComponent<RawImage>();
        var mm = go.GetComponent<MiniMap>();
        mm.player = player;
        mm.rig = rig;
        mm.boats = boats;
        mm.texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        raw.texture = mm.texture;
        mm.Redraw();
        return raw;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= Interval)
        {
            timer = 0f;
            Redraw();
        }
    }

    void Redraw()
    {
        var pixels = new Color32[Size * Size];
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                float wx = (x / (float)(Size - 1) * 2f - 1f) * RaskWorld.MapHalf;
                float wz = (y / (float)(Size - 1) * 2f - 1f) * RaskWorld.MapHalf;
                float h = RaskWorld.HeightAt(wx, wz);
                Color32 c = h < RaskWorld.WaterLevel + 0.5f
                    ? new Color32(20, 70, 110, 255)
                    : new Color32(70, 105, 55, 255);
                pixels[y * Size + x] = c;
            }
        }

        if (rig != null) Mark(pixels, rig.position, new Color32(255, 255, 255, 255), 3);
        if (boats != null)
        {
            foreach (BoatController b in boats)
            {
                Mark(pixels, b.transform.position, new Color32(255, 220, 90, 255), 2);
            }
        }
        if (player != null) Mark(pixels, player.position, new Color32(255, 50, 30, 255), 3);

        texture.SetPixels32(pixels);
        texture.Apply(false);
    }

    static void Mark(Color32[] pixels, Vector3 world, Color32 color, int radius)
    {
        int cx = Mathf.RoundToInt((world.x / RaskWorld.MapHalf + 1f) * 0.5f * (Size - 1));
        int cy = Mathf.RoundToInt((world.z / RaskWorld.MapHalf + 1f) * 0.5f * (Size - 1));
        for (int dy = -radius; dy <= radius; dy++)
        {
            for (int dx = -radius; dx <= radius; dx++)
            {
                int x = cx + dx;
                int y = cy + dy;
                if (x < 0 || y < 0 || x >= Size || y >= Size) continue;
                pixels[y * Size + x] = color;
            }
        }
    }
}
