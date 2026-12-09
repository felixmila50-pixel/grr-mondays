using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Controles tactiles creados por codigo: joystick flotante (izquierda), mirar arrastrando (derecha),
// botones de accion, ranuras de items, pausa y teclado numerico para el juego de mates.
// No hace falta agregarlo a ninguna escena: se crea solo en Android/iOS.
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
	private Font font;
	private Image joyBase;
	private Image joyKnob;

	private GameControllerScript gc;
	private MathGameScript math;
	private float findTimer;

	private int joyFinger = -1;
	private Vector2 joyOrigin;
	private Vector2 joyVec;
	private int lookFinger = -1;

	private bool showGame;
	private bool showPause;
	private bool showMath;
	private int lastW;
	private int lastH;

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
		BuildCanvas();
		BuildButtons();
	}

	// ---------- construccion ----------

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
		// Cada boton se identifica por su nombre en Layout().
		ActionBtn("USAR", InputAction.Interact, always);
		ActionBtn("CORRER", InputAction.Run, always);
		ActionBtn("ITEM", InputAction.UseItem, always);
		ActionBtn("ATRAS", InputAction.LookBehind, always);
		ActionBtn("SALTAR", InputAction.Jump, () => gc != null && gc.player != null && gc.player.jumpRope);
		ActionBtn("1", InputAction.Slot0, always);
		ActionBtn("2", InputAction.Slot1, always);
		ActionBtn("3", InputAction.Slot2, always);
		ActionBtn("II", InputAction.PauseOrCancel, always);

		Btn cont = Add(pauseBtns, "CONTINUAR", () => true, false);
		cont.onTap = delegate
		{
			if (gc != null)
			{
				gc.UnpauseGame();
			}
		};
		Btn exit = Add(pauseBtns, "SALIR", () => true, false);
		exit.onTap = delegate
		{
			if (gc != null)
			{
				gc.ExitGame();
			}
		};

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

	// ---------- layout ----------

	private static void Place(Btn b, float x, float y, float rx, float ry)
	{
		b.center = new Vector2(x, y);
		b.half = new Vector2(rx, ry);
	}

	private void Layout()
	{
		float W = Screen.width;
		float H = Screen.height;
		float u = Mathf.Min(W, H);
		foreach (Btn b in gameBtns)
		{
			switch (b.label)
			{
			case "USAR":
				Place(b, W - 0.17f * u, 0.18f * u, 0.12f * u, 0.12f * u);
				break;
			case "CORRER":
				Place(b, W - 0.43f * u, 0.12f * u, 0.09f * u, 0.09f * u);
				break;
			case "ITEM":
				Place(b, W - 0.12f * u, 0.46f * u, 0.085f * u, 0.085f * u);
				break;
			case "ATRAS":
				Place(b, W - 0.38f * u, 0.34f * u, 0.07f * u, 0.07f * u);
				break;
			case "SALTAR":
				Place(b, W - 0.14f * u, 0.68f * u, 0.08f * u, 0.08f * u);
				break;
			case "1":
				Place(b, W * 0.5f - 0.14f * u, H - 0.08f * u, 0.055f * u, 0.055f * u);
				break;
			case "2":
				Place(b, W * 0.5f, H - 0.08f * u, 0.055f * u, 0.055f * u);
				break;
			case "3":
				Place(b, W * 0.5f + 0.14f * u, H - 0.08f * u, 0.055f * u, 0.055f * u);
				break;
			case "II":
				Place(b, W - 0.07f * u, H - 0.07f * u, 0.05f * u, 0.05f * u);
				break;
			}
		}
		pauseBtns[0].center = new Vector2(W * 0.5f, H * 0.5f + 0.12f * u);
		pauseBtns[0].half = new Vector2(0.30f * u, 0.08f * u);
		pauseBtns[1].center = new Vector2(W * 0.5f, H * 0.5f - 0.08f * u);
		pauseBtns[1].half = new Vector2(0.30f * u, 0.08f * u);

		// teclado numerico: 3 columnas x 4 filas + ENTER, pegado a la derecha
		float cell = 0.135f * u;
		float gx = W - 0.28f * u;
		float gy = 0.10f * u + cell * 4.5f;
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
		lastW = Screen.width;
		lastH = Screen.height;
	}

	// ---------- logica ----------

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
		if (Screen.width != lastW || Screen.height != lastH)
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
				float a = b.held ? 0.65f : 0.32f;
				b.img.color = new Color(0.1f, 0.1f, 0.1f, a);
			}
		}
		bool joyVisible = showGame;
		joyBase.gameObject.SetActive(joyVisible);
		joyKnob.gameObject.SetActive(joyVisible);
		if (joyVisible)
		{
			Vector2 center = (joyFinger >= 0) ? joyOrigin : new Vector2(0.22f * u, 0.22f * u);
			joyBase.rectTransform.anchoredPosition = center;
			joyBase.color = new Color(1f, 1f, 1f, joyFinger >= 0 ? 0.22f : 0.12f);
			joyKnob.rectTransform.anchoredPosition = center + joyVec * (0.12f * u);
			joyKnob.color = new Color(1f, 1f, 1f, joyFinger >= 0 ? 0.45f : 0.2f);
		}
	}
}
