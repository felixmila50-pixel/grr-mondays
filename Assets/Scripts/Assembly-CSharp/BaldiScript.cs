using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BaldiScript : MonoBehaviour
{
	[Header("Custom Slap Setup")]
	public float slapsPerSecond = 2.5f;

	public bool onlySlapAudioWhenSeeingPlayer;

	public bool enableSecondSlap = true;

	[Header("After Image Effect")]
	public bool enableAfterImage;

	public SpriteRenderer baldiSprite;

	public bool spawnOnSlapOnly;

	public float afterImageInterval = 0.05f;

	public float afterImageLifetime = 0.4f;

	public Color afterImageColor = new Color(1f, 1f, 1f, 0.6f);

	public float minMoveSpeed = 0.1f;

	[Header("Sight Jumpscare")]
	public bool enableSightJumpscare;

	public GameObject jumpscareObject;

	public AudioClip jumpscareSound;

	public float jumpscareDuration = 5f;

	public float jumpscareCooldown = 3f;

	public bool requireLoseSightToRetrigger = true;

	public bool cancelIfLostSight;

	private float afterImageTimer;

	private bool jumpscareActive;

	private bool wasSeeingPlayer;

	private float jumpscareCooldownTimer;

	private Coroutine jumpscareRoutine;

	private List<GameObject> activeGhosts = new List<GameObject>();

	public bool db;

	public float baseTime;

	public float speed;

	public float timeToMove;

	public float baldiAnger;

	public float baldiTempAnger;

	public float baldiWait;

	public float baldiSpeedScale;

	private float moveFrames;

	private float currentPriority;

	public bool antiHearing;

	public float antiHearingTime;

	public float vibrationDistance;

	public float angerRate;

	public float angerRateRate;

	public float angerFrequency;

	public float timeToAnger;

	public bool endless;

	public Transform player;

	public Transform wanderTarget;

	public AILocationSelectorScript wanderer;

	private AudioSource baldiAudio;

	public AudioClip slap;

	public AudioClip secondSlap;

	public Animator baldiAnimator;

	public float coolDown;

	private Vector3 previous;

	private bool rumble;

	private NavMeshAgent agent;

	public Animator Baldicator;

	private void Start()
	{
		baldiAudio = GetComponent<AudioSource>();
		agent = GetComponent<NavMeshAgent>();
		timeToMove = baseTime;
		Wander();
		if (PlayerPrefs.GetInt("Rumble") == 1)
		{
			rumble = true;
		}
		if (slapsPerSecond <= 0f)
		{
			slapsPerSecond = 0.01f;
		}
		if (baldiSprite == null)
		{
			baldiSprite = GetComponentInChildren<SpriteRenderer>();
		}
		if (jumpscareObject != null)
		{
			jumpscareObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (timeToMove > 0f)
		{
			timeToMove -= 1f * Time.deltaTime;
		}
		else
		{
			Move();
		}
		if (coolDown > 0f)
		{
			coolDown -= 1f * Time.deltaTime;
		}
		if (baldiTempAnger > 0f)
		{
			baldiTempAnger -= 0.02f * Time.deltaTime;
		}
		else
		{
			baldiTempAnger = 0f;
		}
		if (antiHearingTime > 0f)
		{
			antiHearingTime -= Time.deltaTime;
		}
		else
		{
			antiHearing = false;
		}
		if (endless)
		{
			if (timeToAnger > 0f)
			{
				timeToAnger -= 1f * Time.deltaTime;
			}
			else
			{
				timeToAnger = angerFrequency;
				GetAngry(angerRate);
				angerRate += angerRateRate;
			}
		}
		if (enableAfterImage && !spawnOnSlapOnly && baldiSprite != null && !jumpscareActive)
		{
			afterImageTimer -= Time.deltaTime;
			if (afterImageTimer <= 0f && agent.velocity.magnitude > minMoveSpeed)
			{
				SpawnAfterImage();
				afterImageTimer = afterImageInterval;
			}
		}
		if (jumpscareCooldownTimer > 0f)
		{
			jumpscareCooldownTimer -= Time.deltaTime;
		}
	}

	private void FixedUpdate()
	{
		if (moveFrames > 0f)
		{
			moveFrames--;
			agent.speed = speed;
		}
		else
		{
			agent.speed = 0f;
		}
		Vector3 direction = player.position - base.transform.position;
		if (Physics.Raycast(base.transform.position + Vector3.up * 2f, direction, out var hitInfo, float.PositiveInfinity, 769, QueryTriggerInteraction.Ignore) && hitInfo.transform != null && hitInfo.transform.tag == "Player")
		{
			db = true;
			TargetPlayer();
		}
		else
		{
			db = false;
		}
		if (enableSightJumpscare && db && !jumpscareActive && jumpscareCooldownTimer <= 0f && (!requireLoseSightToRetrigger || !wasSeeingPlayer))
		{
			jumpscareRoutine = StartCoroutine(SightJumpscare());
		}
		wasSeeingPlayer = db;
	}

	private IEnumerator SightJumpscare()
	{
		if (!(jumpscareObject == null))
		{
			jumpscareActive = true;
			if (baldiSprite != null)
			{
				baldiSprite.enabled = false;
			}
			jumpscareObject.SetActive(value: true);
			if (jumpscareSound != null && baldiAudio != null)
			{
				baldiAudio.PlayOneShot(jumpscareSound);
			}
			float t = 0f;
			while (t < jumpscareDuration && (!cancelIfLostSight || db))
			{
				t += Time.deltaTime;
				yield return null;
			}
			jumpscareObject.SetActive(value: false);
			if (baldiSprite != null)
			{
				baldiSprite.enabled = true;
			}
			jumpscareActive = false;
			jumpscareRoutine = null;
			jumpscareCooldownTimer = jumpscareCooldown;
		}
	}

	public void DisableSightJumpscare()
	{
		enableSightJumpscare = false;
		if (jumpscareRoutine != null)
		{
			StopCoroutine(jumpscareRoutine);
			jumpscareRoutine = null;
		}
		jumpscareActive = false;
		if (jumpscareObject != null)
		{
			jumpscareObject.SetActive(value: false);
		}
		if (baldiSprite != null)
		{
			baldiSprite.enabled = true;
		}
	}

	private void SpawnAfterImage()
	{
		GameObject gameObject = new GameObject("BaldiAfterImage");
		gameObject.transform.position = baldiSprite.transform.position;
		gameObject.transform.rotation = baldiSprite.transform.rotation;
		gameObject.transform.localScale = baldiSprite.transform.lossyScale;
		SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
		spriteRenderer.sprite = baldiSprite.sprite;
		spriteRenderer.flipX = baldiSprite.flipX;
		spriteRenderer.flipY = baldiSprite.flipY;
		spriteRenderer.sharedMaterial = baldiSprite.sharedMaterial;
		spriteRenderer.sortingLayerID = baldiSprite.sortingLayerID;
		spriteRenderer.sortingOrder = baldiSprite.sortingOrder - 1;
		spriteRenderer.color = afterImageColor;
		activeGhosts.Add(gameObject);
		StartCoroutine(FadeAfterImage(gameObject, spriteRenderer));
	}

	private IEnumerator FadeAfterImage(GameObject ghost, SpriteRenderer sr)
	{
		float t = 0f;
		Color startColor = afterImageColor;
		while (t < afterImageLifetime)
		{
			t += Time.deltaTime;
			if (ghost == null)
			{
				yield break;
			}
			if (baldiSprite != null)
			{
				ghost.transform.rotation = baldiSprite.transform.rotation;
			}
			Color color = startColor;
			color.a = Mathf.Lerp(startColor.a, 0f, t / afterImageLifetime);
			sr.color = color;
			yield return null;
		}
		activeGhosts.Remove(ghost);
		Object.Destroy(ghost);
	}

	private void OnDisable()
	{
		foreach (GameObject activeGhost in activeGhosts)
		{
			if (activeGhost != null)
			{
				Object.Destroy(activeGhost);
			}
		}
		activeGhosts.Clear();
	}

	private void Wander()
	{
		wanderer.GetNewTarget();
		agent.SetDestination(wanderTarget.position);
		coolDown = 1f;
		currentPriority = 0f;
	}

	public void TargetPlayer()
	{
		agent.SetDestination(player.position);
		coolDown = 1f;
		currentPriority = 0f;
	}

	private void Move()
	{
		if (base.transform.position == previous && coolDown < 0f)
		{
			Wander();
		}
		moveFrames = 10f;
		timeToMove = 1f / slapsPerSecond;
		previous = base.transform.position;
		if ((!onlySlapAudioWhenSeeingPlayer || db) && slap != null)
		{
			baldiAudio.PlayOneShot(slap);
		}
		if (enableSecondSlap && secondSlap != null)
		{
			baldiAudio.PlayOneShot(secondSlap);
		}
		baldiAnimator.SetTrigger("slap");
		if (enableAfterImage && spawnOnSlapOnly && baldiSprite != null && !jumpscareActive)
		{
			SpawnAfterImage();
		}
		if (rumble)
		{
			float num = Vector3.Distance(base.transform.position, player.position);
			if (num < vibrationDistance)
			{
				_ = num / vibrationDistance;
			}
		}
	}

	public void GetAngry(float value)
	{
		baldiAnger += value;
		if (baldiAnger < 0.5f)
		{
			baldiAnger = 0.5f;
		}
		baldiWait = -3f * baldiAnger / (baldiAnger + 2f / baldiSpeedScale) + 3f;
	}

	public void GetTempAngry(float value)
	{
		baldiTempAnger += value;
	}

	public void Hear(Vector3 soundLocation, float priority)
	{
		int num;
		object obj;
		if (!antiHearing)
		{
			num = ((priority >= currentPriority) ? 1 : 0);
			if (num != 0)
			{
				obj = "Baldicator_Look";
				goto IL_0026;
			}
		}
		else
		{
			num = 0;
		}
		obj = "Baldicator_Think";
		goto IL_0026;
		IL_0026:
		string stateName = (string)obj;
		if (num != 0)
		{
			agent.SetDestination(soundLocation);
			currentPriority = priority;
		}
		if (Baldicator != null)
		{
			Baldicator.Play(stateName, -1, 0f);
		}
	}

	public void ActivateAntiHearing(float t)
	{
		Wander();
		antiHearing = true;
		antiHearingTime = t;
	}
}
