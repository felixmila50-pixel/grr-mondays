using System.Collections;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(999)]
[DisallowMultipleComponent]
public class DarkbringerCamera : MonoBehaviour
{
	[Header("Shader Reference")]
	[SerializeField]
	private Material darkbringerMaterial;

	[Header("Glitch Settings")]
	[SerializeField]
	private float glitchInterval = 2.5f;

	[SerializeField]
	private float glitchDuration = 0.3f;

	[SerializeField]
	private float maxGlitchIntensity = 1f;

	[Header("Jitter Settings")]
	[SerializeField]
	private float jitterStrength = 0.01f;

	[SerializeField]
	private float jitterSpeed = 30f;

	[Header("Ambient Glitch")]
	[SerializeField]
	private float ambientGlitch = 0.15f;

	[Header("Intensity Over Time")]
	[SerializeField]
	private bool rampUpIntensity;

	[SerializeField]
	private float rampDuration = 30f;

	private float _nextGlitchIn = 2f;

	private float _burstLeft;

	private float _current = 0.15f;

	private float _elapsed;

	private float _baseDarkness = 0.35f;

	private float _baseSat = 0.4f;

	private float _baseChroma = 0.015f;

	private void OnEnable()
	{
		if (darkbringerMaterial == null)
		{
			Shader shader = Shader.Find("Custom/Darkbringer");
			if (!(shader != null))
			{
				Debug.LogError("[Darkbringer] Missing material + can't find Custom/Darkbringer shader");
				return;
			}
			darkbringerMaterial = new Material(shader);
			darkbringerMaterial.hideFlags = HideFlags.HideAndDontSave;
		}
		SaveBases();
		_nextGlitchIn = glitchInterval;
		_current = ambientGlitch;
	}

	private void SaveBases()
	{
		if (!(darkbringerMaterial == null))
		{
			if (darkbringerMaterial.HasProperty("_Darkness"))
			{
				_baseDarkness = darkbringerMaterial.GetFloat("_Darkness");
			}
			if (darkbringerMaterial.HasProperty("_Saturation"))
			{
				_baseSat = darkbringerMaterial.GetFloat("_Saturation");
			}
			if (darkbringerMaterial.HasProperty("_ChromaticShift"))
			{
				_baseChroma = darkbringerMaterial.GetFloat("_ChromaticShift");
			}
		}
	}

	private void OnValidate()
	{
		if (jitterStrength > 0.05f)
		{
			jitterStrength = 0.01f;
		}
		if (jitterSpeed > 80f)
		{
			jitterSpeed = 30f;
		}
		jitterStrength = Mathf.Clamp(jitterStrength, 0f, 0.05f);
		jitterSpeed = Mathf.Clamp(jitterSpeed, 1f, 80f);
		glitchInterval = Mathf.Max(0.1f, glitchInterval);
		glitchDuration = Mathf.Clamp(glitchDuration, 0.05f, 2f);
		maxGlitchIntensity = Mathf.Clamp01(maxGlitchIntensity);
		ambientGlitch = Mathf.Clamp01(ambientGlitch);
	}

	private void Reset()
	{
		glitchInterval = 2.5f;
		glitchDuration = 0.3f;
		maxGlitchIntensity = 1f;
		jitterStrength = 0.01f;
		jitterSpeed = 30f;
		ambientGlitch = 0.15f;
		rampUpIntensity = false;
		rampDuration = 30f;
	}

	private void Update()
	{
		if (darkbringerMaterial == null)
		{
			return;
		}
		_elapsed += Time.deltaTime;
		float num = ambientGlitch;
		if (rampUpIntensity && rampDuration > 0f)
		{
			num += Mathf.Clamp01(_elapsed / rampDuration) * 0.5f;
		}
		num = Mathf.Clamp01(num);
		if (_burstLeft > 0f)
		{
			_burstLeft -= Time.deltaTime;
			_current = maxGlitchIntensity;
		}
		else
		{
			_nextGlitchIn -= Time.deltaTime;
			if (_nextGlitchIn <= 0f)
			{
				_burstLeft = glitchDuration;
				_current = maxGlitchIntensity;
				_nextGlitchIn = glitchInterval + Random.Range((0f - glitchInterval) * 0.4f, glitchInterval * 0.4f);
				if (_nextGlitchIn < 0.2f)
				{
					_nextGlitchIn = 0.2f;
				}
			}
			else
			{
				float num2 = maxGlitchIntensity / Mathf.Max(0.05f, glitchDuration);
				_current = Mathf.MoveTowards(_current, num, Time.deltaTime * num2);
			}
		}
		float time = Time.time;
		float num3 = (Mathf.PerlinNoise(time * jitterSpeed, 0f) - 0.5f) * 2f * jitterStrength;
		float y = (Mathf.PerlinNoise(0f, time * jitterSpeed * 0.5f) - 0.5f) * 2f * jitterStrength * 0.3f;
		if (_burstLeft > 0f)
		{
			num3 += Random.Range(-1f, 1f) * jitterStrength * 4f;
			if (Random.value > 0.6f)
			{
				num3 += ((Random.value > 0.5f) ? 1f : (-1f)) * jitterStrength * 2f;
			}
		}
		if (darkbringerMaterial.HasProperty("_GlitchIntensity"))
		{
			darkbringerMaterial.SetFloat("_GlitchIntensity", Mathf.Clamp01(_current));
		}
		if (darkbringerMaterial.HasProperty("_JitterOffset"))
		{
			darkbringerMaterial.SetVector("_JitterOffset", new Vector4(num3, y, 0f, 0f));
		}
		if (darkbringerMaterial.HasProperty("_JitterIntensity"))
		{
			darkbringerMaterial.SetFloat("_JitterIntensity", Mathf.Clamp01(_current));
		}
		float num4 = _current * 0.15f;
		if (darkbringerMaterial.HasProperty("_Darkness"))
		{
			darkbringerMaterial.SetFloat("_Darkness", _baseDarkness + num4);
		}
		if (darkbringerMaterial.HasProperty("_Saturation"))
		{
			darkbringerMaterial.SetFloat("_Saturation", Mathf.Max(0f, _baseSat - num4 * 0.5f));
		}
		if (darkbringerMaterial.HasProperty("_ChromaticShift"))
		{
			darkbringerMaterial.SetFloat("_ChromaticShift", _baseChroma + num4 * 0.01f);
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (darkbringerMaterial == null)
		{
			Graphics.Blit(source, destination);
		}
		else
		{
			Graphics.Blit(source, destination, darkbringerMaterial);
		}
	}

	private void OnDisable()
	{
		if (darkbringerMaterial != null)
		{
			if (darkbringerMaterial.HasProperty("_GlitchIntensity"))
			{
				darkbringerMaterial.SetFloat("_GlitchIntensity", 0f);
			}
			if (darkbringerMaterial.HasProperty("_JitterIntensity"))
			{
				darkbringerMaterial.SetFloat("_JitterIntensity", 0f);
			}
		}
	}

	public void TriggerGlitch(float intensity = 1f, float duration = 0.3f)
	{
		_current = Mathf.Clamp01(intensity);
		_burstLeft = Mathf.Max(_burstLeft, duration);
	}

	public void TriggerGlitchBurst(int count = 3, float spacing = 0.15f)
	{
		StartCoroutine(GlitchBurstRoutine(count, spacing));
	}

	private IEnumerator GlitchBurstRoutine(int count, float spacing)
	{
		for (int i = 0; i < count; i++)
		{
			TriggerGlitch(Random.Range(0.6f, 1f), spacing);
			yield return new WaitForSeconds(spacing);
		}
	}
}
