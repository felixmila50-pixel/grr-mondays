using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuIntroController : MonoBehaviour
{
	[Serializable]
	public struct ShaderTarget
	{
		public string name;

		public Image imageComponent;

		public float maxBendSwayWidth;

		[HideInInspector]
		public Material runtimeMaterial;

		[HideInInspector]
		public float currentBendValue;
	}

	[Header("Audio Setup")]
	public AudioSource menuAudioSource;

	[Range(0f, 7f)]
	public int beatFrequency;

	[Header("Material Shader Control Matrix")]
	public List<ShaderTarget> bendSettingsList = new List<ShaderTarget>();

	public float leanChangeSpeed = 8f;

	public float bendTimeDuration = 0.7f;

	[Header("Audio Z-Rotation Tilt Settings")]
	public List<GameObject> tiltTargets = new List<GameObject>();

	public float maxTiltAngle = 10f;

	public float tiltReturnSpeed = 12f;

	[Header("External Play Menu Activation Settings")]
	public List<GameObject> playMenuObjects = new List<GameObject>();

	[Header("UI Element Buttons")]
	public RectTransform playButton;

	public RectTransform menuButton;

	public RectTransform exitButton;

	public float slideSpeed = 5f;

	[Header("Sliding Text Elements")]
	public RectTransform titleText;

	public RectTransform creatorText;

	public RectTransform versionText;

	[Header("Shade Modification Settings")]
	public RectTransform titleImageShade;

	public float shadeLeftOffset = -30f;

	public float shadeSlideSpeed = 8f;

	[Header("Orange Flash Setup")]
	public Image orangeFlashImage;

	public float flashFadeSpeed = 4f;

	[Header("Background Text Trigger Setup")]
	public GameObject bgText;

	[Header("Pulse Settings")]
	public List<RectTransform> bounceTargets = new List<RectTransform>();

	public float bounceForce = 2f;

	public float returnSpeed = 15f;

	private Vector3 playButtonTargetPos;

	private Vector3 menuButtonTargetPos;

	private Vector3 exitButtonTargetPos;

	private Vector3 titleTextTargetPos;

	private Vector3 creatorTextTargetPos;

	private Vector3 versionTextTargetPos;

	private Vector3 shadeStartPos;

	private Vector3 shadeTargetLeftPos;

	private Vector3 shadeCurrentPos;

	private Vector3 playButtonCurrentPos;

	private Vector3 menuButtonCurrentPos;

	private Vector3 exitButtonCurrentPos;

	private Vector3 titleTextCurrentPos;

	private Vector3 creatorTextCurrentPos;

	private Vector3 versionTextCurrentPos;

	private List<Vector3> targetOriginalScales = new List<Vector3>();

	private float[] audioSamples = new float[64];

	private float smoothVolume;

	private bool isIntroTimelineDone;

	private bool allowMusicBounce;

	private bool triggerShadeSlide;

	private float waveTimer;

	private float smoothTiltValue;

	private void Start()
	{
		Time.timeScale = 0f;
		for (int i = 0; i < bendSettingsList.Count; i++)
		{
			ShaderTarget value = bendSettingsList[i];
			if (value.imageComponent != null && value.imageComponent.material != null)
			{
				value.runtimeMaterial = value.imageComponent.material;
				value.runtimeMaterial.SetFloat("_BendAmount", 0f);
				value.currentBendValue = 0f;
				bendSettingsList[i] = value;
			}
		}
		for (int j = 0; j < playMenuObjects.Count; j++)
		{
			if (playMenuObjects[j] != null)
			{
				playMenuObjects[j].SetActive(value: false);
			}
		}
		if (bgText != null)
		{
			bgText.SetActive(value: false);
		}
		if (playButton != null)
		{
			playButtonTargetPos = playButton.localPosition;
			playButtonCurrentPos = playButtonTargetPos + new Vector3(1500f, 0f, 0f);
			playButton.localPosition = playButtonCurrentPos;
		}
		if (menuButton != null)
		{
			menuButtonTargetPos = menuButton.localPosition;
			menuButtonCurrentPos = menuButtonTargetPos + new Vector3(1500f, 0f, 0f);
			menuButton.localPosition = menuButtonCurrentPos;
		}
		if (exitButton != null)
		{
			exitButtonTargetPos = exitButton.localPosition;
			exitButtonCurrentPos = exitButtonTargetPos + new Vector3(-1500f, 0f, 0f);
			exitButton.localPosition = exitButtonCurrentPos;
		}
		if (titleText != null)
		{
			titleTextTargetPos = titleText.localPosition;
			titleTextCurrentPos = titleTextTargetPos + new Vector3(0f, 1200f, 0f);
			titleText.localPosition = titleTextCurrentPos;
		}
		if (creatorText != null)
		{
			creatorTextTargetPos = creatorText.localPosition;
			creatorTextCurrentPos = creatorTextTargetPos + new Vector3(-1500f, 0f, 0f);
			creatorText.localPosition = creatorTextCurrentPos;
		}
		if (versionText != null)
		{
			versionTextTargetPos = versionText.localPosition;
			versionTextCurrentPos = versionTextTargetPos + new Vector3(0f, -1200f, 0f);
			versionText.localPosition = versionTextCurrentPos;
		}
		if (titleImageShade != null)
		{
			shadeStartPos = titleImageShade.localPosition;
			shadeTargetLeftPos = shadeStartPos + new Vector3(shadeLeftOffset, 0f, 0f);
			shadeCurrentPos = shadeStartPos;
			titleImageShade.localPosition = shadeCurrentPos;
		}
		if (orangeFlashImage != null)
		{
			Color color = orangeFlashImage.color;
			color.a = 0f;
			orangeFlashImage.color = color;
		}
		if (bounceTargets != null)
		{
			for (int k = 0; k < bounceTargets.Count; k++)
			{
				if (bounceTargets[k] != null)
				{
					targetOriginalScales.Add(bounceTargets[k].localScale);
				}
				else
				{
					targetOriginalScales.Add(Vector3.one);
				}
			}
		}
		StartCoroutine(ExecuteMainMenuTimeline());
	}

	private IEnumerator ExecuteMainMenuTimeline()
	{
		yield return new WaitForSecondsRealtime(3f);
		if (menuAudioSource != null)
		{
			menuAudioSource.Play();
		}
		yield return new WaitForSecondsRealtime(1.2f);
		if (orangeFlashImage != null)
		{
			Color color = orangeFlashImage.color;
			color.a = 1f;
			orangeFlashImage.color = color;
		}
		triggerShadeSlide = true;
		if (bgText != null)
		{
			bgText.SetActive(value: true);
		}
		allowMusicBounce = true;
		Time.timeScale = 1f;
		for (int i = 0; i < playMenuObjects.Count; i++)
		{
			GameObject gameObject = playMenuObjects[i];
			if (gameObject != null)
			{
				gameObject.SetActive(value: true);
				Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
				if (componentInChildren != null)
				{
					componentInChildren.updateMode = AnimatorUpdateMode.Normal;
					componentInChildren.Rebind();
				}
			}
		}
		float fadeAlpha = 1f;
		while (fadeAlpha > 0f || Vector3.Distance(playButton.localPosition, playButtonTargetPos) > 0.1f)
		{
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			if (orangeFlashImage != null && fadeAlpha > 0f)
			{
				fadeAlpha -= unscaledDeltaTime * flashFadeSpeed;
				Color color2 = orangeFlashImage.color;
				color2.a = Mathf.Max(0f, fadeAlpha);
				orangeFlashImage.color = color2;
			}
			if (playButton != null)
			{
				playButtonCurrentPos = Vector3.Lerp(playButtonCurrentPos, playButtonTargetPos, unscaledDeltaTime * slideSpeed);
			}
			if (menuButton != null)
			{
				menuButtonCurrentPos = Vector3.Lerp(menuButtonCurrentPos, menuButtonTargetPos, unscaledDeltaTime * slideSpeed);
			}
			if (exitButton != null)
			{
				exitButtonCurrentPos = Vector3.Lerp(exitButtonCurrentPos, exitButtonTargetPos, unscaledDeltaTime * slideSpeed);
			}
			if (titleText != null)
			{
				titleTextCurrentPos = Vector3.Lerp(titleTextCurrentPos, titleTextTargetPos, unscaledDeltaTime * slideSpeed);
			}
			if (creatorText != null)
			{
				creatorTextCurrentPos = Vector3.Lerp(creatorTextCurrentPos, creatorTextTargetPos, unscaledDeltaTime * slideSpeed);
			}
			if (versionText != null)
			{
				versionTextCurrentPos = Vector3.Lerp(versionTextCurrentPos, versionTextTargetPos, unscaledDeltaTime * slideSpeed);
			}
			if (titleImageShade != null && triggerShadeSlide)
			{
				shadeCurrentPos = Vector3.Lerp(shadeCurrentPos, shadeTargetLeftPos, unscaledDeltaTime * shadeSlideSpeed);
				titleImageShade.localPosition = shadeCurrentPos;
			}
			yield return null;
		}
		if (playButton != null)
		{
			playButton.localPosition = playButtonTargetPos;
		}
		if (menuButton != null)
		{
			menuButton.localPosition = menuButtonTargetPos;
		}
		if (exitButton != null)
		{
			exitButton.localPosition = exitButtonTargetPos;
		}
		if (titleText != null)
		{
			titleText.localPosition = titleTextTargetPos;
		}
		if (creatorText != null)
		{
			creatorText.localPosition = creatorTextTargetPos;
		}
		if (versionText != null)
		{
			versionText.localPosition = versionTextTargetPos;
		}
		if (titleImageShade != null)
		{
			titleImageShade.localPosition = shadeTargetLeftPos;
		}
		isIntroTimelineDone = true;
	}

	private void Update()
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		if (!isIntroTimelineDone)
		{
			if (playButton != null)
			{
				playButton.localPosition = playButtonCurrentPos;
			}
			if (menuButton != null)
			{
				menuButton.localPosition = menuButtonCurrentPos;
			}
			if (exitButton != null)
			{
				exitButton.localPosition = exitButtonCurrentPos;
			}
			if (titleText != null)
			{
				titleText.localPosition = titleTextCurrentPos;
			}
			if (creatorText != null)
			{
				creatorText.localPosition = creatorTextCurrentPos;
			}
			if (versionText != null)
			{
				versionText.localPosition = versionTextCurrentPos;
			}
			if (titleImageShade != null && triggerShadeSlide)
			{
				shadeCurrentPos = Vector3.Lerp(shadeCurrentPos, shadeTargetLeftPos, unscaledDeltaTime * shadeSlideSpeed);
				titleImageShade.localPosition = shadeCurrentPos;
			}
		}
		else if (titleImageShade != null)
		{
			titleImageShade.localPosition = shadeTargetLeftPos;
		}
		if (!allowMusicBounce || !(menuAudioSource != null) || !menuAudioSource.isPlaying)
		{
			return;
		}
		menuAudioSource.GetSpectrumData(audioSamples, 0, FFTWindow.BlackmanHarris);
		float b = audioSamples[beatFrequency];
		smoothVolume = Mathf.Lerp(smoothVolume, b, unscaledDeltaTime * returnSpeed);
		waveTimer += unscaledDeltaTime;
		float num = Mathf.Sin(waveTimer * MathF.PI / bendTimeDuration);
		for (int i = 0; i < bendSettingsList.Count; i++)
		{
			ShaderTarget value = bendSettingsList[i];
			if (value.runtimeMaterial != null)
			{
				float b2 = num * value.maxBendSwayWidth * (1f + smoothVolume * bounceForce);
				value.currentBendValue = Mathf.Lerp(value.currentBendValue, b2, unscaledDeltaTime * leanChangeSpeed);
				value.runtimeMaterial.SetFloat("_BendAmount", value.currentBendValue);
				bendSettingsList[i] = value;
			}
		}
		float b3 = num * maxTiltAngle * (smoothVolume * bounceForce * 4f);
		smoothTiltValue = Mathf.Lerp(smoothTiltValue, b3, unscaledDeltaTime * tiltReturnSpeed);
		if (tiltTargets != null)
		{
			for (int j = 0; j < tiltTargets.Count; j++)
			{
				if (tiltTargets[j] != null)
				{
					tiltTargets[j].transform.localRotation = Quaternion.Euler(0f, 0f, smoothTiltValue);
				}
			}
		}
		float x = 1f + smoothVolume * bounceForce * 2.5f;
		float y = 1f - smoothVolume * bounceForce * 1.5f;
		Vector3 b4 = new Vector3(x, y, 1f);
		if (bounceTargets == null)
		{
			return;
		}
		for (int k = 0; k < bounceTargets.Count; k++)
		{
			if (bounceTargets[k] != null && k < targetOriginalScales.Count)
			{
				bounceTargets[k].localScale = Vector3.Scale(targetOriginalScales[k], b4);
			}
		}
	}
}
