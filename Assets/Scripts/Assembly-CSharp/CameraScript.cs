using UnityEngine;

public class CameraScript : MonoBehaviour
{
	public enum CameraSystemType
	{
		Default = 0,
		Smooth = 1,
		Walking = 2,
		Running = 3,
		LookingAround = 4,
		Leaning = 5,
		Glitch = 6,
		Stargazing = 7,
		Bounce = 8,
		HeavyWeight = 9
	}

	[Header("Baldi Proximity Shake")]
	public bool baldiProximityShake;

	public float maxShakeDistance = 80f;

	public float minShakeDistance = 10f;

	public float maxShakePosition = 0.25f;

	public float maxShakeRotation = 3.5f;

	[Header("Target References")]
	public GameObject player;

	public PlayerScript ps;

	public Transform baldi;

	public Vector3 BaldiOffset;

	[Header("Movement Mode Selection")]
	public CameraSystemType cameraSystem = CameraSystemType.Walking;

	[Header("Walking & Running Adjustments")]
	public float positionSmoothTime = 0.05f;

	public float rotationSmoothSpeed = 15f;

	public float swaySpeed = 12f;

	public float swayAmountX = 0.08f;

	public float swayAmountY = 0.05f;

	public float tiltAmount = 2.5f;

	public float stepLeanAmount = 1.5f;

	public float leanSmoothSpeed = 8f;

	[Header("Sprint FOV Settings")]
	public float sprintFovTarget = 95f;

	public float fovChangeSpeed = 8f;

	[Header("Jump Rope Configuration")]
	public float initVelocity;

	public float velocity;

	public float gravity;

	public float jumpHeight;

	public Vector3 jumpHeightV3;

	[Header("Technical Offsets")]
	public Vector3 offset;

	private int lookBehind;

	private Vector3 posVelocity;

	private float stepTimer;

	private float currentLeanAngle;

	private Vector3 lastPlayerPosition;

	private Camera localCamera;

	private float originalFov;

	private float waveTimer;

	private float bounceTimer;

	private void Start()
	{
		localCamera = GetComponent<Camera>();
		if (localCamera != null)
		{
			originalFov = localCamera.fieldOfView;
		}
		offset = base.transform.position - player.transform.position;
		if (player != null)
		{
			lastPlayerPosition = player.transform.position;
		}
	}

