using System.Collections;
using UnityEngine;

public class NotebookCutsceneController : MonoBehaviour
{
	[Header("Target Identity References")]
	public GameObject playerObject;

	public Transform mainCameraTransform;

	public Transform baldiFaceTarget;

	public Transform destinationTarget;

	[Header("Interpolation Settings")]
	public float speedToBaldi = 4f;

	public float speedToDestination = 5f;

	private bool isCutscenePlaying;

	private Vector3 cameraVelocity = Vector3.zero;

	public void StartNotebookCutscene()
	{
		if (!isCutscenePlaying)
		{
			if (playerObject != null && mainCameraTransform != null && baldiFaceTarget != null && destinationTarget != null)
			{
				StartCoroutine(CutsceneSequenceRoutine());
			}
			else
			{
				Debug.LogError("Cutscene Controller is missing inspector slot assignments!");
			}
		}
	}

	private IEnumerator CutsceneSequenceRoutine()
	{
		isCutscenePlaying = true;
		playerObject.GetComponent<MonoBehaviour>();
		CameraScript cameraScript = mainCameraTransform.GetComponent<CameraScript>();
		if (cameraScript != null)
		{
			cameraScript.enabled = false;
		}
		float timer = 0f;
		while (timer < 3f)
		{
			timer += Time.deltaTime;
			mainCameraTransform.position = Vector3.Lerp(mainCameraTransform.position, baldiFaceTarget.position, Time.deltaTime * speedToBaldi);
			mainCameraTransform.rotation = Quaternion.Slerp(mainCameraTransform.rotation, baldiFaceTarget.rotation, Time.deltaTime * speedToBaldi);
			yield return null;
		}
		mainCameraTransform.position = baldiFaceTarget.position;
		mainCameraTransform.rotation = baldiFaceTarget.rotation;
		timer = 0f;
		while (timer < 2f)
		{
			timer += Time.deltaTime;
			mainCameraTransform.position = Vector3.Lerp(mainCameraTransform.position, destinationTarget.position, Time.deltaTime * speedToDestination);
			mainCameraTransform.rotation = Quaternion.Slerp(mainCameraTransform.rotation, destinationTarget.rotation, Time.deltaTime * speedToDestination);
			yield return null;
		}
		mainCameraTransform.position = destinationTarget.position;
		mainCameraTransform.rotation = destinationTarget.rotation;
		playerObject.transform.position = destinationTarget.position;
		if (cameraScript != null)
		{
			cameraScript.enabled = true;
		}
		isCutscenePlaying = false;
		base.enabled = false;
	}
}
