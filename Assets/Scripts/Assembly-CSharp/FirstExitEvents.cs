using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FirstExitEvents : MonoBehaviour
{
	[Header("Camera")]
	public Camera playerCamera;

	public CameraGrayscale grayscale;

	public float targetBrightness;

	public float brightnessFadeTime = 2f;

	public float targetFOV = 80f;

	public float fovChangeTime = 1.5f;

	[Header("White Flash")]
	public Image flashImage;

	public float flashHoldTime = 0.1f;

	public float flashFadeTime = 1f;

	[Header("Music")]
	public AudioSource musicSource;

	public AudioClip escapeMusic;

	public bool loopMusic = true;

	public AudioSource[] musicToStop;

	[Header("Objects To Enable")]
	public GameObject TBB2sprite;

	public GameObject[] extraObjectsToEnable;

	[Header("Objects To Disable")]
	public GameObject baldiSpriteObject;

	public GameObject[] extraObjectsToDisable;

	[Header("Sky Rotation")]
	public bool rotateSky = true;

	public float skyRotateSpeed = 10f;

	public Material skyMaterial;

	private bool triggered;

	private bool skyRotating;

	private float skyRotation;

	private Material skyboxCopy;

	private Material originalSkybox;

	private void Start()
	{
		if (flashImage != null)
		{
			Color color = flashImage.color;
			color.a = 0f;
			flashImage.color = color;
			flashImage.raycastTarget = false;
		}
		if (playerCamera == null)
		{
			playerCamera = Camera.main;
		}
		if (grayscale == null && playerCamera != null)
		{
			grayscale = playerCamera.GetComponent<CameraGrayscale>();
		}
		originalSkybox = RenderSettings.skybox;
	}

	public void TriggerFirstExit()
	{
		if (triggered)
		{
			return;
		}
		triggered = true;
		if (musicToStop != null)
		{
			AudioSource[] array = musicToStop;
			foreach (AudioSource audioSource in array)
			{
				if (audioSource != null)
				{
					audioSource.Stop();
				}
			}
		}
		if (musicSource != null && escapeMusic != null)
		{
			musicSource.clip = escapeMusic;
			musicSource.loop = loopMusic;
			musicSource.Play();
		}
		if (TBB2sprite != null)
		{
			TBB2sprite.SetActive(value: true);
		}
		if (extraObjectsToEnable != null)
		{
			GameObject[] array2 = extraObjectsToEnable;
			foreach (GameObject gameObject in array2)
			{
				if (gameObject != null)
				{
					gameObject.SetActive(value: true);
				}
			}
		}
		if (baldiSpriteObject != null)
		{
			baldiSpriteObject.SetActive(value: false);
		}
		if (extraObjectsToDisable != null)
		{
			GameObject[] array2 = extraObjectsToDisable;
			foreach (GameObject gameObject2 in array2)
			{
				if (gameObject2 != null)
				{
					gameObject2.SetActive(value: false);
				}
			}
		}
		if (flashImage != null)
		{
			StartCoroutine(Flash());
		}
		if (grayscale != null)
		{
			StartCoroutine(FadeBrightness());
		}
		if (playerCamera != null)
		{
			StartCoroutine(ChangeFOV());
		}
		if (rotateSky)
		{
			Material material = ((skyMaterial != null) ? skyMaterial : RenderSettings.skybox);
			if (material != null)
			{
				skyboxCopy = new Material(material);
				RenderSettings.skybox = skyboxCopy;
				skyRotation = (skyboxCopy.HasProperty("_Rotation") ? skyboxCopy.GetFloat("_Rotation") : 0f);
				skyRotating = true;
			}
		}
	}

	private void Update()
	{
		if (skyRotating && skyboxCopy != null && skyboxCopy.HasProperty("_Rotation"))
		{
			skyRotation = (skyRotation + skyRotateSpeed * Time.deltaTime) % 360f;
			skyboxCopy.SetFloat("_Rotation", skyRotation);
		}
	}

	private void OnDestroy()
	{
		if (skyboxCopy != null)
		{
			RenderSettings.skybox = originalSkybox;
			Object.Destroy(skyboxCopy);
		}
	}

	private IEnumerator Flash()
	{
		Color c = flashImage.color;
		c.a = 1f;
		flashImage.color = c;
		yield return new WaitForSeconds(flashHoldTime);
		float t = 0f;
		while (t < flashFadeTime)
		{
			t += Time.deltaTime;
			c.a = Mathf.Lerp(1f, 0f, t / flashFadeTime);
			flashImage.color = c;
			yield return null;
		}
		c.a = 0f;
		flashImage.color = c;
	}

	private IEnumerator FadeBrightness()
	{
		float start = grayscale.brightness;
		float t = 0f;
		while (t < brightnessFadeTime)
		{
			t += Time.deltaTime;
			grayscale.brightness = Mathf.Lerp(start, targetBrightness, Mathf.SmoothStep(0f, 1f, t / brightnessFadeTime));
			yield return null;
		}
		grayscale.brightness = targetBrightness;
	}

	private IEnumerator ChangeFOV()
	{
		float start = playerCamera.fieldOfView;
		float t = 0f;
		while (t < fovChangeTime)
		{
			t += Time.deltaTime;
			playerCamera.fieldOfView = Mathf.Lerp(start, targetFOV, Mathf.SmoothStep(0f, 1f, t / fovChangeTime));
			yield return null;
		}
		playerCamera.fieldOfView = targetFOV;
	}
}
