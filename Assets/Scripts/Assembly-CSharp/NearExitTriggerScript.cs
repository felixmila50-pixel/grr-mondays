using UnityEngine;
using UnityEngine.SceneManagement;

public class NearExitTriggerScript : MonoBehaviour
{
	public GameControllerScript gc;

	public EntranceScript es;

	private void OnTriggerEnter(Collider other)
	{
		if (!gc.finaleMode || !other.CompareTag("Player"))
		{
			return;
		}
		if (gc.exitsReached < 3)
		{
			gc.ExitReached();
			es.Lower();
			if (gc.baldiScrpt != null && gc.baldiScrpt.isActiveAndEnabled)
			{
				gc.baldiScrpt.Hear(base.transform.position, 8f);
			}
		}
		else if (SceneManager.GetActiveScene().name == "School33")
		{
			SceneManager.LoadScene("Secret");
		}
	}
}
