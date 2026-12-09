using System.Collections;
using System.Reflection;
using UnityEngine;

public class CutsceneManager : MonoBehaviour
{
	[Header("Audio Setup")]
	public AudioSource musicSource;

	[Range(0f, 7f)]
	public int musicFrequency;

	[Header("Cutscene Objects")]
	public GameObject cutsceneCameraObject;

	public GameObject vignetteUiObject;

	[Header("Player Camera")]
	public GameObject playerMainCamera;

	[Header("HUD Objects")]
	public GameObject hudGameplayObject;

	public GameObject hudCutsceneObject;

	[Header("FOV Dance Settings")]
	public float baseFov = 60f;

	public float maxDanceFov = 95f;

	public float danceForce = 15f;

	public float returnSpeed = 10f;

	[Header("Camera Shake")]
	public bool useJitter;

	public float jitterForce = 0.05f;

	private bool isCutsceneRunning;

	private float[] audioSamples = new float[64];

	private float smoothVolume;

	private Camera cutsceneCamera;

	private Vector3 baseCutsceneCamPos;

	private Camera playerCamComponent;

	private AudioListener playerAudioListener;

	private MonoBehaviour playerMovementScript;

	private MonoBehaviour cameraScript;

	public static CutsceneManager Instance { get; private set; }

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Start()
	{
		if (cutsceneCameraObject != null)
		{
			cutsceneCamera = cutsceneCameraObject.GetComponent<Camera>();
			baseCutsceneCamPos = cutsceneCameraObject.transform.localPosition;
			cutsceneCameraObject.SetActive(value: false);
		}
		if (vignetteUiObject != null)
		{
			vignetteUiObject.SetActive(value: false);
		}
		if (hudCutsceneObject != null)
		{
			hudCutsceneObject.SetActive(value: false);
		}
	}

	public void StartNotebookCutscene(GameObject playerTarget)
	{
		if (!isCutsceneRunning && !(playerTarget == null))
		{
			StartCoroutine(ExecuteCutsceneTimeline(playerTarget));
		}
	}

