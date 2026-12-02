using UnityEngine;

// قایق یا کشتی روی آب: گاز و فرمان جداگانه، دنده عقب محدود، شناوری ساده.
public class BoatController : MonoBehaviour
{
    public string Kind = "boat";
    public float MaxSpeed = 12f;
    public float ReverseMaxSpeed = 3f;   // دنده عقب سرعت کمتری دارد
    public float Acceleration = 6f;
    public float TurnRate = 50f;         // درجه بر ثانیه
    public Vector3 CockpitLocal = new Vector3(0f, 1.4f, 0.5f);
    public float LakeLimit = 425f;       // شعاع مجاز از مرکز دریاچه (متر)
    public float FloatY = -40f;

    public bool Occupied;
    public bool Braking;

    float speed;
    float throttle;
    float steer;

    public void SetControls(float t, float s)
    {
        throttle = Mathf.Clamp(t, -0.5f, 1f);
        steer = Mathf.Clamp(s, -1f, 1f);
    }

    void Update()
    {
        float target = 0f;
        if (Occupied)
        {
            target = throttle >= 0f ? throttle * MaxSpeed : throttle * ReverseMaxSpeed;
        }
        if (Braking) target = 0f;

        speed = Mathf.MoveTowards(speed, target, Acceleration * Time.deltaTime);

        if (Mathf.Abs(speed) > 0.05f)
        {
            float turnFactor = Mathf.Clamp01(Mathf.Abs(speed) / MaxSpeed);
            // جلو: فرمان راست = چرخش راست؛ عقب: برعکس تا کنترل طبیعی بماند
            float direction = speed >= 0f ? 1f : -1f;
            transform.Rotate(0f, steer * TurnRate * turnFactor * direction * Time.deltaTime, 0f);
        }

        Vector3 forward = transform.forward;
        forward.y = 0f;
        Vector3 next = transform.position + forward.normalized * speed * Time.deltaTime;

        Vector2 flat = new Vector2(next.x - RaskWorld.LakeCenter.x, next.z - RaskWorld.LakeCenter.y);
        if (flat.magnitude < LakeLimit)
        {
            transform.position = next;
        }
        else
        {
            speed = 0f;
        }

        float bob = Mathf.Sin(Time.time * 1.3f) * 0.15f + Mathf.Sin(Time.time * 0.7f + 1f) * 0.1f;
        transform.position = new Vector3(transform.position.x, FloatY + bob, transform.position.z);
    }

    public Vector3 CockpitWorldPosition => transform.TransformPoint(CockpitLocal);
    public float CurrentSpeed => Mathf.Abs(speed);
}
