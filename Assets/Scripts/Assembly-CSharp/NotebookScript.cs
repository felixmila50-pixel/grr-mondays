using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-1000)]
public class TouchControls : MonoBehaviour
{
    private class Btn
    {
        public string label;
        public bool hasAction;
        public InputAction action;
        public Action onTap;
        public Func<bool> visible;
        public bool round = true;
        public Vector2 center;
        public Vector2 half;
        public int finger = -1;
        public bool held;
        public Image img;
        public Text txt;
        public Sprite normalSprite;
        public Sprite heldSprite;
    }

    private const float LookDegreesPerPixel = 0.12f;
    private const float JoyDeadzone = 0.3f;

    private readonly List<Btn> gameBtns = new List<Btn>();
    private readonly List<Btn> pauseBtns = new List<Btn>();
    private readonly List<Btn> mathBtns = new List<Btn>();
    private readonly List<Btn> allBtns = new List<Btn>();

    private Canvas canvas;
    private Sprite circleSprite;
    private Sprite squareSprite;
    private Sprite btnSprite;
    private Sprite btnHeldSprite;
    private Font font;
    private Image joyBase;
    private Image joyKnob;

    private GameControllerScript gc;
    private MathGameScript math;
    private float findTimer;

    private int joyFinger = -1;
    private Vector2 joyOrigin;
    private Vector2 joyVec;
    private Vector2 joyHome;
    private int lookFinger = -1;
    private readonly int[] slotFinger = new int[3] { -1, -1, -1 };
    private readonly bool[] slotHeld = new bool[3];

