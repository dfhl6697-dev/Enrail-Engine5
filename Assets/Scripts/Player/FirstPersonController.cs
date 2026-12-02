using UnityEngine;

// کنترل اول‌شخص: حرکت با CharacterController، چرخش دوربین با لمس، پرش با فاصله.
[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    public Camera Cam;
    public float WalkSpeed = 6f;
    public float Gravity = -22f;
    public float JumpSpeed = 6.5f;
    public float LookSensitivity = 0.15f;
    public float EyeHeight = 1.6f;
    public bool InputEnabled = true;

    CharacterController cc;
    float yaw;
    float pitch;
    float verticalVelocity;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.42f;
        cc.center = new Vector3(0f, 0.9f, 0f);
        cc.stepOffset = 0.4f;
        yaw = transform.eulerAngles.y;
    }

    void Update()
    {
        // ورودی لمسی همیشه پردازش می‌شود (حتی وقتی در قایق هستیم)
        TouchInput.Update();

        if (!InputEnabled)
        {
            return;
        }

        yaw += TouchInput.LookDelta.x * LookSensitivity;
        pitch = Mathf.Clamp(pitch - TouchInput.LookDelta.y * LookSensitivity, -80f, 80f);
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        if (Cam != null)
        {
            Cam.transform.localPosition = new Vector3(0f, EyeHeight, 0f);
            Cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        Vector2 input = TouchInput.MoveAxis;
        if (input.sqrMagnitude < 0.01f)
        {
            input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        }
        input = Vector2.ClampMagnitude(input, 1f);

        if (cc.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        if (cc.isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            verticalVelocity = JumpSpeed;
        }
        verticalVelocity += Gravity * Time.deltaTime;

        Vector3 move = (transform.forward * input.y + transform.right * input.x) * WalkSpeed;
        move.y = verticalVelocity;
        cc.Move(move * Time.deltaTime);
    }

    // جابه‌جایی مستقیم (برای خروج از قایق یا بالا رفتن)
    public void Teleport(Vector3 position)
    {
        cc.enabled = false;
        transform.position = position;
        cc.enabled = true;
        verticalVelocity = 0f;
    }

    public float CurrentSpeed => new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
}
