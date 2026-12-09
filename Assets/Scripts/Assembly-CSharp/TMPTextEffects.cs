using TMPro;
using UnityEngine;

public class TMPTextEffects : MonoBehaviour
{
	public enum AnimationStyle
	{
		ClassicStatic = 0,
		CinematicWave = 1,
		ViolentShake = 2,
		RainbowCycle = 3,
		GlitchMatrix = 4,
		ElasticBounce = 5,
		DrunkFloating = 6,
		BlinkPulse = 7,
		TypewriterSnap = 8,
		WordTornado = 9,
		PancakeFlatten = 10,
		ColorFlashShock = 11,
		InvertedMirror = 12,
		HeartbeatPop = 13,
		SnakeSlither = 14,
		ExplosionScatter = 15,
		MagnetAttract = 16,
		BreathingVapor = 17,
		SillyTrampoline = 18,
		AbsoluteInsanity = 19
	}

	[Header("Core System Selection")]
	public AnimationStyle animationMode = AnimationStyle.CinematicWave;

	[Header("General Performance Tuning")]
	public float effectSpeed = 3f;

	public float effectIntensity = 10f;

	[Header("Custom Target Colors")]
	public Color flashColorA = Color.white;

	public Color flashColorB = Color.red;

	private TMP_Text textComponent;

	private TMP_TextInfo textInfo;

	private float uniqueTimeOffset;

	private void Start()
	{
		textComponent = GetComponent<TMP_Text>();
		uniqueTimeOffset = Random.Range(0f, 100f);
	}

