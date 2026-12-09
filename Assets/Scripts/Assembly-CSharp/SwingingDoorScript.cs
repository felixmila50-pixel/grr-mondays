using UnityEngine;

public class SwingingDoorScript : MonoBehaviour
{
	public GameControllerScript gc;

	public BaldiScript baldi;

	public MeshCollider barrier;

	public GameObject obstacle;

	public MeshCollider trigger;

	public MeshRenderer inside;

	public MeshRenderer outside;

	public Material closed;

	public Material open;

	public Material locked;

	public Material closedOutside;

	public Material openOutside;

	public Material lockedOutside;

	public AudioClip doorOpen;

	public AudioClip baldiDoor;

	private float openTime;

	private float lockTime;

	public bool bDoorOpen;

	public bool bDoorLocked;

	private bool requirementMet;

	private AudioSource myAudio;

	private void Start()
	{
		myAudio = GetComponent<AudioSource>();
		bDoorLocked = true;
	}

	private void Update()
	{
		if (!requirementMet && gc.notebooks >= 2)
		{
			requirementMet = true;
			UnlockDoor();
		}
		if (openTime > 0f)
		{
			openTime -= 1f * Time.deltaTime;
		}
		if (lockTime > 0f)
		{
			lockTime -= Time.deltaTime;
		}
		else if (bDoorLocked && requirementMet)
		{
			UnlockDoor();
		}
		if (openTime <= 0f && bDoorOpen && !bDoorLocked)
		{
			bDoorOpen = false;
			inside.material = closed;
			outside.material = closedOutside;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (!bDoorLocked)
		{
			bDoorOpen = true;
			inside.material = open;
			outside.material = openOutside;
			openTime = 2f;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((gc.notebooks < 2 && other.tag == "Player") || bDoorLocked)
		{
			return;
		}
		myAudio.PlayOneShot(doorOpen, 1f);
		if (!(other.tag == "Player"))
		{
			return;
		}
		if (baldi != null && baldi.isActiveAndEnabled)
		{
			baldi.Hear(base.transform.position, 1f);
		}
		BaldiScript[] array = Object.FindObjectsByType<BaldiScript>(FindObjectsSortMode.None);
		foreach (BaldiScript baldiScript in array)
		{
			if (baldiScript != null && baldiScript != baldi && baldiScript.isActiveAndEnabled)
			{
				baldiScript.Hear(base.transform.position, 1f);
			}
		}
	}

	public void LockDoor(float time)
	{
		barrier.enabled = true;
		obstacle.SetActive(value: true);
		bDoorLocked = true;
		lockTime = time;
		inside.material = locked;
		outside.material = lockedOutside;
	}

	private void UnlockDoor()
	{
		barrier.enabled = false;
		obstacle.SetActive(value: false);
		bDoorLocked = false;
		inside.material = closed;
		outside.material = closedOutside;
	}
}
