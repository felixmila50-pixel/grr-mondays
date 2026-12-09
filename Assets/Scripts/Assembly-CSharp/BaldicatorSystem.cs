using System.Collections;
using UnityEngine;

public class BaldicatorSystem : MonoBehaviour
{
	[Header("Animators Settings")]
	public Animator popupAnimator;

	public Animator heardAnimator;

	public Animator didntHeardAnimator;

	[Header("Animation State Names")]
	public string popupState = "Popup";

	public string heardState = "Heard";

	public string didntHeardState = "DidntHeard";

	private Coroutine activeSequenceCoroutine;

	public static BaldicatorSystem Instance { get; private set; }

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Start()
	{
		base.gameObject.SetActive(value: false);
	}

	public void OpenDoorTrigger()
	{
		if (activeSequenceCoroutine != null)
		{
			StopCoroutine(activeSequenceCoroutine);
		}
		base.gameObject.SetActive(value: true);
		activeSequenceCoroutine = StartCoroutine(ExecuteBaldicatorSequence());
	}

	private IEnumerator ExecuteBaldicatorSequence()
	{
		ResetAllAnimators();
		if (popupAnimator != null)
		{
			popupAnimator.gameObject.SetActive(value: true);
			popupAnimator.Play(popupState, 0, 0f);
			yield return new WaitForEndOfFrame();
			while (popupAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.98f)
			{
				yield return null;
			}
			popupAnimator.gameObject.SetActive(value: false);
		}
		bool flag = Random.value > 0.5f;
		Animator resultAnimator = (flag ? heardAnimator : didntHeardAnimator);
		string stateName = (flag ? heardState : didntHeardState);
		if (resultAnimator != null)
		{
			resultAnimator.gameObject.SetActive(value: true);
			resultAnimator.Play(stateName, 0, 0f);
			yield return new WaitForEndOfFrame();
			while (resultAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.98f)
			{
				yield return null;
			}
			resultAnimator.gameObject.SetActive(value: false);
		}
		base.gameObject.SetActive(value: false);
		activeSequenceCoroutine = null;
	}

	private void ResetAllAnimators()
	{
		if (popupAnimator != null)
		{
			popupAnimator.gameObject.SetActive(value: false);
		}
		if (heardAnimator != null)
		{
			heardAnimator.gameObject.SetActive(value: false);
		}
		if (didntHeardAnimator != null)
		{
			didntHeardAnimator.gameObject.SetActive(value: false);
		}
	}
}
