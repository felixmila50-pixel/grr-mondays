using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class CloneAI : MonoBehaviour
{
	public enum HuntStyle
	{
		PredictAhead = 0,
		TakeShortcut = 1
	}

	[Header("Setup")]
	public HuntStyle behavior;

	public Transform player;

	public BaldiScript baldiScript;

	[Header("Settings")]
	public float leadTime = 3f;

	public float checkRate = 2.5f;

	private NavMeshAgent agent;

	private Vector3 lastPlayerPos;

	private Vector3 playerVel;

	private float timer;

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		baldiScript = GetComponent<BaldiScript>();
		if (player == null && baldiScript != null && baldiScript.player != null)
		{
			player = baldiScript.player;
		}
		if (player == null)
		{
			GameObject gameObject = GameObject.FindWithTag("Player");
			if (gameObject != null)
			{
				player = gameObject.transform;
			}
		}
		if (player != null)
		{
			lastPlayerPos = player.position;
		}
		timer = Random.Range(0f, checkRate);
	}

	private void Update()
	{
		if (player == null || agent == null || !agent.enabled || (baldiScript != null && baldiScript.speed <= 0f))
		{
			return;
		}
		playerVel = (player.position - lastPlayerPos) / Time.deltaTime;
		lastPlayerPos = player.position;
		timer += Time.deltaTime;
		switch (behavior)
		{
		case HuntStyle.PredictAhead:
			if (playerVel.magnitude > 0.5f)
			{
				if (NavMesh.SamplePosition(player.position + playerVel.normalized * leadTime * 4f, out var hit2, 8f, -1))
				{
					agent.SetDestination(hit2.position);
				}
			}
			else
			{
				agent.SetDestination(player.position);
			}
			break;
		case HuntStyle.TakeShortcut:
		{
			if (!(timer >= checkRate))
			{
				break;
			}
			timer = 0f;
			Vector3 vector = Random.insideUnitSphere * 12f;
			vector.y = 0f;
			if (NavMesh.SamplePosition(player.position + vector, out var hit, 10f, -1))
			{
				if (Vector3.Distance(hit.position, player.position) < Vector3.Distance(base.transform.position, player.position))
				{
					agent.SetDestination(hit.position);
				}
				else
				{
					agent.SetDestination(player.position);
				}
			}
			break;
		}
		}
	}
}
