using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	[Header("Audio Setup")]
	public AudioSource audioSource;

	public AudioClip hoverSound;

	public AudioClip clickSound;

	public AudioClip backSound;

	public bool isBackButton;

	[Header("Zoom Settings")]
	public float hoverZoomScale = 1.1f;

	public float animationDuration = 0.3f;

	[Header("Color Highlights")]
	public Color normalColor = Color.white;

	public Color hoverColor = new Color(1f, 0.5f, 0f, 1f);

	private Image buttonImage;

	private Vector3 originalScale;

	private Vector3 targetScale;

	private Color targetColor;

	private float transitionProgress = 1f;

	private Vector3 scaleStart;

	private Color colorStart;

	private void Start()
	{
		buttonImage = GetComponent<Image>();
		originalScale = base.transform.localScale;
		if (buttonImage != null)
		{
			buttonImage.color = normalColor;
		}
		targetScale = originalScale;
		targetColor = normalColor;
	}

	private void Update()
	{
		if (transitionProgress < 1f)
		{
			transitionProgress += Time.unscaledDeltaTime / animationDuration;
			float t = Mathf.SmoothStep(0f, 1f, transitionProgress);
			base.transform.localScale = Vector3.Lerp(scaleStart, targetScale, t);
			if (buttonImage != null)
			{
				buttonImage.color = Color.Lerp(colorStart, targetColor, t);
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		scaleStart = base.transform.localScale;
		if (buttonImage != null)
		{
			colorStart = buttonImage.color;
		}
		targetScale = originalScale * hoverZoomScale;
		targetColor = hoverColor;
		transitionProgress = 0f;
		if (audioSource != null && hoverSound != null)
		{
			audioSource.PlayOneShot(hoverSound);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		scaleStart = base.transform.localScale;
		if (buttonImage != null)
		{
			colorStart = buttonImage.color;
		}
		targetScale = originalScale;
		targetColor = normalColor;
		transitionProgress = 0f;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (audioSource == null)
		{
			return;
		}
		if (isBackButton)
		{
			if (backSound != null)
			{
				audioSource.PlayOneShot(backSound);
			}
		}
		else if (clickSound != null)
		{
			audioSource.PlayOneShot(clickSound);
		}
	}

	private void OnDisable()
	{
		base.transform.localScale = originalScale;
		if (buttonImage != null)
		{
			buttonImage.color = normalColor;
		}
		targetScale = originalScale;
		targetColor = normalColor;
		transitionProgress = 1f;
	}
}
