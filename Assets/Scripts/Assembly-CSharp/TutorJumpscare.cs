using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorJumpscare : MonoBehaviour
{
	[Header("Tutor Baldi's normal sprite")]
	public SpriteRenderer tutorSprite;

	[Header("Jumpscare objects (sprite1, sprite2, sprite3...)")]
	public List<GameObject> jumpscares = new List<GameObject>();

	[Header("Timing")]
	public float timeBetweenScares = 10f;

	public float scareDuration = 5f;

	[Header("Optional")]
	public AudioSource audioSource;

	public AudioClip scareSound;

	public bool avoidRepeats = true;

	private int lastIndex = -1;

	private void Start()
	{
		foreach (GameObject jumpscare in jumpscares)
		{
			if (jumpscare != null)
			{
				jumpscare.SetActive(value: false);
			}
		}
		StartCoroutine(ScareLoop());
	}

	private IEnumerator ScareLoop()
	{
		while (true)
		{
			tutorSprite.enabled = true;
			yield return new WaitForSeconds(timeBetweenScares);
			if (jumpscares.Count == 0)
			{
				continue;
			}
			int index = Random.Range(0, jumpscares.Count);
			if (avoidRepeats && jumpscares.Count > 1)
			{
				while (index == lastIndex)
				{
					index = Random.Range(0, jumpscares.Count);
				}
			}
			lastIndex = index;
			tutorSprite.enabled = false;
			jumpscares[index].SetActive(value: true);
			if (audioSource != null && scareSound != null)
			{
				audioSource.PlayOneShot(scareSound);
			}
			yield return new WaitForSeconds(scareDuration);
			jumpscares[index].SetActive(value: false);
		}
	}
}