	private void Update()
	{
		if (ps.jumpRope)
		{
			velocity -= gravity * Time.deltaTime;
			jumpHeight += velocity * Time.deltaTime;
			if (jumpHeight <= 0f)
			{
				jumpHeight = 0f;
				if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Jump))
				{
					velocity = initVelocity;
				}
			}
			jumpHeightV3 = new Vector3(0f, jumpHeight, 0f);
		}
		else if (Singleton<InputManager>.Instance.GetActionKey(InputAction.LookBehind))
		{
			lookBehind = 180;
		}
		else
		{
			lookBehind = 0;
		}
	}

	private void LateUpdate()
	{
		if (player == null || ps == null)
		{
			return;
		}
		if (Time.deltaTime <= 0.0001f)
		{
			if (ps.gameOver && baldi != null)
			{
				base.transform.position = baldi.transform.position + baldi.transform.forward * BaldiOffset.z + new Vector3(0f, BaldiOffset.y, 0f);
				base.transform.LookAt(new Vector3(baldi.position.x, baldi.position.y + BaldiOffset.y, baldi.position.z));
			}
			lastPlayerPosition = player.transform.position;
			return;
		}
		float num = Vector3.Distance(player.transform.position, lastPlayerPosition) / Time.deltaTime;
		bool flag = num > 0.1f;
		Vector3 localDir = player.transform.InverseTransformDirection(player.transform.position - lastPlayerPosition);
		Vector3 vector = player.transform.position + offset;
		Quaternion quaternion = player.transform.rotation * Quaternion.Euler(0f, lookBehind, 0f);
		float b = ((Singleton<InputManager>.Instance.GetActionKey(InputAction.Run) && ps.stamina > 0f) ? sprintFovTarget : originalFov);
		if (localCamera != null)
		{
			localCamera.fieldOfView = Mathf.Lerp(localCamera.fieldOfView, b, Time.deltaTime * fovChangeSpeed);
		}
		Vector3 resultPos = Vector3.zero;
		float resultRoll = 0f;
		switch (cameraSystem)
		{
		case CameraSystemType.Default:
			base.transform.position = vector + (ps.jumpRope ? jumpHeightV3 : Vector3.zero);
			base.transform.rotation = quaternion;
			break;
		case CameraSystemType.Smooth:
			base.transform.position = Vector3.SmoothDamp(base.transform.position, vector + (ps.jumpRope ? jumpHeightV3 : Vector3.zero), ref posVelocity, positionSmoothTime);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, quaternion, Time.deltaTime * rotationSmoothSpeed);
			break;
		case CameraSystemType.Walking:
			CalculateAdvancedStepBobbing(flag, num, 1f, ref resultPos, ref resultRoll);
			CalculateSideStrafeLean(flag, localDir, 1f, ref resultRoll);
			if (float.IsNaN(resultRoll))
			{
				resultRoll = 0f;
			}
			base.transform.position = Vector3.SmoothDamp(base.transform.position, vector + (ps.jumpRope ? jumpHeightV3 : Vector3.zero), ref posVelocity, positionSmoothTime);
			base.transform.position += base.transform.rotation * resultPos;
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, player.transform.rotation * Quaternion.Euler(0f, lookBehind, resultRoll), Time.deltaTime * rotationSmoothSpeed);
			break;
		case CameraSystemType.Running:
			CalculateAdvancedStepBobbing(flag, num, 1.7f, ref resultPos, ref resultRoll);
			CalculateSideStrafeLean(flag, localDir, 1.8f, ref resultRoll);
			if (float.IsNaN(resultRoll))
			{
				resultRoll = 0f;
			}
			base.transform.position = Vector3.SmoothDamp(base.transform.position, vector + (ps.jumpRope ? jumpHeightV3 : Vector3.zero), ref posVelocity, 0.04f);
			base.transform.position += base.transform.rotation * resultPos;
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, player.transform.rotation * Quaternion.Euler(0f, lookBehind, resultRoll), Time.deltaTime * 18f);
			break;
		case CameraSystemType.LookingAround:
			base.transform.position = Vector3.SmoothDamp(base.transform.position, vector + (ps.jumpRope ? jumpHeightV3 : Vector3.zero), ref posVelocity, positionSmoothTime);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, quaternion, Time.deltaTime * 6f);
			break;
		case CameraSystemType.Leaning:
			CalculateSideStrafeLean(flag, localDir, 2.5f, ref resultRoll);
			if (float.IsNaN(resultRoll))
			{
				resultRoll = 0f;
			}
			base.transform.position = Vector3.SmoothDamp(base.transform.position, vector + (ps.jumpRope ? jumpHeightV3 : Vector3.zero), ref posVelocity, positionSmoothTime);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, player.transform.rotation * Quaternion.Euler(0f, lookBehind, resultRoll), Time.deltaTime * rotationSmoothSpeed);
			break;
		case CameraSystemType.Glitch:
		{
			Vector3 vector2 = Vector3.zero;
			float z2 = 0f;
			if (Random.value < 0.2f)
			{
				vector2 = new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f), 0f);
				z2 = Random.Range(-8f, 8f);
			}
			base.transform.position = vector + (ps.jumpRope ? jumpHeightV3 : Vector3.zero) + vector2;
			base.transform.rotation = quaternion * Quaternion.Euler(Random.Range(-2f, 2f), Random.Range(-2f, 2f), z2);
			break;
		}
		case CameraSystemType.Stargazing:
		{
			waveTimer += Time.deltaTime * 1.8f;
			float x = Mathf.Sin(waveTimer) * 0.25f;
			float y = Mathf.Cos(waveTimer * 0.8f) * 0.2f;
			float z = Mathf.Sin(waveTimer * 0.4f) * 5f;
			base.transform.position = Vector3.SmoothDamp(base.transform.position, vector + (ps.jumpRope ? jumpHeightV3 : Vector3.zero), ref posVelocity, 0.1f);
			base.transform.position += base.transform.rotation * new Vector3(x, y, 0f);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, player.transform.rotation * Quaternion.Euler(0f, lookBehind, z), Time.deltaTime * 4f);
			break;
		}
		case CameraSystemType.Bounce:
			if (flag && !ps.jumpRope)
			{
				bounceTimer += Time.deltaTime * 16f;
				float y2 = Mathf.Abs(Mathf.Sin(bounceTimer)) * 0.5f;
				resultPos = new Vector3(Mathf.Cos(bounceTimer * 0.5f) * 0.1f, y2, 0f);
			}
			else
			{
				bounceTimer = Mathf.Lerp(bounceTimer, 0f, Time.deltaTime * 5f);
			}
			base.transform.position = Vector3.SmoothDamp(base.transform.position, vector + (ps.jumpRope ? jumpHeightV3 : Vector3.zero), ref posVelocity, positionSmoothTime);
			base.transform.position += base.transform.rotation * resultPos;
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, quaternion, Time.deltaTime * rotationSmoothSpeed);
			break;
		case CameraSystemType.HeavyWeight:
			base.transform.position = Vector3.SmoothDamp(base.transform.position, vector + (ps.jumpRope ? jumpHeightV3 : Vector3.zero), ref posVelocity, 0.16f);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, quaternion, Time.deltaTime * 5f);
			break;
		}
		if (baldiProximityShake && baldi != null && baldi.gameObject.activeInHierarchy && !ps.gameOver)
		{
			float num2 = Vector3.Distance(player.transform.position, baldi.position);
			float num3 = Mathf.Clamp01(1f - (num2 - minShakeDistance) / Mathf.Max(0.01f, maxShakeDistance - minShakeDistance));
			float num4 = num3 * num3;
			if (num4 > 0.001f)
			{
				Vector3 vector3 = new Vector3(Random.Range(0f - maxShakePosition, maxShakePosition), Random.Range(0f - maxShakePosition, maxShakePosition), Random.Range(0f - maxShakePosition, maxShakePosition)) * num4;
				Vector3 euler = new Vector3(Random.Range(0f - maxShakeRotation, maxShakeRotation), Random.Range(0f - maxShakeRotation, maxShakeRotation), Random.Range(0f - maxShakeRotation, maxShakeRotation)) * num4;
				base.transform.position += base.transform.rotation * vector3;
				base.transform.rotation *= Quaternion.Euler(euler);
			}
		}
		if (ps.gameOver && baldi != null)
		{
			base.transform.position = baldi.transform.position + baldi.transform.forward * BaldiOffset.z + new Vector3(0f, BaldiOffset.y, 0f);
			base.transform.LookAt(new Vector3(baldi.position.x, baldi.position.y + BaldiOffset.y, baldi.position.z));
		}
		lastPlayerPosition = player.transform.position;
	}

	private void CalculateAdvancedStepBobbing(bool isMoving, float currentSpeed, float modifier, ref Vector3 resultPos, ref float resultRoll)
	{
		if (isMoving && !ps.jumpRope)
		{
			stepTimer += Time.deltaTime * (swaySpeed + currentSpeed * 0.1f) * modifier;
			float x = Mathf.Sin(stepTimer) * (swayAmountX * modifier);
			float y = Mathf.Cos(stepTimer * 2f) * (swayAmountY * modifier);
			resultPos = new Vector3(x, y, 0f);
			float b = Mathf.Cos(stepTimer) * (stepLeanAmount * modifier);
			currentLeanAngle = Mathf.Lerp(currentLeanAngle, b, Time.deltaTime * leanSmoothSpeed * 2f);
			resultRoll = currentLeanAngle;
		}
		else
		{
			stepTimer = Mathf.Lerp(stepTimer, 0f, Time.deltaTime * 5f);
			currentLeanAngle = Mathf.Lerp(currentLeanAngle, 0f, Time.deltaTime * leanSmoothSpeed);
			resultRoll = currentLeanAngle;
		}
	}

	private void CalculateSideStrafeLean(bool isMoving, Vector3 localDir, float intensityModifier, ref float resultTilt)
	{
		if (isMoving && !ps.jumpRope && Mathf.Abs(localDir.x) > 0.001f)
		{
			float num = (0f - Mathf.Sign(localDir.x)) * (tiltAmount * intensityModifier);
			currentLeanAngle += num * Time.deltaTime * leanSmoothSpeed;
		}
		resultTilt = currentLeanAngle;
	}
}
