using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFovDance : MonoBehaviour
{
	[Header("References")]
	public AudioSource audioSource;

	public CameraScript cameraScript;

	[Header("Fov Setup")]
	public float baseFov = 60f;

	public float maxDanceFov = 95f;

	[Header("Fov Control")]
	[Range(0f, 7f)]
	public int musicFrequency;

	public float danceForce = 15f;

	public float returnSpeed = 10f;

	[Header("Camera Shake")]
	public bool useJitter;

	public float jitterForce = 0.05f;

	private Camera mainCam;

	private Vector3 basePos;

	private float[] audioSamples = new float[64];

	private float smoothVolume;

	private void Start()
	{
		mainCam = GetComponent<Camera>();
		basePos = base.transform.localPosition;
		if (mainCam != null)
		{
			mainCam.fieldOfView = baseFov;
		}
		if (audioSource == null)
		{
			audioSource = Object.FindFirstObjectByType<AudioSource>();
		}
		if (cameraScript == null)
		{
			cameraScript = GetComponent<CameraScript>();
		}
	}

	private void LateUpdate()
	{
		if (mainCam == null)
		{
			return;
		}
		_ = mainCam.fieldOfView;
		if (audioSource == null || !audioSource.isPlaying)
		{
			mainCam.fieldOfView = Mathf.Lerp(mainCam.fieldOfView, baseFov, Time.deltaTime * returnSpeed);
			base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, basePos, Time.deltaTime * returnSpeed);
			return;
		}
		audioSource.GetSpectrumData(audioSamples, 0, FFTWindow.BlackmanHarris);
		float b = audioSamples[musicFrequency];
		smoothVolume = Mathf.Lerp(smoothVolume, b, Time.deltaTime * returnSpeed * 2f);
		float num = smoothVolume * danceForce * 10f;
		float value = baseFov + num;
		mainCam.fieldOfView = Mathf.Clamp(value, baseFov, maxDanceFov);
		if (useJitter && smoothVolume > 0.005f)
		{
			Vector3 vector = new Vector3(Random.Range(0f - jitterForce, jitterForce), Random.Range(0f - jitterForce, jitterForce), Random.Range(0f - jitterForce, jitterForce)) * (smoothVolume * 50f);
			base.transform.localPosition = basePos + vector;
		}
		else
		{
			base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, basePos, Time.deltaTime * returnSpeed);
		}
	}
}
