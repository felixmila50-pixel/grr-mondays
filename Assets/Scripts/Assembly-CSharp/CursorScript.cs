using UnityEngine;
using UnityEngine.UI;

public class CursorScript : MonoBehaviour
{
	private Image cursor;

	public Transform player;

	public Camera playerCam;

	private void Start()
	{
		cursor = GetComponent<Image>();
	}

	private void Update()
	{
		if (Physics.Raycast(playerCam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo) && (hitInfo.collider.tag == "Door" || hitInfo.collider.tag == "Item" || hitInfo.collider.tag == "Notebook") && Vector3.Distance(player.transform.position, hitInfo.collider.transform.position) <= 10f && playerCam != null)
		{
			cursor.enabled = true;
		}
		else
		{
			cursor.enabled = false;
		}
	}
}
