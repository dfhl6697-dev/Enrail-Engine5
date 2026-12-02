using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// رابط کاربری موبایل: جوی‌استیک، نوار سلامتی/غذا/آب، دکمه‌ی اصلی، FPS، مینی‌مپ
public class RaskHUD : MonoBehaviour
{
    PlayerInteraction interaction;
    PlayerStats stats;
    RectTransform knob;
    Image healthFill, foodFill, waterFill;
    Text actionText, driveText, fpsText;
    GameObject actionButton, driveButton, exitButton;
    float fpsAccumulated;
    int fpsFrames;
    float fpsTimer;

    public static RaskHUD Create(PlayerInteraction interaction, PlayerStats stats, Transform player, Transform rig, List<BoatController> boats)
    {
        var go = new GameObject("RaskHUD");
        var hud = go.AddComponent<RaskHUD>();
        hud.interaction = interaction;
        hud.stats = stats;
        hud.Build(player, rig, boats);
        return hud;
    }

    void Build(Transform player, Transform rig, List<BoatController> boats)
    {
        var canvasGo = new GameObject("Canvas");
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(2400, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();
        RectTransform root = canvas.GetComponent<RectTransform>();

        Sprite circle = MakeCircleSprite();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // جوی‌استیک: پایه و دسته، پایین-چپ
        var baseImg = MakeImage(root, circle, new Color(1, 1, 1, 0.15f), new Vector2(0, 0), new Vector2(160, 160), new Vector2(160, 160));
        knob = MakeImage(root, circle, new Color(1, 1, 1, 0.5f), new Vector2(0, 0), new Vector2(60, 60), new Vector2(80, 80)).rectTransform;
        knob.SetParent(baseImg.rectTransform, false);
        knob.anchoredPosition = Vector2.zero;

        // نوارهای وضعیت، بالا-چپ
        healthFill = MakeBar(root, font, "HP", new Vector2(20, -20), new Color(0.85f, 0.2f, 0.2f));
        foodFill = MakeBar(root, font, "FOOD", new Vector2(20, -60), new Color(0.9f, 0.7f, 0.2f));
        waterFill = MakeBar(root, font, "WATER", new Vector2(20, -100), new Color(0.2f, 0.6f, 0.95f));

        // FPS
        fpsText = MakeText(root, font, "FPS", new Vector2(20, -140), TextAnchor.UpperLeft, 22);

        // دکمه‌های عملیات، پایین-راست
        actionButton = MakeButton(root, font, "ACTION", new Vector2(-20, 180), () => interaction.PressMain(), out actionText);
        driveButton = MakeButton(root, font, "DRIVE", new Vector2(-20, 280), () => interaction.ToggleDrive(), out driveText);
        exitButton = MakeButton(root, font, "EXIT", new Vector2(-20, 380), () => interaction.ExitBoat(), out _);

        var brake = MakeButton(root, font, "BRAKE", new Vector2(-220, 180), null, out _);
        AddPointerBrake(brake);

        MiniMap.Create(root, player, rig, boats);
    }

    void Update()
    {
        if (knob != null)
        {
            Vector2 center = TouchInput.MoveCenterPixels;
            Vector2 axis = TouchInput.MoveAxis;
            knob.anchoredPosition = axis * 60f;
        }
        if (stats != null)
        {
            healthFill.fillAmount = stats.Health / 100f;
            foodFill.fillAmount = stats.Food / 100f;
            waterFill.fillAmount = stats.Water / 100f;
        }

        string label = interaction.MainActionLabel();
        actionButton.SetActive(label != "");
        if (label != "") actionText.text = label;

        bool inBoat = interaction.Current == PlayerInteraction.State.InBoat;
        driveButton.SetActive(inBoat);
        exitButton.SetActive(inBoat);
        driveText.text = interaction.Driving ? "STOP" : "DRIVE";

        fpsAccumulated += Time.unscaledDeltaTime;
        fpsFrames++;
        fpsTimer += Time.unscaledDeltaTime;
        if (fpsTimer >= 0.5f)
        {
            fpsText.text = "FPS " + Mathf.RoundToInt(fpsFrames / fpsAccumulated);
            fpsAccumulated = 0f;
            fpsFrames = 0;
            fpsTimer = 0f;
        }
    }

    Image MakeImage(RectTransform parent, Sprite sprite, Color color, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var go = new GameObject("Image", typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        var rect = img.rectTransform;
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        return img;
    }

    Image MakeBar(RectTransform parent, Font font, string label, Vector2 pos, Color color)
    {
        var bg = MakeImage(parent, null, new Color(0, 0, 0, 0.45f), new Vector2(0, 1), pos + new Vector2(120, 0), new Vector2(220, 22));
        bg.rectTransform.pivot = new Vector2(0f, 0.5f);
        var fill = MakeImage(bg.rectTransform, null, color, new Vector2(0, 0.5f), Vector2.zero, new Vector2(220, 22));
        fill.rectTransform.pivot = new Vector2(0f, 0.5f);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillAmount = 1f;
        MakeText(parent, font, label, pos + new Vector2(20, 0), TextAnchor.MiddleLeft, 18);
        return fill;
    }

    Text MakeText(RectTransform parent, Font font, string value, Vector2 pos, TextAnchor anchor, int size)
    {
        var go = new GameObject("Text", typeof(Text));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<Text>();
        t.font = font;
        t.text = value;
        t.fontSize = size;
        t.alignment = anchor;
        t.color = Color.white;
        var rect = t.rectTransform;
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(200, 30);
        return t;
    }

    GameObject MakeButton(RectTransform parent, Font font, string label, Vector2 pos, UnityEngine.Events.UnityAction onClick, out Text text)
    {
        var go = new GameObject(label + "Button", typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.color = new Color(0, 0, 0, 0.45f);
        var rect = img.rectTransform;
        rect.anchorMin = new Vector2(1, 0);
        rect.anchorMax = new Vector2(1, 0);
        rect.pivot = new Vector2(1, 0);
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(180, 80);
        if (onClick != null) go.GetComponent<Button>().onClick.AddListener(onClick);

        var tGo = new GameObject("Label", typeof(Text));
        tGo.transform.SetParent(rect, false);
        text = tGo.GetComponent<Text>();
        text.font = font;
        text.text = label;
        text.fontSize = 26;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = Vector2.zero;
        text.rectTransform.offsetMax = Vector2.zero;
        return go;
    }

    // ترمز فقط هنگام نگه داشتن دکمه فعال است
    void AddPointerBrake(GameObject brake)
    {
        var trigger = brake.AddComponent<BrakeTrigger>();
        trigger.Owner = this;
    }

    public class BrakeTrigger : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler
    {
        public RaskHUD Owner;
        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) => TouchInput.Brake = true;
        public void OnPointerUp(UnityEngine.EventSystems.PointerEventData e) => TouchInput.Brake = false;
    }

    static Sprite MakeCircleSprite()
    {
        const int size = 128;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(size / 2f, size / 2f));
                tex.SetPixel(x, y, d < size / 2f - 2f ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}
