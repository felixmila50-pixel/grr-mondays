using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UIImageAnimator : MonoBehaviour
{
	[Header("Animation Frames")]
	public Sprite[] animationFrames;

	[Header("Pacing Settings")]
	public float delayPerFrame = 0.1f;

	public bool loopAnimation = true;

	private Image targetImage;

	private int currentFrameIndex;

	private float frameTimer;

	private bool isAnimationPlaying = true;

	private void Start()
	{
		targetImage = GetComponent<Image>();
		if (targetImage != null && animationFrames != null && animationFrames.Length != 0)
		{
			targetImage.sprite = animationFrames[0];
		}
	}

	private void Update()
	{
		if (targetImage == null || animationFrames == null || animationFrames.Length == 0 || !isAnimationPlaying)
		{
			return;
		}
		frameTimer += Time.unscaledDeltaTime;
		if (!(frameTimer >= delayPerFrame))
		{
			return;
		}
		frameTimer -= delayPerFrame;
		currentFrameIndex++;
		if (currentFrameIndex >= animationFrames.Length)
		{
			if (loopAnimation)
			{
				currentFrameIndex = 0;
			}
			else
			{
				currentFrameIndex = animationFrames.Length - 1;
				isAnimationPlaying = false;
			}
		}
		targetImage.sprite = animationFrames[currentFrameIndex];
	}

	public void PlayAnimation()
	{
		isAnimationPlaying = true;
	}

	public void PauseAnimation()
	{
		isAnimationPlaying = false;
	}

	public void ResetAnimation()
	{
		currentFrameIndex = 0;
		frameTimer = 0f;
		if (targetImage != null && animationFrames != null && animationFrames.Length != 0)
		{
			targetImage.sprite = animationFrames[0];
		}
	}
}
