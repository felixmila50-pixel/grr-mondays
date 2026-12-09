using UnityEngine;

// Utilidades compartidas para el soporte tactil.
public static class TouchInput
{
	// Ponlo en true para probar la interfaz tactil con el mouse en el Editor/PC.
	public static bool ForceTouchUI = false;

	public static bool IsMobile
	{
		get { return Application.isMobilePlatform || ForceTouchUI; }
	}

	private static float yawDegrees;

	public static void AddYaw(float degrees)
	{
		yawDegrees += degrees;
	}

	public static float ConsumeYaw()
	{
		float v = yawDegrees;
		yawDegrees = 0f;
		return v;
	}

	// En PC: clic izquierdo. En movil: el boton de accion.
	public static bool PrimaryDown()
	{
		if (IsMobile)
		{
			InputManager im = Singleton<InputManager>.Instance;
			return im != null && im.GetActionKeyDown(InputAction.Interact);
		}
		return Input.GetMouseButtonDown(0);
	}
}
