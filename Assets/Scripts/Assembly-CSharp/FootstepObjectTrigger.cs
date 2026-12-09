using UnityEngine;

public class FootstepObjectTrigger : MonoBehaviour
{
	[Header("Core References")]
	public PlayerScript playerScript;

	public CameraScript cameraScript;

	public GameControllerScript gc;

	[Header("Target World GameObjects")]
	public GameObject floorTargetObject;

	public GameObject carpetTargetObject;

	[Header("Footstep Audio Sources")]
	public AudioSource floorAudioSource;

	public AudioSource carpetAudioSource;

	[Header("Step Pace Settings (Safe Limits)")]
	public float walkStepInterval = 0.45f;

	public float runStepInterval = 0.18f;

	private float stepTimer;

	private Vector3 lastPosition;

	private void Start()
	{
		if (floorTargetObject != null)
		{
			floorTargetObject.SetActive(value: false);
		}
		if (carpetTargetObject != null)
		{
			carpetTargetObject.SetActive(value: false);
		}
		if (gc == null)
		{
			gc = Object.FindFirstObjectByType<GameControllerScript>();
		}
		if (playerScript != null)
		{
			lastPosition = playerScript.transform.position;
		}
		stepTimer = 0f;
	}

	private void Update()
	{
		if (playerScript == null || cameraScript == null || gc == null || gc.player == null)
		{
			return;
		}
		bool num = Vector3.Distance(playerScript.transform.position, lastPosition) / Time.deltaTime > 0.1f;
		lastPosition = playerScript.transform.position;
		if (!num || playerScript.jumpRope || playerScript.gameOver)
		{
			stepTimer = 0f;
			DisableAllObjects();
			return;
		}
		bool flag = Singleton<InputManager>.Instance.GetActionKey(InputAction.Run) && gc.player.stamina >= 0f;
		float num2 = (flag ? runStepInterval : walkStepInterval);
		if (num2 < 0.02f)
		{
			num2 = 0.02f;
		}
		if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.MoveForward) || Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.MoveLeft) || Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.MoveBackward) || Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.MoveRight))
		{
			stepTimer = 0f;
			EvaluateClosestSurfaceNode(flag);
			return;
		}
		stepTimer += Time.deltaTime;
		if (stepTimer >= num2)
		{
			stepTimer = 0f;
			EvaluateClosestSurfaceNode(flag);
		}
	}

	private void EvaluateClosestSurfaceNode(bool isRunning)
	{
		Collider[] array = Physics.OverlapSphere(playerScript.transform.position, 6f);
		GameObject gameObject = null;
		float num = float.MaxValue;
		Collider[] array2 = array;
		foreach (Collider collider in array2)
		{
			if (collider == null || collider.gameObject == playerScript.gameObject)
			{
				continue;
			}
			string text = collider.gameObject.name;
			if (text.Contains("Floor") || text.Contains("Carpet"))
			{
				float num2 = Vector3.Distance(playerScript.transform.position, collider.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = collider.gameObject;
				}
			}
		}
		if (gameObject != null)
		{
			string text2 = gameObject.name;
			if (text2.Contains("Floor"))
			{
				if (floorTargetObject != null && !floorTargetObject.activeSelf)
				{
					floorTargetObject.SetActive(value: true);
				}
				if (carpetTargetObject != null && carpetTargetObject.activeSelf)
				{
					carpetTargetObject.SetActive(value: false);
				}
				PlaySoundProfile(floorAudioSource, isRunning);
			}
			else if (text2.Contains("Carpet"))
			{
				if (carpetTargetObject != null && !carpetTargetObject.activeSelf)
				{
					carpetTargetObject.SetActive(value: true);
				}
				if (floorTargetObject != null && floorTargetObject.activeSelf)
				{
					floorTargetObject.SetActive(value: false);
				}
				PlaySoundProfile(carpetAudioSource, isRunning);
			}
		}
		else
		{
			DisableAllObjects();
		}
	}

	private void PlaySoundProfile(AudioSource source, bool isRunning)
	{
		if (source != null && source.clip != null)
		{
			source.pitch = (isRunning ? 1f : 0.7f);
			source.PlayOneShot(source.clip);
		}
	}

	private void DisableAllObjects()
	{
		if (floorTargetObject != null && floorTargetObject.activeSelf)
		{
			floorTargetObject.SetActive(value: false);
		}
		if (carpetTargetObject != null && carpetTargetObject.activeSelf)
		{
			carpetTargetObject.SetActive(value: false);
		}
	}
}
