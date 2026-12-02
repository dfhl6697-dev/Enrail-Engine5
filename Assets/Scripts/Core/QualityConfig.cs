using UnityEngine;

// تنظیمات گرافیکی مناسب گوشه‌های میان‌رده (مثل POCO X3 NFC)
public static class QualityConfig
{
    public static void Apply()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        QualitySettings.shadowDistance = 60f;
        QualitySettings.shadows = ShadowQuality.HardOnly;
        QualitySettings.lodBias = 1.0f;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Input.multiTouchEnabled = true;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.0015f;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.45f, 0.5f, 0.55f);
    }
}
