using UnityEngine;

public static class TouchInput
{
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

	public static bool PrimaryDown()
	{
		InputManager im = Singleton<InputManager>.Instance;
		return im != null && im.GetActionKeyDown(InputAction.Interact);
	}
}
