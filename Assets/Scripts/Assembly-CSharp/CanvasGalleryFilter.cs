using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class CanvasGalleryFilter : MonoBehaviour
{
	[Header("Shader Reference")]
	public Shader uiGalleryShader;

	[Header("Color & Tone")]
	[Range(0f, 1f)]
	public float grayscale;

	[Range(-1f, 1f)]
	public float brightness;

	[Range(0f, 3f)]
	public float contrast = 1f;

	[Range(0f, 3f)]
	public float saturation = 1f;

	[Range(-1f, 1f)]
	public float temperature;

	[Header("Detail & Framing")]
	[Range(0f, 3f)]
	public float sharpness;

	[Range(0f, 2f)]
	public float vignette;

	private Material sharedMaterial;

	private readonly List<Graphic> managedGraphics = new List<Graphic>();

	private void OnEnable()
	{
		ApplyToChildren();
	}

	private void Update()
	{
		ApplyToChildren();
		UpdateProperties();
	}

	private void OnValidate()
	{
		ApplyToChildren();
		UpdateProperties();
	}

	private void ApplyToChildren()
	{
		if (uiGalleryShader == null)
		{
			uiGalleryShader = Shader.Find("Custom/UIGrayscale");
		}
		if (uiGalleryShader == null || !uiGalleryShader.isSupported)
		{
			return;
		}
		if (sharedMaterial == null || sharedMaterial.shader != uiGalleryShader)
		{
			if (sharedMaterial != null)
			{
				Object.DestroyImmediate(sharedMaterial);
			}
			sharedMaterial = new Material(uiGalleryShader);
			sharedMaterial.hideFlags = HideFlags.HideAndDontSave;
		}
		Graphic[] componentsInChildren = GetComponentsInChildren<Graphic>(includeInactive: true);
		managedGraphics.Clear();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null)
			{
				if (componentsInChildren[i].material != sharedMaterial)
				{
					componentsInChildren[i].material = sharedMaterial;
				}
				managedGraphics.Add(componentsInChildren[i]);
			}
		}
	}

	private void UpdateProperties()
	{
		if (!(sharedMaterial == null))
		{
			sharedMaterial.SetFloat("_Intensity", grayscale);
			sharedMaterial.SetFloat("_Brightness", brightness);
			sharedMaterial.SetFloat("_Contrast", contrast);
			sharedMaterial.SetFloat("_Saturation", saturation);
			sharedMaterial.SetFloat("_Sharpness", sharpness);
			sharedMaterial.SetFloat("_Temperature", temperature);
			sharedMaterial.SetFloat("_Vignette", vignette);
		}
	}

	private void OnDisable()
	{
		for (int i = 0; i < managedGraphics.Count; i++)
		{
			if (managedGraphics[i] != null)
			{
				managedGraphics[i].material = null;
			}
		}
		managedGraphics.Clear();
		if (sharedMaterial != null)
		{
			Object.DestroyImmediate(sharedMaterial);
		}
	}
}
