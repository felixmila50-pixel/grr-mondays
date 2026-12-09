using UnityEngine;

public class HideTextTimer : MonoBehaviour
{
	[Header("Timer Settings")]
	public float secondsBeforeHide = 1f;

	private void OnEnable()
	{
		CancelInvoke("HideThisObject");
		Invoke("HideThisObject", secondsBeforeHide);
	}

	private void HideThisObject()
	{
		base.gameObject.SetActive(value: false);
	}
}
