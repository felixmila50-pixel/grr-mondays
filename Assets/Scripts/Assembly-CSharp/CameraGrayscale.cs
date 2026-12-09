using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class CameraGrayscale : MonoBehaviour
{
	[Header("Shader Reference")]
	public Shader grayscaleShader;

	[Header("Color & Tone")]
	[Range(0f, 1f)]
	public float grayscale = 1f;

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

	private Material effectMaterial;

	private void OnEnable()
	{
		if (grayscaleShader == null)
		{
			grayscaleShader = Shader.Find("Custom/GrayscaleEffect");
		}
		if (grayscaleShader != null && grayscaleShader.isSupported)
		{
			effectMaterial = new Material(grayscaleShader);
			effectMaterial.hideFlags = HideFlags.HideAndDontSave;
		}
	}

	private void OnDisable()
	{
		if (effectMaterial != null)
		{
			Object.DestroyImmediate(effectMaterial);
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (effectMaterial != null)
		{
			effectMaterial.SetFloat("_Intensity", grayscale);
			effectMaterial.SetFloat("_Brightness", brightness);
			effectMaterial.SetFloat("_Contrast", contrast);
			effectMaterial.SetFloat("_Saturation", saturation);
			effectMaterial.SetFloat("_Sharpness", sharpness);
			effectMaterial.SetFloat("_Temperature", temperature);
			effectMaterial.SetFloat("_Vignette", vignette);
			Graphics.Blit(source, destination, effectMaterial);
		}
		else
		{
			Graphics.Blit(source, destination);
		}
	}
}
