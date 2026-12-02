using System.Collections.Generic;
using UnityEngine;

// سوار شدن، رانندگی، نمای داخل قایق، خروج، و بالا رفتن از سکوی نفتی
public class PlayerInteraction : MonoBehaviour
{
    public const float BoardRange = 70f;
    public const float ClimbRange = 30f;
    public const float ClimbSpeed = 7f;

    public enum State { OnFoot, InBoat }

    public State Current { get; private set; } = State.OnFoot;
    public bool Driving { get; private set; }

    FirstPersonController fpc;
    Camera cam;
    List<BoatController> boats;
    OilRigInfo rig;

    BoatController boat;
    float viewYaw;
    float viewPitch;

    bool climbing;
    Vector3 climbTarget;

    public void Init(FirstPersonController controller, Camera playerCamera, List<BoatController> boatList, OilRigInfo rigInfo)
    {
        fpc = controller;
        cam = playerCamera;
        boats = boatList;
        rig = rigInfo;
    }

    // متن دکمه‌ی اصلی که الان کاربرد دارد
    public string MainActionLabel()
    {
        if (climbing) return "";
        if (Current == State.OnFoot)
        {
            if (NearestBoat() != null) return "BOARD";
            if (CanClimb()) return "CLIMB";
            return "";
        }
        return CanClimb() ? "CLIMB" : "";
    }

    public void PressMain()
    {
        string label = MainActionLabel();
        if (label == "BOARD") Board();
        else if (label == "CLIMB") StartClimb();
    }

    public void ToggleDrive()
    {
        if (Current != State.InBoat || boat == null) return;
        Driving = !Driving;
        boat.Braking = false;
    }

    public void ExitBoat()
    {
        if (Current != State.InBoat || boat == null) return;
        if (!FindLandPoint(boat.transform.position, out Vector3 land)) return;

        boat.Occupied = false;
        boat.SetControls(0f, 0f);
        Driving = false;
        Current = State.OnFoot;
        fpc.InputEnabled = true;
        fpc.Teleport(land);
        boat = null;
    }

    void Board()
    {
        BoatController b = NearestBoat();
        if (b == null) return;
        boat = b;
        b.Occupied = true;
        Current = State.InBoat;
        Driving = false;
        fpc.InputEnabled = false;
        viewYaw = 0f;
        viewPitch = -5f;
    }

    void Update()
    {
        if (climbing)
        {
            Vector3 to = climbTarget - fpc.transform.position;
            float step = ClimbSpeed * Time.deltaTime;
            if (to.magnitude <= step)
            {
                fpc.Teleport(climbTarget);
                climbing = false;
                fpc.InputEnabled = true;
            }
            else
            {
                fpc.Teleport(fpc.transform.position + to.normalized * step);
            }
            return;
        }

        if (Current != State.InBoat || boat == null) return;

        // در قایق: جوی‌استیک گاز و فرمان؛ نگاه با لمس
        Vector2 mv = TouchInput.MoveAxis;
        if (mv.sqrMagnitude < 0.01f)
        {
            mv = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        }
        if (Driving)
        {
            boat.SetControls(mv.y, mv.x);
            boat.Braking = TouchInput.Brake;
        }
        else
        {
            boat.SetControls(0f, 0f);
        }

        viewYaw += TouchInput.LookDelta.x * 0.15f;
        viewPitch = Mathf.Clamp(viewPitch - TouchInput.LookDelta.y * 0.15f, -60f, 60f);
    }

    void LateUpdate()
    {
        if (Current != State.InBoat || boat == null || cam == null) return;

        if (Driving)
        {
            // نمای سوم‌شخص هنگام رانندگی
            Vector3 target = boat.transform.position + Vector3.up * 2.5f;
            Vector3 back = -boat.transform.forward * 12f + Vector3.up * 5f;
            cam.transform.position = target + back;
            cam.transform.LookAt(target);
        }
        else
        {
            // نمای اول‌شخص داخل قایق
            cam.transform.position = boat.CockpitWorldPosition;
            cam.transform.rotation = boat.transform.rotation * Quaternion.Euler(viewPitch, viewYaw, 0f);
        }
    }

    BoatController NearestBoat()
    {
        BoatController best = null;
        float bestDistance = BoardRange;
        if (boats == null) return null;
        foreach (BoatController b in boats)
        {
            if (b.Occupied) continue;
            float d = Vector3.Distance(transform.position, b.transform.position);
            if (d < bestDistance)
            {
                bestDistance = d;
                best = b;
            }
        }
        return best;
    }

    bool CanClimb()
    {
        if (rig == null) return false;
        Vector2 a = new Vector2(transform.position.x, transform.position.z);
        Vector2 b = new Vector2(rig.transform.position.x, rig.transform.position.z);
        return Vector2.Distance(a, b) < ClimbRange && !rig.IsOnDeck(transform.position);
    }

    void StartClimb()
    {
        if (!CanClimb()) return;
        if (Current == State.InBoat && boat != null)
        {
            boat.Occupied = false;
            boat.SetControls(0f, 0f);
            Driving = false;
            Current = State.OnFoot;
            boat = null;
        }
        if (rig.TryFindDeck(out Vector3 deck))
        {
            climbTarget = deck + Vector3.up * 1f;
            climbing = true;
            fpc.InputEnabled = false;
        }
    }

    bool FindLandPoint(Vector3 center, out Vector3 point)
    {
        for (float r = 5f; r <= 70f; r += 5f)
        {
            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI * 2f / 16f;
                float x = center.x + Mathf.Cos(a) * r;
                float z = center.z + Mathf.Sin(a) * r;
                float h = RaskWorld.HeightAt(x, z);
                if (h > RaskWorld.WaterLevel + 1.5f)
                {
                    point = new Vector3(x, h + 0.9f, z);
                    return true;
                }
            }
        }
        point = Vector3.zero;
        return false;
    }
}