	private IEnumerator ExecuteCutsceneTimeline(GameObject player)
	{
		isCutsceneRunning = true;
		yield return null;
		MonoBehaviour[] array = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
		foreach (MonoBehaviour monoBehaviour in array)
		{
			if (monoBehaviour != null && monoBehaviour.GetType().Name == "MathGameScript")
			{
				Object.Destroy(monoBehaviour.gameObject);
			}
		}
		Time.timeScale = 1f;
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		playerMovementScript = player.GetComponent("PlayerScript") as MonoBehaviour;
		ApplyPlayerSpeeds(playerMovementScript, 35f, 45f);
		if (playerMovementScript != null)
		{
			playerMovementScript.enabled = false;
		}
		if (playerMainCamera == null && Camera.main != null)
		{
			playerMainCamera = Camera.main.gameObject;
		}
		if (playerMainCamera != null)
		{
			playerCamComponent = playerMainCamera.GetComponent<Camera>();
			playerAudioListener = playerMainCamera.GetComponent<AudioListener>();
			cameraScript = playerMainCamera.GetComponent("CameraScript") as MonoBehaviour;
			if (cameraScript != null)
			{
				cameraScript.enabled = false;
			}
			if (playerCamComponent != null)
			{
				playerCamComponent.enabled = false;
			}
			if (playerAudioListener != null)
			{
				playerAudioListener.enabled = false;
			}
		}
		if (hudGameplayObject != null)
		{
			hudGameplayObject.SetActive(value: false);
		}
		if (hudCutsceneObject != null)
		{
			hudCutsceneObject.SetActive(value: true);
		}
		if (cutsceneCameraObject != null)
		{
			cutsceneCameraObject.SetActive(value: true);
			baseCutsceneCamPos = cutsceneCameraObject.transform.localPosition;
		}
		if (vignetteUiObject != null)
		{
			vignetteUiObject.SetActive(value: true);
		}
		if (cutsceneCamera != null)
		{
			cutsceneCamera.fieldOfView = baseFov;
		}
		if (cutsceneCameraObject != null)
		{
			Animator componentInChildren = cutsceneCameraObject.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				componentInChildren.updateMode = AnimatorUpdateMode.UnscaledTime;
				componentInChildren.Rebind();
				componentInChildren.Play(0, -1, 0f);
			}
			Animation componentInChildren2 = cutsceneCameraObject.GetComponentInChildren<Animation>();
			if (componentInChildren2 != null)
			{
				componentInChildren2.Rewind();
				componentInChildren2.Play();
			}
		}
		try
		{
			float timer = 0f;
			while (timer < 8f)
			{
				float unscaledDeltaTime = Time.unscaledDeltaTime;
				timer += unscaledDeltaTime;
				if (cutsceneCamera != null)
				{
					if (musicSource != null && musicSource.isPlaying)
					{
						musicSource.GetSpectrumData(audioSamples, 0, FFTWindow.BlackmanHarris);
						float b = audioSamples[musicFrequency];
						smoothVolume = Mathf.Lerp(smoothVolume, b, unscaledDeltaTime * returnSpeed * 2f);
						float num = smoothVolume * danceForce * 10f;
						float value = baseFov + num;
						cutsceneCamera.fieldOfView = Mathf.Clamp(value, baseFov, maxDanceFov);
						if (useJitter && smoothVolume > 0.005f)
						{
							Vector3 vector = new Vector3(Random.Range(0f - jitterForce, jitterForce), Random.Range(0f - jitterForce, jitterForce), Random.Range(0f - jitterForce, jitterForce)) * (smoothVolume * 50f);
							cutsceneCameraObject.transform.localPosition = baseCutsceneCamPos + vector;
						}
						else
						{
							cutsceneCameraObject.transform.localPosition = Vector3.Lerp(cutsceneCameraObject.transform.localPosition, baseCutsceneCamPos, unscaledDeltaTime * returnSpeed);
						}
					}
					else
					{
						cutsceneCamera.fieldOfView = Mathf.Lerp(cutsceneCamera.fieldOfView, baseFov, unscaledDeltaTime * returnSpeed);
						cutsceneCameraObject.transform.localPosition = Vector3.Lerp(cutsceneCameraObject.transform.localPosition, baseCutsceneCamPos, unscaledDeltaTime * returnSpeed);
					}
				}
				yield return null;
			}
		}
		finally
		{
			CutsceneManager cutsceneManager = this;
			if (cutsceneManager.hudCutsceneObject != null)
			{
				cutsceneManager.hudCutsceneObject.SetActive(value: false);
			}
			if (cutsceneManager.hudGameplayObject != null)
			{
				cutsceneManager.hudGameplayObject.SetActive(value: true);
			}
			if (cutsceneManager.cutsceneCameraObject != null)
			{
				cutsceneManager.cutsceneCameraObject.SetActive(value: false);
			}
			if (cutsceneManager.vignetteUiObject != null)
			{
				cutsceneManager.vignetteUiObject.SetActive(value: false);
			}
			if (cutsceneManager.playerCamComponent != null)
			{
				cutsceneManager.playerCamComponent.enabled = true;
			}
			if (cutsceneManager.playerAudioListener != null)
			{
				cutsceneManager.playerAudioListener.enabled = true;
			}
			if (cutsceneManager.cameraScript != null)
			{
				cutsceneManager.cameraScript.enabled = true;
			}
			if (cutsceneManager.playerMovementScript != null)
			{
				cutsceneManager.playerMovementScript.enabled = true;
				cutsceneManager.ApplyPlayerSpeeds(cutsceneManager.playerMovementScript, 35f, 45f);
			}
			Time.timeScale = 1f;
			cutsceneManager.isCutsceneRunning = false;
		}
	}

	private void ApplyPlayerSpeeds(MonoBehaviour movementScript, float walk, float run)
	{
		if (movementScript == null)
		{
			return;
		}
		try
		{
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			FieldInfo field = movementScript.GetType().GetField("walkSpeed", bindingAttr);
			FieldInfo field2 = movementScript.GetType().GetField("runSpeed", bindingAttr);
			if (field != null)
			{
				field.SetValue(movementScript, walk);
			}
			if (field2 != null)
			{
				field2.SetValue(movementScript, run);
			}
		}
		catch
		{
		}
	}
}
