using UnityEngine;

// ورودی لمسی: جوی‌استیک (نیمه‌ی چپ) و چرخش دوربین (نیمه‌ی راست).
// فقط در FirstPersonController.Update فراخوانی می‌شود تا یک‌بار در هر فریم اجرا شود.
public static class TouchInput
{
    public static Vector2 MoveAxis;   // X راست، Y جلو؛ بازه ۱- تا ۱
    public static Vector2 LookDelta;  // جابه‌جایی انگشت در نیمه‌ی راست (پیکسل)
    public static bool Brake;         // دکمه‌ی ترمز (از HUD)

    static int moveFinger = -1;
    static int lookFinger = -1;
    static Vector2 moveCenter;
    static float moveRadius;

    public static void Update()
    {
        MoveAxis = Vector2.zero;
        LookDelta = Vector2.zero;
        float w = Screen.width;
        float h = Screen.height;
        moveRadius = h * 0.08f;
        moveCenter = new Vector2(moveRadius * 1.6f, moveRadius * 1.6f);

        foreach (Touch t in Input.touches)
        {
            switch (t.phase)
            {
                case TouchPhase.Began:
                    if (t.position.x < w * 0.48f && moveFinger == -1)
                        moveFinger = t.fingerId;
                    else if (t.position.x >= w * 0.48f && lookFinger == -1)
                        lookFinger = t.fingerId;
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (t.fingerId == moveFinger) moveFinger = -1;
                    if (t.fingerId == lookFinger) lookFinger = -1;
                    break;

                default: // Moved / Stationary
                    if (t.fingerId == moveFinger)
                    {
                        Vector2 d = (t.position - moveCenter) / moveRadius;
                        MoveAxis = Vector2.ClampMagnitude(d, 1f);
                    }
                    else if (t.fingerId == lookFinger)
                    {
                        LookDelta += t.deltaPosition;
                    }
                    break;
            }
        }
    }

    public static Vector2 MoveCenterPixels => moveCenter;
    public static float MoveRadiusPixels => moveRadius;
}
