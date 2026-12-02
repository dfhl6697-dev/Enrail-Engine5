using System.Collections.Generic;
using UnityEngine;

// نقطه‌ی ورود صحنه Main: جهان، آب، سکو، قایق، کشتی، درخت، بازیکن و HUD را می‌سازد.
public class RaskBootstrap : MonoBehaviour
{
    async void Start()
    {
        QualityConfig.Apply();

        var grass = Resources.Load<Texture2D>("grass_ground");
        TerrainBuilder.Build(grass);
        WaterSurface.Create();
        CreateSun();

        // سکوی نفتی: مقیاس ۴۰ مثل Godot، پایه روی کف دریاچه
        OilRigInfo rigInfo = null;
        Transform rigTransform = null;
        Vector2 rigXZ = RaskWorld.LakeCenter + new Vector2(120f, -60f);
        float rigBase = RaskWorld.LakeFloor - 1f;
        GameObject rig = await ModelLoader.LoadAsync("oil_rig.gltf", "OilRig", null);
        if (rig != null)
        {
            rig.transform.localScale = Vector3.one * 40f;
            rig.transform.position = new Vector3(rigXZ.x, rigBase + 20f, rigXZ.y);
            ModelLoader.AddMeshColliders(rig);
            rigInfo = rig.AddComponent<OilRigInfo>();
            rigInfo.BaseY = rigBase;
            rigTransform = rig.transform;
        }

        // قایق و کشتی لب دریاچه
        var boats = new List<BoatController>();
        var boatGo = await ModelLoader.LoadAsync("boat.gltf", "Boat", null);
        if (boatGo != null)
        {
            boatGo.transform.localScale = Vector3.one * 6f;
            boatGo.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            Vector2 p = RaskWorld.PointOnLake(-0.45f, 400f);
            boatGo.transform.position = new Vector3(p.x, RaskWorld.WaterLevel + 0.35f, p.y);
            var boat = boatGo.AddComponent<BoatController>();
            boat.Kind = "boat";
            boat.MaxSpeed = 12f;
            boat.CockpitLocal = new Vector3(0f, 1.4f, 0.5f);
            boats.Add(boat);
        }

        var shipGo = await ModelLoader.LoadAsync("ship.gltf", "Ship", null);
        if (shipGo != null)
        {
            shipGo.transform.localScale = Vector3.one * 25f;
            shipGo.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            Vector2 p = RaskWorld.PointOnLake(0.6f, 395f);
            shipGo.transform.position = new Vector3(p.x, RaskWorld.WaterLevel + 1f, p.y);
            var ship = shipGo.AddComponent<BoatController>();
            ship.Kind = "ship";
            ship.MaxSpeed = 9f;
            ship.TurnRate = 25f;
            ship.CockpitLocal = new Vector3(0f, 5f, 0f);
            boats.Add(ship);
        }

        // درخت پیش‌فرض کنار نقطه‌ی شروع
        Vector2 spawn = RaskWorld.PointOnLake(0f, 520f);
        var treeGo = await ModelLoader.LoadAsync("pine_tree.gltf", "PineTree", null);
        if (treeGo != null)
        {
            treeGo.transform.localScale = new Vector3(3.2f, 6f, 3.2f);
            treeGo.transform.position = new Vector3(spawn.x + 14f, RaskWorld.HeightAt(spawn.x + 14f, spawn.y), spawn.y);
            ModelLoader.AddMeshColliders(treeGo);
        }

        // بازیکن اول‌شخص
        var playerGo = new GameObject("Player");
        playerGo.tag = "Player";
        var cc = playerGo.AddComponent<CharacterController>();
        var fpc = playerGo.AddComponent<FirstPersonController>();
        var stats = playerGo.AddComponent<PlayerStats>();
        var camGo = new GameObject("PlayerCamera");
        camGo.transform.SetParent(playerGo.transform, false);
        var cam = camGo.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 1500f;
        cam.fieldOfView = 75f;
        cam.clearFlags = CameraClearFlags.Skybox;
        fpc.Cam = cam;
        playerGo.transform.position = new Vector3(spawn.x, RaskWorld.HeightAt(spawn.x, spawn.y) + 1f, spawn.y);

        var interaction = playerGo.AddComponent<PlayerInteraction>();
        interaction.Init(fpc, cam, boats, rigInfo);

        RaskHUD.Create(interaction, stats, playerGo.transform, rigTransform, boats);
    }

    static void CreateSun()
    {
        var sunGo = new GameObject("Sun");
        sunGo.transform.rotation = Quaternion.Euler(-48f, -32f, 0f);
        var sun = sunGo.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.0f;
        sun.shadows = LightShadows.Soft;
    }
}
