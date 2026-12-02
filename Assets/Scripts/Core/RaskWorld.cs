using UnityEngine;

// ثوابت و تابع ارتفاع جهان RASK (واحد: متر). معادل منطق world.gd در Godot.
public static class RaskWorld
{
    public const float MapHalf = 1500f;              // نقشه ۳ کیلومتری
    public static readonly Vector2 LakeCenter = new Vector2(-600f, 400f);
    public const float LakeRadius = 470f;
    public const float WaterLevel = -40f;
    public const float LakeFloor = -55f;

    public static float SmoothStep(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    // زمین صاف است؛ فقط گودی دریاچه و لبه‌ی ساحل ارتفاع را تغییر می‌دهند
    public static float HeightAt(float x, float z)
    {
        float d = Vector2.Distance(new Vector2(x, z), LakeCenter);
        float h = Mathf.Lerp(0f, LakeFloor, SmoothStep(470f, 380f, d));
        h = Mathf.Max(h, Mathf.Lerp(-100f, -30f, SmoothStep(400f, 470f, d)));
        return h;
    }

    // زاویه‌ی مرکز دریاچه به سمت مبدأ (نقطه‌ی شروع بازیکن)
    public static float BaseAngle()
    {
        Vector2 dir = (Vector2.zero - LakeCenter).normalized;
        return Mathf.Atan2(dir.y, dir.x);
    }

    public static Vector2 PointOnLake(float angleOffset, float distance)
    {
        float a = BaseAngle() + angleOffset;
        return LakeCenter + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * distance;
    }
}