    private bool showGame;
    private bool showPause;
    private bool showMath;
    private int lastW;
    private int lastH;
    private Rect lastSafe;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
        if (!TouchInput.IsMobile || UnityEngine.Object.FindObjectOfType<TouchControls>() != null)
        {
            return;
        }
        GameObject go = new GameObject("TouchControls");
        UnityEngine.Object.DontDestroyOnLoad(go);
        go.AddComponent<TouchControls>();
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        Screen.orientation = ScreenOrientation.AutoRotation;
    }

    private void Awake()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        circleSprite = MakeCircleSprite();
        squareSprite = MakeSquareSprite();
        btnSprite = LoadSprite("Button");
        btnHeldSprite = LoadSprite("ButtonInUse");
        BuildCanvas();
        BuildButtons();
    }

    private static Sprite MakeCircleSprite()
    {
        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float r = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                float a = Mathf.Clamp01((r - 1f - d) * 1.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        tex.filterMode = FilterMode.Bilinear;
        return Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    private static Sprite LoadSprite(string name)
    {
        Texture2D t = Resources.Load<Texture2D>("TouchButtons/" + name);
        if (t == null)
        {
            return null;
        }
        t.filterMode = FilterMode.Bilinear;
        return Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 100f);
    }

    private void Skin(Btn b, string iconName, float iconScale)
    {
        if (btnSprite == null || btnHeldSprite == null)
        {
            return;
        }
        b.normalSprite = btnSprite;
        b.heldSprite = btnHeldSprite;
        Sprite icon = (iconName != null) ? LoadSprite(iconName) : null;
        if (icon == null)
        {
            return;
        }
        Image ic = MakeImage("Icon", icon);
        ic.transform.SetParent(b.img.transform, false);
        ic.preserveAspect = true;
        RectTransform r = ic.rectTransform;
        r.anchorMin = new Vector2(0.5f - iconScale * 0.5f, 0.5f - iconScale * 0.5f);
        r.anchorMax = new Vector2(0.5f + iconScale * 0.5f, 0.5f + iconScale * 0.5f);
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
        b.txt.enabled = false;
    }

    private static Sprite MakeSquareSprite()
    {
        Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        for (int y = 0; y < 4; y++)
        {
            for (int x = 0; x < 4; x++)
            {
                tex.SetPixel(x, y, Color.white);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 100f);
    }

    private void BuildCanvas()
    {
        GameObject cg = new GameObject("TouchCanvas");
        cg.transform.SetParent(base.transform, false);
        canvas = cg.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;
        joyBase = MakeImage("JoyBase", circleSprite);
        joyKnob = MakeImage("JoyKnob", circleSprite);
    }

    private Image MakeImage(string name, Sprite sprite)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(canvas.transform, false);
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        RectTransform rt = img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.zero;
        rt.pivot = new Vector2(0.5f, 0.5f);
        return img;
    }

    private Btn Add(List<Btn> list, string label, Func<bool> visible, bool round)
    {
        Btn b = new Btn();
        b.label = label;
        b.visible = visible;
        b.round = round;
        b.img = MakeImage("Btn_" + label, round ? circleSprite : squareSprite);
        GameObject tg = new GameObject("Label");
        tg.transform.SetParent(b.img.transform, false);
        b.txt = tg.AddComponent<Text>();
        b.txt.font = font;
        b.txt.text = label;
        b.txt.alignment = TextAnchor.MiddleCenter;
        b.txt.color = Color.white;
        b.txt.raycastTarget = false;
        b.txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        b.txt.verticalOverflow = VerticalWrapMode.Overflow;
        RectTransform trt = b.txt.rectTransform;
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;
        list.Add(b);
        allBtns.Add(b);
        return b;
    }

    private Btn ActionBtn(string label, InputAction action, Func<bool> visible)
    {
        Btn b = Add(gameBtns, label, visible, true);
        b.hasAction = true;
        b.action = action;
        return b;
    }

    private void BuildButtons()
    {
        Func<bool> always = () => true;
        Skin(ActionBtn("USE", InputAction.Interact, always), "PickUp", 0.7f);
        Skin(ActionBtn("RUN", InputAction.Run, always), "RunSprite", 0.7f);
        Skin(ActionBtn("ITEM", InputAction.UseItem, always), "ItemButton", 0.8f);
        Skin(ActionBtn("BACK", InputAction.LookBehind, always), "Mirror", 0.8f);
        Skin(ActionBtn("JUMP", InputAction.Jump, () => gc != null && gc.player != null && gc.player.jumpRope), null, 0f);
        Skin(ActionBtn("PAUSE", InputAction.PauseOrCancel, always), "Pause", 0.55f);

        string[] keys = new string[12] { "7", "8", "9", "4", "5", "6", "1", "2", "3", "-", "0", "C" };
        for (int i = 0; i < keys.Length; i++)
        {
            string k = keys[i];
            Btn b = Add(mathBtns, k, () => true, false);
            int value = (k == "-") ? (-1) : ((k == "C") ? (-2) : int.Parse(k));
            b.onTap = delegate
            {
                if (math != null)
                {
                    math.ButtonPress(value);
                }
            };
        }
        Btn enter = Add(mathBtns, "ENTER", () => true, false);
        enter.onTap = delegate
        {
            if (math != null)
            {
                math.SubmitFromTouch();
            }
        };
    }

    private static void Place(Btn b, float x, float y, float rx, float ry)
    {
        b.center = new Vector2(x, y);
        b.half = new Vector2(rx, ry);
    }

    private void Layout()
    {
        Rect sa = Screen.safeArea;
        float L = sa.xMin;
        float R = sa.xMax;
        float B = sa.yMin;
        float T = sa.yMax;
        float u = Mathf.Min(R - L, T - B);
        foreach (Btn b in gameBtns)
        {
            switch (b.label)
            {
            case "USE":
                Place(b, R - 0.17f * u, B + 0.18f * u, 0.12f * u, 0.12f * u);
                break;
            case "RUN":
                Place(b, R - 0.43f * u, B + 0.12f * u, 0.09f * u, 0.09f * u);
                break;
            case "ITEM":
                Place(b, R - 0.12f * u, B + 0.46f * u, 0.085f * u, 0.085f * u);
                break;
            case "BACK":
                Place(b, R - 0.38f * u, B + 0.34f * u, 0.07f * u, 0.07f * u);
                break;
            case "PAUSE":
                Place(b, R - 0.07f * u, T - 0.07f * u, 0.05f * u, 0.05f * u);
                break;
            case "JUMP":
                Place(b, R - 0.14f * u, B + 0.68f * u, 0.08f * u, 0.08f * u);
                break;
            }
        }

        float cell = 0.135f * u;
        float gx = R - 0.28f * u;
        float gy = B + 0.10f * u + cell * 4.5f;
        for (int i = 0; i < 12; i++)
        {
            int col = i % 3;
            int row = i / 3;
            Place(mathBtns[i], gx + (col - 1) * cell, gy - row * cell, cell * 0.46f, cell * 0.46f);
        }
        Place(mathBtns[12], gx, gy - 4 * cell, cell * 1.46f, cell * 0.46f);

        foreach (Btn b in allBtns)
        {
            b.img.rectTransform.anchoredPosition = b.center;
            b.img.rectTransform.sizeDelta = b.half * 2f;
            b.txt.fontSize = Mathf.Max(10, (int)(Mathf.Min(b.half.x, b.half.y) * (b.label.Length > 3 ? 0.55f : 0.85f)));
        }
        float jr = 0.14f * u;
        joyBase.rectTransform.sizeDelta = new Vector2(jr * 2f, jr * 2f);
        joyKnob.rectTransform.sizeDelta = new Vector2(jr * 0.9f, jr * 0.9f);
        joyHome = new Vector2(L + 0.22f * u, B + 0.22f * u);
        lastW = Screen.width;
        lastH = Screen.height;
        lastSafe = sa;
    }

    private static bool Hit(Btn b, Vector2 p)
    {
        Vector2 d = p - b.center;
        if (b.round)
        {
            return d.sqrMagnitude <= b.half.x * b.half.x * 1.2f;
        }
        return Mathf.Abs(d.x) <= b.half.x && Mathf.Abs(d.y) <= b.half.y;
    }

    private void FindTargets()
    {
        findTimer -= Time.unscaledDeltaTime;
        if (findTimer > 0f)
        {
            return;
        }
        findTimer = 0.5f;
        if (gc == null)
        {
            gc = UnityEngine.Object.FindObjectOfType<GameControllerScript>();
        }
        if (math == null)
        {
            math = UnityEngine.Object.FindObjectOfType<MathGameScript>(true);
        }
    }

    private void Update()
    {
        if (Screen.width != lastW || Screen.height != lastH || Screen.safeArea != lastSafe)
        {
            Layout();
        }
        FindTargets();

        bool mathOn = math != null && math.KeypadVisible;
        bool paused = gc != null && gc.IsPaused;
        bool game = gc != null && !paused && !mathOn && Time.timeScale > 0f;
        bool stateChanged = (game != showGame) || (paused != showPause) || (mathOn != showMath);
        showGame = game;
        showPause = paused;
        showMath = mathOn;
        if (stateChanged)
        {
            ReleaseAll();
        }

        foreach (Touch t in Input.touches)
        {
            switch (t.phase)
            {
            case TouchPhase.Began:
                OnBegan(t);
                break;
            case TouchPhase.Moved:
            case TouchPhase.Stationary:
                OnHeld(t);
                break;
            case TouchPhase.Ended:
            case TouchPhase.Canceled:
                OnEnded(t.fingerId);
                break;
            }
        }

        ApplyToInputManager();
        UpdateVisuals();
    }

    private void OnBegan(Touch t)
    {
        Vector2 p = t.position;
        List<Btn> active = showPause ? pauseBtns : (showMath ? mathBtns : (showGame ? gameBtns : null));
        if (active == null)
        {
            return;
        }
        foreach (Btn b in active)
        {
            if (b.visible() && Hit(b, p))
            {
                b.finger = t.fingerId;
                b.held = true;
                if (b.onTap != null)
                {
                    b.onTap();
                }
                return;
            }
        }
        if (!showGame)
        {
            return;
        }
        if (TrySlotTap(t))
        {
            return;
        }
        float W = Screen.width;
        float H = Screen.height;
        if (joyFinger < 0 && p.x < W * 0.45f && p.y < H * 0.85f)
        {
            joyFinger = t.fingerId;
            joyOrigin = p;
            joyVec = Vector2.zero;
        }
        else if (lookFinger < 0 && p.x > W * 0.3f)
        {
            lookFinger = t.fingerId;
        }
    }

    private bool TrySlotTap(Touch t)
    {
        if (gc == null || gc.itemSlot == null)
        {
            return false;
        }
        for (int i = 0; i < gc.itemSlot.Length && i < 3; i++)
        {
            RawImage img = gc.itemSlot[i];
            if (img == null || !img.gameObject.activeInHierarchy)
            {
                continue;
            }
            Canvas c = img.canvas;
            Camera cam = (c != null && c.renderMode != RenderMode.ScreenSpaceOverlay) ? c.worldCamera : null;
            if (RectTransformUtility.RectangleContainsScreenPoint(img.rectTransform, t.position, cam))
            {
                slotFinger[i] = t.fingerId;
                slotHeld[i] = true;
                return true;
            }
        }
        return false;
    }

    private void OnHeld(Touch t)
    {
        if (t.fingerId == joyFinger)
        {
            float radius = 0.12f * Mathf.Min(Screen.width, Screen.height);
            Vector2 delta = t.position - joyOrigin;
            if (delta.magnitude > radius)
            {
                joyOrigin = t.position - delta.normalized * radius;
                delta = t.position - joyOrigin;
            }
            joyVec = delta / radius;
        }
        else if (t.fingerId == lookFinger && showGame)
        {
            TouchInput.AddYaw(t.deltaPosition.x * LookDegreesPerPixel);
        }
    }

    private void OnEnded(int fingerId)
    {
        foreach (Btn b in allBtns)
        {
            if (b.finger == fingerId)
            {
                b.finger = -1;
                b.held = false;
            }
        }
        for (int i = 0; i < 3; i++)
        {
            if (slotFinger[i] == fingerId)
            {
                slotFinger[i] = -1;
                slotHeld[i] = false;
            }
        }
        if (fingerId == joyFinger)
        {
            joyFinger = -1;
            joyVec = Vector2.zero;
        }
        if (fingerId == lookFinger)
        {
            lookFinger = -1;
        }
    }

    private void ReleaseAll()
    {
        foreach (Btn b in allBtns)
        {
            b.finger = -1;
            b.held = false;
        }
        joyFinger = -1;
        lookFinger = -1;
        joyVec = Vector2.zero;
        for (int i = 0; i < 3; i++)
        {
            slotFinger[i] = -1;
            slotHeld[i] = false;
        }
        TouchInput.ConsumeYaw();
    }

    private void ApplyToInputManager()
    {
        InputManager im = Singleton<InputManager>.Instance;
        if (im == null)
        {
            return;
        }
        foreach (Btn b in gameBtns)
        {
            im.SetTouchAction(b.action, showGame && b.held);
        }
        im.SetTouchAction(InputAction.Slot0, showGame && slotHeld[0]);
        im.SetTouchAction(InputAction.Slot1, showGame && slotHeld[1]);
        im.SetTouchAction(InputAction.Slot2, showGame && slotHeld[2]);
        bool g = showGame && joyFinger >= 0;
        im.SetTouchAction(InputAction.MoveForward, g && joyVec.y > JoyDeadzone);
        im.SetTouchAction(InputAction.MoveBackward, g && joyVec.y < -JoyDeadzone);
        im.SetTouchAction(InputAction.MoveRight, g && joyVec.x > JoyDeadzone);
        im.SetTouchAction(InputAction.MoveLeft, g && joyVec.x < -JoyDeadzone);
    }

    private void UpdateVisuals()
    {
        float u = Mathf.Min(Screen.width, Screen.height);
        foreach (Btn b in allBtns)
        {
            bool vis = false;
            if (gameBtns.Contains(b))
            {
                vis = showGame && b.visible();
            }
            else if (pauseBtns.Contains(b))
            {
                vis = showPause;
            }
            else
            {
                vis = showMath;
            }
            b.img.gameObject.SetActive(vis);
            if (vis)
            {
                if (b.normalSprite != null)
                {
                    b.img.sprite = b.held ? b.heldSprite : b.normalSprite;
                    b.img.color = new Color(1f, 1f, 1f, b.held ? 0.95f : 0.8f);
                }
                else
                {
                    float a = b.held ? 0.65f : 0.32f;
                    b.img.color = new Color(0.1f, 0.1f, 0.1f, a);
                }
            }
        }
        bool joyVisible = showGame;
        joyBase.gameObject.SetActive(joyVisible);
        joyKnob.gameObject.SetActive(joyVisible);
        if (joyVisible)
        {
            Vector2 center = (joyFinger >= 0) ? joyOrigin : joyHome;
            joyBase.rectTransform.anchoredPosition = center;
            joyBase.color = new Color(1f, 1f, 1f, joyFinger >= 0 ? 0.22f : 0.12f);
            joyKnob.rectTransform.anchoredPosition = center + joyVec * (0.12f * u);
            joyKnob.color = new Color(1f, 1f, 1f, joyFinger >= 0 ? 0.45f : 0.2f);
        }
    }
}
