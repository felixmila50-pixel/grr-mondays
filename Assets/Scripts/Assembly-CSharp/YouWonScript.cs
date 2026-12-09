using UnityEngine;
using UnityEngine.SceneManagement;

public class YouWonScript : MonoBehaviour
{
	private bool updateExecuted;

	private float delay = 10f;

	private void Start()
	{
	}

	private void Update()
	{
		if (!updateExecuted)
		{
			delay -= Time.deltaTime;
			if (delay <= 0f)
			{
				SceneManager.LoadSceneAsync("MainMenu");
				updateExecuted = true;
			}
		}
	}
}
