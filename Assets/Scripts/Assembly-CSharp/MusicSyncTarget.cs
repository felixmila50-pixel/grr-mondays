using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicSyncTarget : MonoBehaviour
{
	[Serializable]
	public struct ComplexShaderTarget
	{
		public string name;

		public Image imageComponent;

		public Material targetMaterial;

		public float maxBendSwayWidth;

		public float musicSpeedFactor;

		[HideInInspector]
		public Material runtimeMaterial;

		[HideInInspector]
		public Vector3 originalScale;

		[HideInInspector]
		public float currentBendValue;

		[HideInInspector]
		public float dynamicAudioTimer;
	}

	[Header("Setup")]
	public AudioSource musicSource;

	[Header("Targets")]
	public List<Transform> bounceObjects = new List<Transform>();

	public List<Transform> tiltObjects = new List<Transform>();

	[Header("Complex Audio Loop Setup")]
	public List<ComplexShaderTarget> complexLoopObjects = new List<ComplexShaderTarget>();

	[Header("Settings")]
	[Range(0f, 7f)]
	public int frequencyChannel;

	public float bounceIntensity = 2f;

	public float bounceResetSpeed = 15f;

	public float maxTiltAngle = 10f;

	public float tiltResetSpeed = 12f;

	public float swayDuration = 0.7f;

	public float leanChangeSpeed = 8f;

	private List<Vector3> startScales = new List<Vector3>();

	private float[] samples = new float[64];

	private float volumeSmooth;

	private float standardTimer;

	private float tiltSmooth;

	private void Start()
	{
		for (int i = 0; i < bounceObjects.Count; i++)
		{
			if (bounceObjects[i] != null)
			{
				startScales.Add(bounceObjects[i].localScale);
			}
			else
			{
				startScales.Add(Vector3.one);
			}
		}
		for (int j = 0; j < complexLoopObjects.Count; j++)
		{
			ComplexShaderTarget value = complexLoopObjects[j];
			if (value.imageComponent != null)
			{
				value.originalScale = value.imageComponent.transform.localScale;
			}
			if (value.musicSpeedFactor <= 0f)
			{
				value.musicSpeedFactor = 1f;
			}
			if (value.targetMaterial != null)
			{
				value.runtimeMaterial = UnityEngine.Object.Instantiate(value.targetMaterial);
				value.runtimeMaterial.SetFloat("_BendAmount", 0f);
				value.currentBendValue = 0f;
				if (value.imageComponent != null)
				{
					value.imageComponent.material = value.runtimeMaterial;
				}
			}
			value.dynamicAudioTimer = 0f;
			complexLoopObjects[j] = value;
		}
	}

	private void Update()
	{
		if (musicSource == null || !musicSource.isPlaying)
		{
			return;
		}
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		musicSource.GetSpectrumData(samples, 0, FFTWindow.BlackmanHarris);
		float b = samples[frequencyChannel];
		volumeSmooth = Mathf.Lerp(volumeSmooth, b, unscaledDeltaTime * bounceResetSpeed);
		standardTimer += unscaledDeltaTime;
		float num = Mathf.Sin(standardTimer * MathF.PI / swayDuration);
		float x = 1f + volumeSmooth * bounceIntensity * 2.5f;
		float y = 1f - volumeSmooth * bounceIntensity * 1.5f;
		Vector3 b2 = new Vector3(x, y, 1f);
		for (int i = 0; i < bounceObjects.Count; i++)
		{
			if (bounceObjects[i] != null && i < startScales.Count)
			{
				bounceObjects[i].localScale = Vector3.Scale(startScales[i], b2);
			}
		}
		float b3 = num * maxTiltAngle * (volumeSmooth * bounceIntensity * 4f);
		tiltSmooth = Mathf.Lerp(tiltSmooth, b3, unscaledDeltaTime * tiltResetSpeed);
		for (int j = 0; j < tiltObjects.Count; j++)
		{
			if (tiltObjects[j] != null)
			{
				tiltObjects[j].localRotation = Quaternion.Euler(0f, 0f, tiltSmooth);
			}
		}
		float num2 = volumeSmooth * bounceIntensity;
		for (int k = 0; k < complexLoopObjects.Count; k++)
		{
			ComplexShaderTarget value = complexLoopObjects[k];
			float num3 = unscaledDeltaTime * (1f + volumeSmooth * value.musicSpeedFactor * 10f);
			value.dynamicAudioTimer += num3;
			float num4 = Mathf.Sin(value.dynamicAudioTimer * MathF.PI / swayDuration);
			float num5 = Mathf.Cos(value.dynamicAudioTimer * MathF.PI / swayDuration);
			if (value.imageComponent != null)
			{
				float x2 = 1f + num5 * num2 * 1.8f;
				float y2 = 1f - num5 * num2 * 1.8f;
				value.imageComponent.transform.localScale = Vector3.Scale(value.originalScale, new Vector3(x2, y2, 1f));
			}
			if (value.runtimeMaterial != null)
			{
				float b4 = num4 * value.maxBendSwayWidth * (1f + volumeSmooth * bounceIntensity);
				value.currentBendValue = Mathf.Lerp(value.currentBendValue, b4, unscaledDeltaTime * leanChangeSpeed);
				value.runtimeMaterial.SetFloat("_BendAmount", value.currentBendValue);
			}
			complexLoopObjects[k] = value;
		}
	}
}
