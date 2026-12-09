using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlaytimeJumpscare : MonoBehaviour
{
	[Header("UI и Звуковые ссылки")]
	public GameObject jumpscareHolder;

	public Image jumpscareImage;

	public AudioSource audioSource;

	public AudioClip screamSound;

	[Header("Настройки времени")]
	public float displayDuration = 0.5f;

	public float fadeDuration = 0.3f;

	private Coroutine activeRoutine;

	private void Awake()
	{
		if (jumpscareHolder != null)
		{
			jumpscareHolder.SetActive(value: false);
		}
	}

	public void TriggerScare()
	{
		if (!(jumpscareHolder == null) && !(jumpscareImage == null))
		{
			if (activeRoutine != null)
			{
				StopCoroutine(activeRoutine);
			}
			jumpscareHolder.SetActive(value: true);
			activeRoutine = StartCoroutine(PlayScareSequence());
		}
	}

	private IEnumerator PlayScareSequence()
	{
		if (audioSource != null && screamSound != null)
		{
			audioSource.PlayOneShot(screamSound);
		}
		Color c = jumpscareImage.color;
		jumpscareImage.color = new Color(c.r, c.g, c.b, 1f);
		yield return new WaitForSeconds(displayDuration);
		float elapsed = 0f;
		while (elapsed < fadeDuration)
		{
			elapsed += Time.deltaTime;
			float a = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
			jumpscareImage.color = new Color(c.r, c.g, c.b, a);
			yield return null;
		}
		jumpscareHolder.SetActive(value: false);
		activeRoutine = null;
	}
}
