using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameControllerScript : MonoBehaviour
{
	private bool forceOrangeFog;

	public CursorControllerScript cursorController;

	public PlayerScript player;

	public Transform playerTransform;

	public CharacterController playerCharacter;

	public Collider playerCollider;

	public AILocationSelectorScript AILocationSelector;

	public Transform cameraTransform;

	public Camera playerCamera;

	private int cullingMask;

	public EntranceScript entrance_0;

	public EntranceScript entrance_1;

	public EntranceScript entrance_2;

	public EntranceScript entrance_3;

	public GameObject baldiTutor;

	public GameObject baldi;

	public BaldiScript baldiScrpt;

	public AudioClip aud_Prize;

	public AudioClip aud_PrizeMobile;

	public AudioClip aud_AllNotebooks;

	public AudioClip aud_Teleport;

	private bool flipped;

	public GameObject principal;

	public GameObject crafters;

	public GameObject playtime;

	public PlaytimeScript playtimeScript;

	public GameObject gottaSweep;

	public GameObject bully;

	public GameObject firstPrize;

	public GameObject TestEnemy;

	public FirstPrizeScript firstPrizeScript;

	public GameObject quarter;

	public AudioSource tutorBaldi;

	public RectTransform boots;

	public string mode;

	public int notebooks;

	public int failedNotebooks;

	public bool spoopMode;

	public bool finaleMode;

	public bool debugMode;

	public bool mouseLocked;

	public int exitsReached;

	public int itemSelected;

	public int[] item = new int[3];

	public int[] itemUses = new int[3];

	public RawImage[] itemSlot = new RawImage[3];

	private string[] itemNames = new string[12]
	{
		"#Nothing", "#Energy flavored Zesty Bar", "#Yellow Door Lock", "#Principal's Keys", "#GRRSODA", "#Quarter", "#GRRMONDAYaldi Anti Hearing and Disorienting Tape", "#Alarm Clock", "#WD-NoSquee (Door Type)", "#Safety Scissors",
		"#Big Ol' Boots", "#Teleportation Teleporter"
	};

	public TMP_Text itemText;

	public Texture[] itemTextures = new Texture[10];

	public GameObject bsodaSpray;

	public GameObject alarmClock;

	public TMP_Text notebookCount;

	public GameObject pauseMenu;

	public string ExitGameScene;

	public GameObject highScoreText;

	public GameObject warning;

	public GameObject reticle;

	public RectTransform itemSelect;

	public int[] itemSelectOffset;

	public int itemSelectPosition;

	private bool gamePaused;

	public bool IsPaused => gamePaused;

	private bool learningActive;

	private float gameOverDelay;

	public string GameOverScene;

	private AudioSource audioDevice;

	public AudioClip aud_Soda;

	public AudioClip aud_Spray;

	public AudioClip aud_buzz;

	public AudioClip aud_Hang;

	public AudioClip aud_MachineQuiet;

	public AudioClip aud_MachineStart;

	public AudioClip aud_MachineRev;

	public AudioClip aud_MachineLoop;

	public AudioClip aud_Switch;

	public AudioSource schoolMusic;

	public AudioSource learnMusic;

	public GameObject notebookText;

	public AudioClip notebookSound;

	public GameObject OItext;

	public GameObject ILTtext;

	public AudioSource thirdNotebookMusic;

	[Header("2nd exit fog sound")]
	public AudioSource fogAudioSource;

	[Header("Cutscene")]
	public Transform baldiFaceTarget;

	public Transform destinationTarget;

	public float speedToBaldi = 4f;

	public float speedToDestination = 5f;

	private bool isCutsceneRunning;

	public bool boostSpeedAfterThirdNotebook;

	public FirstExitEvents firstExitEvents;

	[Header("Other Baldis")]
	public GameObject OIbaldi;

	public GameObject ILTbaldi;

	public GameObject TUTOROIbaldi;

	public GameObject TUTORILTbaldi;

	[Header("SchoolTBB")]
	public int tbbFinalGoal = 27;

	[Header("Collectible Goal")]
	public int finalGoal = 27;

	private void Start()
	{
		cullingMask = playerCamera.cullingMask;
		audioDevice = GetComponent<AudioSource>();
		mode = PlayerPrefs.GetString("CurrentMode");
		if (mode == "endless")
		{
			baldiScrpt.endless = true;
		}
		schoolMusic.Play();
		LockMouse();
		UpdateNotebookCount();
		itemSelected = 0;
		gameOverDelay = 0.5f;
	}

	private void Update()
	{
		if (forceOrangeFog)
		{
			ApplyOrangeFogSettings();
		}
		if (!learningActive)
		{
			if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.PauseOrCancel) && !player.gameOver)
			{
				if (!gamePaused)
				{
					PauseGame();
				}
				else
				{
					UnpauseGame();
				}
			}
			if (Input.GetKeyDown(KeyCode.Y) & gamePaused)
			{
				ExitGame();
			}
			else if (Input.GetKeyDown(KeyCode.N) & gamePaused)
			{
				UnpauseGame();
			}
			if (!gamePaused & (Time.timeScale != 1f))
			{
				Time.timeScale = 1f;
			}
			if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.UseItem) && Time.timeScale != 0f)
			{
				UseItem();
			}
			if (Input.GetAxis("Mouse ScrollWheel") > 0f && Time.timeScale != 0f)
			{
				DecreaseItemSelection();
			}
			else if (Input.GetAxis("Mouse ScrollWheel") < 0f && Time.timeScale != 0f)
			{
				IncreaseItemSelection();
			}
			if (Time.timeScale != 0f)
			{
				if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Slot0))
				{
					itemSelected = 0;
					UpdateItemSelection();
				}
				else if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Slot1))
				{
					itemSelected = 1;
					UpdateItemSelection();
				}
				else if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Slot2))
				{
					itemSelected = 2;
					UpdateItemSelection();
				}
			}
		}
		else if (Time.timeScale != 0f)
		{
			Time.timeScale = 0f;
		}
		if ((player.stamina < 0f) & !warning.activeSelf)
		{
			warning.SetActive(value: true);
		}
		else if ((player.stamina > 0f) & warning.activeSelf)
		{
			warning.SetActive(value: false);
		}
		if (player.gameOver)
		{
			if (mode == "endless" && notebooks > PlayerPrefs.GetInt("HighBooks") && !highScoreText.activeSelf)
			{
				highScoreText.SetActive(value: true);
			}
			Time.timeScale = 0f;
			gameOverDelay -= Time.unscaledDeltaTime * 0.5f;
			playerCamera.farClipPlane = gameOverDelay * 400f;
			audioDevice.PlayOneShot(aud_buzz);
			if (gameOverDelay <= 0f)
			{
				if (mode == "endless")
				{
					if (notebooks > PlayerPrefs.GetInt("HighBooks"))
					{
						PlayerPrefs.SetInt("HighBooks", notebooks);
					}
					PlayerPrefs.SetInt("CurrentBooks", notebooks);
				}
				Time.timeScale = 1f;
				SceneManager.LoadScene(GameOverScene);
			}
		}
		if (finaleMode && !audioDevice.isPlaying && exitsReached == 3)
		{
			audioDevice.clip = aud_MachineLoop;
			audioDevice.loop = true;
			audioDevice.Play();
		}
	}

	private void UpdateNotebookCount()
	{
		string text;
		switch (SceneManager.GetActiveScene().name)
		{
		case "SchoolTBB":
			text = "Hearts";
			break;
		case "School":
		case "School33":
		case "SchoolTriple":
		case "SchoolChaos":
			text = "Mondays";
			break;
		default:
			text = "Notebooks";
			break;
		}
		if (mode == "story")
		{
			int num = ((notebooks < 3) ? 3 : finalGoal);
			notebookCount.text = notebooks + "/" + num + " " + text;
			if (notebooks == finalGoal)
			{
				ActivateFinaleMode();
			}
		}
		else
		{
			notebookCount.text = notebooks + " " + text;
		}
	}

	public void CollectNotebookWithCutscene(BaldiScript bsc, GameObject learningGamePrefab)
	{
		CollectNotebook();
		if (notebooks == 3)
		{
			StartCoroutine(ExecuteCentralControllerCutscene(bsc, learningGamePrefab));
		}
		else
		{
			SpawnMathGameWindow(bsc, learningGamePrefab);
		}
	}

	public void CollectNotebook()
	{
		notebooks++;
		if (notebooks == 3 && boostSpeedAfterThirdNotebook && player != null)
		{
			if (SceneManager.GetActiveScene().name == "SchoolChaos")
			{
				player.walkSpeed = 45f;
				player.runSpeed = 60f;
			}
			else
			{
				player.walkSpeed = 35f;
				player.runSpeed = 45f;
			}
		}
		string text = SceneManager.GetActiveScene().name;
		if (notebookText != null)
		{
			notebookText.SetActive(value: true);
		}
		if (text == "SchoolTriple")
		{
			if (OItext != null)
			{
				OItext.SetActive(value: true);
			}
			if (ILTtext != null)
			{
				ILTtext.SetActive(value: true);
			}
		}
		Invoke("HideNotebookText", 1f);
		if (audioDevice != null && notebookSound != null)
		{
			audioDevice.PlayOneShot(notebookSound);
		}
		if (notebooks == 3 && CutsceneManager.Instance != null && player != null)
		{
			CutsceneManager.Instance.StartNotebookCutscene(player.gameObject);
		}
		UpdateNotebookCount();
	}

	private void HideNotebookText()
	{
		if (notebookText != null)
		{
			notebookText.SetActive(value: false);
		}
		if (OItext != null)
		{
			OItext.SetActive(value: false);
		}
		if (ILTtext != null)
		{
			ILTtext.SetActive(value: false);
		}
	}

	private GameObject SpawnMathGameWindow(BaldiScript bsc, GameObject learningGamePrefab)
	{
		GameObject obj = Object.Instantiate(learningGamePrefab);
		obj.GetComponent<MathGameScript>().gc = this;
		obj.GetComponent<MathGameScript>().baldiScript = bsc;
		obj.GetComponent<MathGameScript>().playerPosition = player.transform.position;
		return obj;
	}

	private IEnumerator ExecuteCentralControllerCutscene(BaldiScript bsc, GameObject learningGamePrefab)
	{
		isCutsceneRunning = true;
		Transform camTransform = Camera.main.transform;
		CameraScript customCameraSystem = camTransform.GetComponent<CameraScript>();
		if (customCameraSystem != null)
		{
			customCameraSystem.enabled = false;
		}
		MonoBehaviour mouseRotationScript = camTransform.GetComponent("MouseLook") as MonoBehaviour;
		if (mouseRotationScript == null)
		{
			mouseRotationScript = player.GetComponent("MouseLook") as MonoBehaviour;
		}
		if (mouseRotationScript == null)
		{
			mouseRotationScript = player.GetComponent("PlayerScript") as MonoBehaviour;
		}
		if (mouseRotationScript != null)
		{
			mouseRotationScript.enabled = false;
		}
		GameObject cutsceneMathGame = SpawnMathGameWindow(bsc, learningGamePrefab);
		if (cutsceneMathGame != null)
		{
			cutsceneMathGame.SetActive(value: false);
		}
		float originalBaldiSpeed = 0f;
		if (bsc != null)
		{
			originalBaldiSpeed = bsc.speed;
			bsc.speed = 0f;
		}
		float timelineTimer = 0f;
		while (timelineTimer < 3f)
		{
			timelineTimer += Time.deltaTime;
			camTransform.position = Vector3.Lerp(camTransform.position, baldiFaceTarget.position, Time.deltaTime * speedToBaldi);
			Quaternion b = baldiFaceTarget.rotation * Quaternion.Euler(0f, 180f, 0f);
			camTransform.rotation = Quaternion.Slerp(camTransform.rotation, b, Time.deltaTime * speedToBaldi);
			yield return null;
		}
		camTransform.position = baldiFaceTarget.position;
		camTransform.rotation = baldiFaceTarget.rotation * Quaternion.Euler(0f, 180f, 0f);
		timelineTimer = 0f;
		Vector3 fixedFacePosition = camTransform.position;
		while (timelineTimer < 3f)
		{
			timelineTimer += Time.deltaTime;
			Vector3 vector = new Vector3(Random.Range(-0.12f, 0.12f), Random.Range(-0.12f, 0.12f), 0f);
			camTransform.position = fixedFacePosition + vector;
			yield return null;
		}
		timelineTimer = 0f;
		while (timelineTimer < 2f)
		{
			timelineTimer += Time.deltaTime;
			camTransform.position = Vector3.Lerp(camTransform.position, destinationTarget.position, Time.deltaTime * speedToDestination);
			camTransform.rotation = Quaternion.Slerp(camTransform.rotation, destinationTarget.rotation, Time.deltaTime * speedToDestination);
			yield return null;
		}
		camTransform.position = destinationTarget.position;
		camTransform.rotation = destinationTarget.rotation;
		player.transform.position = destinationTarget.position;
		if (customCameraSystem != null)
		{
			customCameraSystem.enabled = true;
		}
		if (mouseRotationScript != null)
		{
			mouseRotationScript.enabled = true;
		}
		if (bsc != null)
		{
			bsc.speed = originalBaldiSpeed;
		}
		if (cutsceneMathGame != null)
		{
			cutsceneMathGame.SetActive(value: true);
		}
		isCutsceneRunning = false;
	}

	public void LockMouse()
	{
		if (!learningActive)
		{
			cursorController.LockCursor();
			mouseLocked = true;
			reticle.SetActive(value: true);
		}
	}

	public void UnlockMouse()
	{
		cursorController.UnlockCursor();
		mouseLocked = false;
		reticle.SetActive(value: false);
	}

	public void PauseGame()
	{
		if (!learningActive)
		{
			UnlockMouse();
			Time.timeScale = 0f;
			gamePaused = true;
			pauseMenu.SetActive(value: true);
		}
	}

	public void ExitGame()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene(ExitGameScene);
	}

	public void UnpauseGame()
	{
		Time.timeScale = 1f;
		gamePaused = false;
		pauseMenu.SetActive(value: false);
		LockMouse();
	}

	public void ActivateSpoopMode()
	{
		spoopMode = true;
		entrance_0.Lower();
		entrance_1.Lower();
		entrance_2.Lower();
		entrance_3.Lower();
		if (baldiTutor != null)
		{
			baldiTutor.SetActive(value: false);
		}
		if (TUTOROIbaldi != null)
		{
			TUTOROIbaldi.SetActive(value: false);
		}
		if (TUTORILTbaldi != null)
		{
			TUTORILTbaldi.SetActive(value: false);
		}
		baldi.SetActive(value: true);
		principal.SetActive(value: false);
		switch (SceneManager.GetActiveScene().name)
		{
		case "SchoolTBB":
			if (crafters != null)
			{
				crafters.SetActive(value: false);
			}
			if (playtime != null)
			{
				playtime.SetActive(value: false);
			}
			if (gottaSweep != null)
			{
				gottaSweep.SetActive(value: false);
			}
			if (bully != null)
			{
				bully.SetActive(value: false);
			}
			if (firstPrize != null)
			{
				firstPrize.SetActive(value: false);
			}
			if (principal != null)
			{
				principal.SetActive(value: false);
			}
			if (OIbaldi != null)
			{
				OIbaldi.SetActive(value: false);
			}
			if (ILTbaldi != null)
			{
				ILTbaldi.SetActive(value: false);
			}
			break;
		case "SchoolTriple":
		case "School33":
		case "SchoolChaos":
			if (crafters != null)
			{
				crafters.SetActive(value: false);
			}
			if (playtime != null)
			{
				playtime.SetActive(value: false);
			}
			if (gottaSweep != null)
			{
				gottaSweep.SetActive(value: false);
			}
			if (bully != null)
			{
				bully.SetActive(value: false);
			}
			if (firstPrize != null)
			{
				firstPrize.SetActive(value: false);
			}
			if (OIbaldi != null)
			{
				OIbaldi.SetActive(value: true);
			}
			if (ILTbaldi != null)
			{
				ILTbaldi.SetActive(value: true);
			}
			break;
		default:
			if (crafters != null)
			{
				crafters.SetActive(value: true);
			}
			if (playtime != null)
			{
				playtime.SetActive(value: true);
			}
			if (gottaSweep != null)
			{
				gottaSweep.SetActive(value: true);
			}
			if (bully != null)
			{
				bully.SetActive(value: true);
			}
			if (firstPrize != null)
			{
				firstPrize.SetActive(value: true);
			}
			break;
		}
		audioDevice.PlayOneShot(aud_Hang);
		learnMusic.Stop();
		schoolMusic.Stop();
		if (SceneManager.GetActiveScene().name == "SchoolChaos")
		{
			thirdNotebookMusic.PlayDelayed(20f);
		}
		else
		{
			thirdNotebookMusic.Play();
		}
	}

	private void ActivateFinaleMode()
	{
		finaleMode = true;
		entrance_0.Raise();
		entrance_1.Raise();
		entrance_2.Raise();
		entrance_3.Raise();
	}

	public void GetAngry(float value)
	{
		if (!spoopMode)
		{
			ActivateSpoopMode();
		}
		baldiScrpt.GetAngry(value);
	}

	public void ActivateLearningGame()
	{
		learningActive = true;
		UnlockMouse();
		tutorBaldi.Stop();
		if (!spoopMode)
		{
			schoolMusic.Stop();
			learnMusic.Play();
		}
	}

	public void DeactivateLearningGame(GameObject subject)
	{
		playerCamera.cullingMask = cullingMask;
		learningActive = false;
		Object.Destroy(subject);
		LockMouse();
		if (player.stamina < 100f)
		{
			player.stamina = 100f;
		}
		if (!spoopMode)
		{
			learnMusic.Stop();
		}
		if ((notebooks == 1) & !spoopMode)
		{
			quarter.SetActive(value: true);
			tutorBaldi.PlayOneShot(aud_Prize);
		}
		else if ((notebooks == 27) & (mode == "story"))
		{
			audioDevice.PlayOneShot(aud_AllNotebooks, 0.8f);
		}
	}

	private void IncreaseItemSelection()
	{
		itemSelected++;
		if (itemSelected > 2)
		{
			itemSelected = 0;
		}
		itemSelect.anchoredPosition = new Vector3(itemSelectOffset[itemSelected], itemSelectPosition);
		UpdateItemName();
	}

	private void DecreaseItemSelection()
	{
		itemSelected--;
		if (itemSelected < 0)
		{
			itemSelected = 2;
		}
		itemSelect.anchoredPosition = new Vector3(itemSelectOffset[itemSelected], itemSelectPosition);
		UpdateItemName();
	}

	private void UpdateItemSelection()
	{
		itemSelect.anchoredPosition = new Vector3(itemSelectOffset[itemSelected], itemSelectPosition);
		UpdateItemName();
	}

	public void CollectItem(int item_ID)
	{
		int num = itemSelected;
		if (item[0] == 0)
		{
			num = 0;
		}
		else if (item[1] == 0)
		{
			num = 1;
		}
		else if (item[2] == 0)
		{
			num = 2;
		}
		item[num] = item_ID;
		itemSlot[num].texture = itemTextures[item_ID];
		itemSlot[num].color = new Color(1f, 1f, 1f, 1f);
		if (item_ID == 4 && SceneManager.GetActiveScene().name == "SchoolChaos")
		{
			itemUses[num] = 2;
		}
		else
		{
			itemUses[num] = 1;
		}
		UpdateItemName();
	}

	private void UseItem()
	{
		if (item[itemSelected] == 0)
		{
			return;
		}
		if (item[itemSelected] == 1)
		{
			player.stamina = player.maxStamina * 2f;
			ResetItem();
		}
		else if (item[itemSelected] == 2)
		{
			if (Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo) && ((hitInfo.collider.tag == "SwingingDoor") & (Vector3.Distance(playerTransform.position, hitInfo.transform.position) <= 10f)))
			{
				hitInfo.collider.gameObject.GetComponent<SwingingDoorScript>().LockDoor(15f);
				ResetItem();
			}
		}
		else if (item[itemSelected] == 3)
		{
			if (Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo2) && ((hitInfo2.collider.tag == "Door") & (Vector3.Distance(playerTransform.position, hitInfo2.transform.position) <= 10f)))
			{
				DoorScript component = hitInfo2.collider.gameObject.GetComponent<DoorScript>();
				if (component.DoorLocked)
				{
					component.UnlockDoor();
					component.OpenDoor();
					ResetItem();
				}
			}
		}
		else if (item[itemSelected] == 4)
		{
			Object.Instantiate(bsodaSpray, playerTransform.position, cameraTransform.rotation);
			player.ResetGuilt("drink", 1f);
			audioDevice.PlayOneShot(aud_Soda);
			itemUses[itemSelected]--;
			if (itemUses[itemSelected] > 0)
			{
				itemSlot[itemSelected].color = new Color(1f, 1f, 1f, 0.5f);
				UpdateItemName();
			}
			else
			{
				itemSlot[itemSelected].color = new Color(1f, 1f, 1f, 1f);
				ResetItem();
			}
		}
		else if (item[itemSelected] == 5)
		{
			if (Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo3))
			{
				if ((hitInfo3.collider.name == "BSODAMachine") & (Vector3.Distance(playerTransform.position, hitInfo3.transform.position) <= 10f))
				{
					ResetItem();
					CollectItem(4);
				}
				else if ((hitInfo3.collider.name == "ZestyMachine") & (Vector3.Distance(playerTransform.position, hitInfo3.transform.position) <= 10f))
				{
					ResetItem();
					CollectItem(1);
				}
				else if ((hitInfo3.collider.name == "PayPhone") & (Vector3.Distance(playerTransform.position, hitInfo3.transform.position) <= 10f))
				{
					hitInfo3.collider.gameObject.GetComponent<TapePlayerScript>().Play();
					ResetItem();
				}
			}
		}
		else if (item[itemSelected] == 6)
		{
			if (Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo4) && ((hitInfo4.collider.name == "TapePlayer") & (Vector3.Distance(playerTransform.position, hitInfo4.transform.position) <= 10f)))
			{
				hitInfo4.collider.gameObject.GetComponent<TapePlayerScript>().Play();
				ResetItem();
			}
		}
		else if (item[itemSelected] == 7)
		{
			Object.Instantiate(alarmClock, playerTransform.position, cameraTransform.rotation).GetComponent<AlarmClockScript>().baldi = baldiScrpt;
			ResetItem();
		}
		else if (item[itemSelected] == 8)
		{
			if (Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo5) && ((hitInfo5.collider.tag == "Door") & (Vector3.Distance(playerTransform.position, hitInfo5.transform.position) <= 10f)))
			{
				hitInfo5.collider.gameObject.GetComponent<DoorScript>().SilenceDoor();
				ResetItem();
				audioDevice.PlayOneShot(aud_Spray);
			}
		}
		else if (item[itemSelected] == 9)
		{
			Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f));
			RaycastHit hitInfo6;
			if (player.jumpRope)
			{
				player.DeactivateJumpRope();
				playtimeScript.Disappoint();
				ResetItem();
			}
			else if (Physics.Raycast(ray, out hitInfo6) && hitInfo6.collider.name == "1st Prize")
			{
				firstPrizeScript.GoCrazy();
				ResetItem();
			}
		}
		else if (item[itemSelected] == 10)
		{
			player.ActivateBoots();
			StartCoroutine(BootAnimation());
			ResetItem();
		}
		else if (item[itemSelected] == 11)
		{
			StartCoroutine(Teleporter());
			ResetItem();
		}
	}

	private IEnumerator BootAnimation()
	{
		float time = 15f;
		float height = 375f;
		boots.gameObject.SetActive(value: true);
		Vector3 localPosition;
		while (height > -375f)
		{
			height -= 375f * Time.deltaTime;
			time -= Time.deltaTime;
			localPosition = boots.localPosition;
			localPosition.y = height;
			boots.localPosition = localPosition;
			yield return null;
		}
		localPosition = boots.localPosition;
		localPosition.y = -375f;
		boots.localPosition = localPosition;
		boots.gameObject.SetActive(value: false);
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		boots.gameObject.SetActive(value: true);
		while (height < 375f)
		{
			height += 375f * Time.deltaTime;
			localPosition = boots.localPosition;
			localPosition.y = height;
			boots.localPosition = localPosition;
			yield return null;
		}
		localPosition = boots.localPosition;
		localPosition.y = 375f;
		boots.localPosition = localPosition;
		boots.gameObject.SetActive(value: false);
	}

	private IEnumerator Teleporter()
	{
		playerCharacter.enabled = false;
		playerCollider.enabled = false;
		int teleports = Random.Range(12, 16);
		int teleportCount = 0;
		float baseTime = 0.2f;
		float currentTime = baseTime;
		float increaseFactor = 1.1f;
		while (teleportCount < teleports)
		{
			currentTime -= Time.deltaTime;
			if (currentTime < 0f)
			{
				Teleport();
				teleportCount++;
				baseTime *= increaseFactor;
				currentTime = baseTime;
			}
			if (flipped)
			{
				player.height = 6f;
			}
			else
			{
				player.height = 4f;
			}
			yield return null;
		}
		playerCharacter.enabled = true;
		playerCollider.enabled = true;
	}

	private void Teleport()
	{
		AILocationSelector.GetNewTarget();
		player.transform.position = AILocationSelector.transform.position + Vector3.up * player.height;
		audioDevice.PlayOneShot(aud_Teleport);
	}

	private void ResetItem()
	{
		item[itemSelected] = 0;
		itemUses[itemSelected] = 0;
		itemSlot[itemSelected].texture = itemTextures[0];
		itemSlot[itemSelected].color = new Color(1f, 1f, 1f, 1f);
		UpdateItemName();
	}

	public void LoseItem(int id)
	{
		item[id] = 0;
		itemUses[id] = 0;
		itemSlot[id].texture = itemTextures[0];
		itemSlot[id].color = new Color(1f, 1f, 1f, 1f);
		UpdateItemName();
	}

	private void UpdateItemName()
	{
		if (item[itemSelected] == 4 && SceneManager.GetActiveScene().name == "SchoolChaos")
		{
			itemText.text = itemNames[4] + " (" + itemUses[itemSelected] + ")";
		}
		else
		{
			itemText.text = itemNames[item[itemSelected]];
		}
	}

	public void ExitReached()
	{
		exitsReached++;
		bool flag = SceneManager.GetActiveScene().name == "SchoolTBB";
		if (exitsReached == 1)
		{
			Color color = (RenderSettings.ambientLight = (flag ? Color.white : new Color(1f, 0.45f, 0f, 1f)));
			Light[] array = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
			foreach (Light light in array)
			{
				if (light.type == LightType.Directional)
				{
					light.color = color;
					break;
				}
			}
			audioDevice.PlayOneShot(aud_Switch, 0.8f);
			audioDevice.clip = aud_MachineQuiet;
			audioDevice.loop = true;
			audioDevice.Play();
			if (flag)
			{
				if (firstExitEvents != null)
				{
					firstExitEvents.TriggerFirstExit();
				}
				if (baldi != null)
				{
					BaldiScript component = baldi.GetComponent<BaldiScript>();
					if (component != null)
					{
						component.DisableSightJumpscare();
					}
				}
			}
		}
		if (exitsReached == 2)
		{
			audioDevice.PlayOneShot(aud_Switch, 0.8f);
			audioDevice.volume = 0.8f;
			audioDevice.clip = aud_MachineStart;
			audioDevice.loop = false;
			if (fogAudioSource != null)
			{
				fogAudioSource.loop = false;
			}
			audioDevice.Play();
		}
		if (exitsReached == 3)
		{
			audioDevice.PlayOneShot(aud_Switch, 0.8f);
			audioDevice.clip = aud_MachineRev;
			audioDevice.loop = false;
			audioDevice.Play();
		}
	}

	private void ApplyOrangeFogSettings()
	{
		RenderSettings.fog = true;
		RenderSettings.fogColor = new Color(1f, 0.35f, 0f, 1f);
		RenderSettings.fogMode = FogMode.ExponentialSquared;
		RenderSettings.fogDensity = 0.05f;
	}

	public void Fliparoo()
	{
		flipped = true;
		player.height = 6f;
		player.fliparoo = 180f;
		player.flipaturn = -1f;
		Camera.main.GetComponent<CameraScript>().offset = new Vector3(0f, -1f, 0f);
	}
}
