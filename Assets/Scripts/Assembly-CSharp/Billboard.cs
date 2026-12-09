using UnityEngine;

public class Billboard : MonoBehaviour
{
	public enum BillboardSillyType
	{
		StandardFace = 0,
		ViolentShake = 1,
		InfiniteSpin = 2,
		SillyCartwheel = 3,
		ElasticBounce = 4,
		GlitchJitter = 5,
		DrunkWobble = 6,
		HelicopterYaw = 7,
		FlattenScale = 8,
		PopUpSpring = 9
	}

	[Header("Animation")]
	public BillboardSillyType billboardMode;

	[Header("Settings")]
	public float effectSpeed = 10f;

	public float effectIntensity = 0.2f;

	public float activeDistance = 45f;

	private Camera m_Camera;

	private Vector3 baseScale;

	private Vector3 baseLocalPosition;

	private float uniqueTimeOffset;

	private float bounceSpringVelocity;

	private float currentSpringScale = 1f;

	private void Start()
	{
		UpdateActiveCamera();
		baseScale = base.transform.localScale;
		baseLocalPosition = base.transform.localPosition;
		uniqueTimeOffset = Random.Range(0f, 100f);
	}

	private void UpdateActiveCamera()
	{
		if (CutsceneManager.Instance != null && CutsceneManager.Instance.cutsceneCameraObject != null && CutsceneManager.Instance.cutsceneCameraObject.activeInHierarchy)
		{
			if (m_Camera == null || m_Camera.gameObject != CutsceneManager.Instance.cutsceneCameraObject)
			{
				m_Camera = CutsceneManager.Instance.cutsceneCameraObject.GetComponent<Camera>();
			}
		}
		else
		{
			m_Camera = Camera.main;
		}
	}

	private void LateUpdate()
	{
		UpdateActiveCamera();
		if (m_Camera == null)
		{
			return;
		}
		Vector3 vector = m_Camera.transform.rotation * Vector3.forward;
		float num = Vector3.Distance(base.transform.position, m_Camera.transform.position);
		base.transform.localScale = baseScale;
		switch (billboardMode)
		{
		case BillboardSillyType.StandardFace:
			base.transform.LookAt(base.transform.position + vector);
			break;
		case BillboardSillyType.ViolentShake:
		{
			base.transform.LookAt(base.transform.position + vector);
			Vector3 vector2 = new Vector3(Random.Range(0f - effectIntensity, effectIntensity), Random.Range(0f - effectIntensity, effectIntensity), 0f);
			base.transform.position += base.transform.rotation * vector2;
			break;
		}
		case BillboardSillyType.InfiniteSpin:
			base.transform.LookAt(base.transform.position + vector);
			base.transform.Rotate(0f, 0f, Time.time * effectSpeed * 50f, Space.Self);
			break;
		case BillboardSillyType.SillyCartwheel:
		{
			base.transform.LookAt(base.transform.position + vector);
			float zAngle = Mathf.Sin(Time.time * effectSpeed + uniqueTimeOffset) * 35f;
			base.transform.Rotate(0f, 0f, zAngle, Space.Self);
			break;
		}
		case BillboardSillyType.ElasticBounce:
			base.transform.LookAt(base.transform.position + vector);
			if (num < activeDistance)
			{
				float num3 = Mathf.Sin(Time.time * effectSpeed + uniqueTimeOffset) * (effectIntensity * 2f);
				base.transform.localScale = new Vector3(baseScale.x - num3, baseScale.y + num3, baseScale.z);
			}
			break;
		case BillboardSillyType.GlitchJitter:
			base.transform.LookAt(base.transform.position + vector);
			if (Random.value < 0.25f)
			{
				Vector3 vector3 = new Vector3(Random.Range(0f - effectIntensity, effectIntensity), Random.Range(0f - effectIntensity, effectIntensity), 0f);
				base.transform.position += base.transform.rotation * vector3;
				base.transform.localScale = new Vector3(baseScale.x * Random.Range(0.8f, 1.2f), baseScale.y * Random.Range(0.8f, 1.2f), baseScale.z);
			}
			break;
		case BillboardSillyType.DrunkWobble:
		{
			base.transform.LookAt(base.transform.position + vector);
			float x = Mathf.Sin(Time.time * effectSpeed * 0.5f + uniqueTimeOffset) * effectIntensity;
			float y = Mathf.Cos(Time.time * effectSpeed * 0.8f + uniqueTimeOffset) * effectIntensity;
			base.transform.position += base.transform.rotation * new Vector3(x, y, 0f);
			break;
		}
		case BillboardSillyType.HelicopterYaw:
			vector.y = 0f;
			if (vector.sqrMagnitude > 0.001f)
			{
				base.transform.LookAt(base.transform.position + vector.normalized);
			}
			base.transform.Rotate(0f, Time.time * effectSpeed * 40f, 0f, Space.Self);
			break;
		case BillboardSillyType.FlattenScale:
			base.transform.LookAt(base.transform.position + vector);
			if (num < activeDistance)
			{
				float t = Mathf.Clamp01(num / activeDistance);
				base.transform.localScale = new Vector3(baseScale.x * Mathf.Lerp(2.2f, 1f, t), baseScale.y * Mathf.Lerp(0.15f, 1f, t), baseScale.z);
			}
			break;
		case BillboardSillyType.PopUpSpring:
		{
			base.transform.LookAt(base.transform.position + vector);
			float num2 = (((num < activeDistance) ? 1f : 0f) - currentSpringScale) * 220f;
			bounceSpringVelocity += (num2 - bounceSpringVelocity * 11f) * Time.deltaTime;
			currentSpringScale += bounceSpringVelocity * Time.deltaTime;
			base.transform.localScale = baseScale * Mathf.Max(0f, currentSpringScale);
			break;
		}
		}
	}
}
