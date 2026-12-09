using UnityEngine;

public class DanceToAudio : MonoBehaviour
{
	public enum ComponentType
	{
		UIImage = 0,
		SpriteRenderer = 1
	}

	public enum DanceOption
	{
		PulseOnly = 0,
		SwayAndBounce = 1,
		CrazySpin = 2,
		ElasticSquash = 3,
		DiscoHop = 4,
		AbsoluteMayhem = 5
	}

	[Header("Core References")]
	public AudioSource audioSource;

	public ComponentType componentType;

	public DanceOption danceStyle = DanceOption.SwayAndBounce;

	[Header("Pulse Settings")]
	[Range(0f, 7f)]
	public int sampleFrequencyBin = 1;

	public float pulseIntensity = 1.5f;

	public float smoothSpeed = 12f;

	[Header("Movement Intensity Modifiers")]
	public float movementForce = 15f;

	private Vector3 originalScale;

	private Quaternion originalRotation;

	private Vector3 originalPosition;

	private float[] audioSpectrumSamples = new float[128];

	private float currentSmoothVolume;

	private float runningDanceTimer;

	private void Start()
	{
		originalScale = base.transform.localScale;
		originalRotation = base.transform.localRotation;
		originalPosition = base.transform.localPosition;
		if (audioSource == null)
		{
			audioSource = Object.FindFirstObjectByType<AudioSource>();
		}
	}

	private void Update()
	{
		if (audioSource == null || !audioSource.isPlaying)
		{
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, originalScale, Time.deltaTime * smoothSpeed);
			base.transform.localRotation = Quaternion.Lerp(base.transform.localRotation, originalRotation, Time.deltaTime * smoothSpeed);
			base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, originalPosition, Time.deltaTime * smoothSpeed);
			return;
		}
		audioSource.GetSpectrumData(audioSpectrumSamples, 0, FFTWindow.BlackmanHarris);
		float b = audioSpectrumSamples[sampleFrequencyBin];
		currentSmoothVolume = Mathf.Lerp(currentSmoothVolume, b, Time.deltaTime * smoothSpeed * 2f);
		runningDanceTimer += Time.deltaTime * (5f + currentSmoothVolume * 40f);
		base.transform.localScale = originalScale;
		switch (danceStyle)
		{
		case DanceOption.PulseOnly:
			ApplyPulseScale(1f);
			break;
		case DanceOption.SwayAndBounce:
		{
			ApplyPulseScale(1f);
			float value = Mathf.Sin(runningDanceTimer) * (currentSmoothVolume * movementForce * 40f);
			value = Mathf.Clamp(value, 0f - movementForce, movementForce);
			base.transform.localRotation = Quaternion.Lerp(base.transform.localRotation, Quaternion.Euler(0f, 0f, value), Time.deltaTime * smoothSpeed);
			float y3 = Mathf.Abs(Mathf.Cos(runningDanceTimer)) * (currentSmoothVolume * movementForce * 0.2f);
			base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, originalPosition + new Vector3(0f, y3, 0f), Time.deltaTime * smoothSpeed);
			break;
		}
		case DanceOption.CrazySpin:
			ApplyPulseScale(1.2f);
			base.transform.Rotate(0f, 0f, currentSmoothVolume * movementForce * 150f * Time.deltaTime, Space.Self);
			break;
		case DanceOption.ElasticSquash:
		{
			float num2 = Mathf.Sin(runningDanceTimer) * (currentSmoothVolume * pulseIntensity * 3f);
			base.transform.localScale = new Vector3(originalScale.x + num2, originalScale.y - num2, originalScale.z);
			break;
		}
		case DanceOption.DiscoHop:
		{
			ApplyPulseScale(0.8f);
			float y2 = Mathf.Abs(Mathf.Sin(runningDanceTimer * 1.5f)) * (currentSmoothVolume * movementForce * 1.5f);
			base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, originalPosition + new Vector3(0f, y2, 0f), Time.deltaTime * smoothSpeed * 2f);
			break;
		}
		case DanceOption.AbsoluteMayhem:
		{
			float num = Mathf.Sin(runningDanceTimer * 2f) * (currentSmoothVolume * pulseIntensity * 4f);
			base.transform.localScale = new Vector3(originalScale.x + num, originalScale.y - num, originalScale.z) * (1f + currentSmoothVolume * pulseIntensity * 5f);
			base.transform.Rotate(0f, 0f, currentSmoothVolume * movementForce * 200f * Time.deltaTime, Space.Self);
			float y = Mathf.Abs(Mathf.Sin(runningDanceTimer)) * (currentSmoothVolume * movementForce * 1.2f);
			base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, originalPosition + new Vector3(0f, y, 0f), Time.deltaTime * smoothSpeed);
			break;
		}
		}
	}

	private void ApplyPulseScale(float weightModifier)
	{
		float num = 1f + currentSmoothVolume * pulseIntensity * 10f * weightModifier;
		Vector3 b = originalScale * num;
		base.transform.localScale = Vector3.Lerp(base.transform.localScale, b, Time.deltaTime * smoothSpeed * 2f);
	}
}