	private void LateUpdate()
	{
		if (textComponent == null)
		{
			return;
		}
		textComponent.ForceMeshUpdate();
		textInfo = textComponent.textInfo;
		int characterCount = textInfo.characterCount;
		if (characterCount == 0)
		{
			return;
		}
		for (int i = 0; i < characterCount; i++)
		{
			TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[i];
			if (!tMP_CharacterInfo.isVisible)
			{
				continue;
			}
			int materialReferenceIndex = tMP_CharacterInfo.materialReferenceIndex;
			int vertexIndex = tMP_CharacterInfo.vertexIndex;
			Vector3[] vertices = textInfo.meshInfo[materialReferenceIndex].vertices;
			Color32[] colors = textInfo.meshInfo[materialReferenceIndex].colors32;
			Vector3 vector = (vertices[vertexIndex] + vertices[vertexIndex + 2]) * 0.5f;
			float num = Time.time * effectSpeed + (float)i * 0.25f + uniqueTimeOffset;
			switch (animationMode)
			{
			case AnimationStyle.CinematicWave:
			{
				float y5 = Mathf.Sin(num) * effectIntensity;
				ApplyVertexOffset(vertices, vertexIndex, new Vector3(0f, y5, 0f));
				break;
			}
			case AnimationStyle.ViolentShake:
			{
				float x4 = Random.Range(0f - effectIntensity, effectIntensity);
				float y7 = Random.Range(0f - effectIntensity, effectIntensity);
				ApplyVertexOffset(vertices, vertexIndex, new Vector3(x4, y7, 0f));
				break;
			}
			case AnimationStyle.RainbowCycle:
			{
				Color32 targetColor2 = Color.HSVToRGB((Time.time * effectSpeed * 0.05f + (float)i * 0.05f) % 1f, 0.8f, 1f);
				ApplyVertexColor(colors, vertexIndex, targetColor2);
				break;
			}
			case AnimationStyle.GlitchMatrix:
				if (Random.value < 0.15f)
				{
					float x3 = Random.Range((0f - effectIntensity) * 0.5f, effectIntensity * 0.5f);
					ApplyVertexOffset(vertices, vertexIndex, new Vector3(x3, 0f, 0f));
					ApplyVertexColor(colors, vertexIndex, flashColorB);
				}
				break;
			case AnimationStyle.ElasticBounce:
			{
				float y4 = 1f + Mathf.Sin(num) * (effectIntensity * 0.03f);
				float x2 = 1f - Mathf.Sin(num) * (effectIntensity * 0.03f);
				ApplyVertexScaleAndPivot(vertices, vertexIndex, vector, new Vector3(x2, y4, 1f));
				break;
			}
			case AnimationStyle.DrunkFloating:
			{
				float x5 = Mathf.Sin(num) * effectIntensity * 0.5f;
				float y8 = Mathf.Cos(num * 0.7f) * effectIntensity * 0.5f;
				ApplyVertexOffset(vertices, vertexIndex, new Vector3(x5, y8, 0f));
				break;
			}
			case AnimationStyle.BlinkPulse:
			{
				float num7 = 1f + Mathf.Sin(Time.time * effectSpeed) * (effectIntensity * 0.02f);
				ApplyVertexScaleAndPivot(vertices, vertexIndex, vector, new Vector3(num7, num7, 1f));
				break;
			}
			case AnimationStyle.TypewriterSnap:
			{
				float num6 = Time.time * effectSpeed;
				if ((float)i > num6)
				{
					ApplyVertexColor(colors, vertexIndex, new Color32(0, 0, 0, 0));
				}
				break;
			}
			case AnimationStyle.WordTornado:
			{
				float degrees2 = num * effectIntensity * 5f;
				ApplyVertexRotation(vertices, vertexIndex, vector, degrees2);
				break;
			}
			case AnimationStyle.PancakeFlatten:
			{
				float y6 = Mathf.Abs(Mathf.Sin(num));
				ApplyVertexScaleAndPivot(vertices, vertexIndex, vector, new Vector3(1f, y6, 1f));
				break;
			}
			case AnimationStyle.ColorFlashShock:
			{
				Color32 targetColor = ((Mathf.Sin(num * 2f) > 0f) ? ((Color32)flashColorA) : ((Color32)flashColorB));
				ApplyVertexColor(colors, vertexIndex, targetColor);
				break;
			}
			case AnimationStyle.InvertedMirror:
				if (Mathf.Sin(num) > 0.7f)
				{
					ApplyVertexScaleAndPivot(vertices, vertexIndex, vector, new Vector3(1f, -1f, 1f));
				}
				break;
			case AnimationStyle.HeartbeatPop:
			{
				float f = Mathf.Max(0f, Mathf.Sin(num));
				float num5 = 1f + Mathf.Pow(f, 4f) * (effectIntensity * 0.05f);
				ApplyVertexScaleAndPivot(vertices, vertexIndex, vector, new Vector3(num5, num5, 1f));
				break;
			}
			case AnimationStyle.SnakeSlither:
			{
				float y3 = Mathf.Sin(Time.time * effectSpeed + (float)i * 0.8f) * effectIntensity;
				ApplyVertexOffset(vertices, vertexIndex, new Vector3(0f, y3, 0f));
				break;
			}
			case AnimationStyle.ExplosionScatter:
			{
				float num4 = Mathf.Sin(Time.time * effectSpeed) * effectIntensity;
				Vector3 normalized = (vector - base.transform.position).normalized;
				ApplyVertexOffset(vertices, vertexIndex, normalized * num4);
				break;
			}
			case AnimationStyle.MagnetAttract:
			{
				float num3 = Mathf.Sin(num) * (effectIntensity * 0.05f);
				vertices[vertexIndex + 2].x += num3 * 10f;
				vertices[vertexIndex + 3].x += num3 * 10f;
				break;
			}
			case AnimationStyle.BreathingVapor:
			{
				byte a = (byte)Mathf.Lerp(30f, 255f, (Mathf.Sin(Time.time * effectSpeed) + 1f) * 0.5f);
				Color32 color = tMP_CharacterInfo.color;
				color.a = a;
				ApplyVertexColor(colors, vertexIndex, color);
				break;
			}
			case AnimationStyle.SillyTrampoline:
			{
				float y2 = Mathf.Max(0f, Mathf.Sin(Time.time * effectSpeed + (float)i * 0.5f)) * (effectIntensity * 2.5f);
				ApplyVertexOffset(vertices, vertexIndex, new Vector3(0f, y2, 0f));
				break;
			}
			case AnimationStyle.AbsoluteInsanity:
			{
				float h = (Time.time * 5f + (float)i * 0.1f) % 1f;
				ApplyVertexColor(colors, vertexIndex, Color.HSVToRGB(h, 1f, 1f));
				float x = Random.Range((0f - effectIntensity) * 1.5f, effectIntensity * 1.5f);
				float y = Random.Range((0f - effectIntensity) * 1.5f, effectIntensity * 1.5f);
				ApplyVertexOffset(vertices, vertexIndex, new Vector3(x, y, 0f));
				float degrees = Time.time * 300f;
				ApplyVertexRotation(vertices, vertexIndex, vector, degrees);
				float num2 = 1f + Mathf.Sin(Time.time * 20f) * 0.3f;
				ApplyVertexScaleAndPivot(vertices, vertexIndex, vector, new Vector3(num2, num2, 1f));
				break;
			}
			}
		}
		textComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.All);
	}

	private void ApplyVertexOffset(Vector3[] vertices, int vIdx, Vector3 offsetVector)
	{
		vertices[vIdx] += offsetVector;
		vertices[vIdx + 1] += offsetVector;
		vertices[vIdx + 2] += offsetVector;
		vertices[vIdx + 3] += offsetVector;
	}

	private void ApplyVertexColor(Color32[] colors, int vIdx, Color32 targetColor)
	{
		colors[vIdx] = targetColor;
		colors[vIdx + 1] = targetColor;
		colors[vIdx + 2] = targetColor;
		colors[vIdx + 3] = targetColor;
	}

	private void ApplyVertexScaleAndPivot(Vector3[] vertices, int vIdx, Vector3 pivot, Vector3 scaleFactor)
	{
		for (int i = 0; i < 4; i++)
		{
			Vector3 vector = vertices[vIdx + i] - pivot;
			vector.x *= scaleFactor.x;
			vector.y *= scaleFactor.y;
			vertices[vIdx + i] = pivot + vector;
		}
	}

	private void ApplyVertexRotation(Vector3[] vertices, int vIdx, Vector3 pivot, float degrees)
	{
		Quaternion quaternion = Quaternion.Euler(0f, 0f, degrees);
		for (int i = 0; i < 4; i++)
		{
			Vector3 vector = vertices[vIdx + i] - pivot;
			vertices[vIdx + i] = pivot + quaternion * vector;
		}
	}
}
