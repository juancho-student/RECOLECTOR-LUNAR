using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class LunarScienceRecordSpawner : MonoBehaviour
{
	private static bool _booted;

	private static Sprite _recordSprite;

	private static AudioClip _recordSound;

	private string _levelKey;

	private bool _recordCollected;

	private TextMeshProUGUI _hudLabel;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetBoot()
	{
		SceneManager.sceneLoaded -= OnSceneLoaded;
		_booted = false;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		if (!_booted)
		{
			_booted = true;
			SceneManager.sceneLoaded += OnSceneLoaded;
			Install(SceneManager.GetActiveScene());
		}
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		Install(scene);
	}

	private static void Install(Scene scene)
	{
		if (scene.IsValid() && scene.name.StartsWith("Level_") && !(UnityEngine.Object.FindAnyObjectByType<GameManager>() == null) && !(UnityEngine.Object.FindAnyObjectByType<LunarScienceRecordSpawner>() != null))
		{
			new GameObject("MuestraEspecialSpawner").AddComponent<LunarScienceRecordSpawner>();
		}
	}

	private void Start()
	{
		_levelKey = "Lunar.Record." + base.gameObject.scene.name;
		_recordCollected = PlayerPrefs.GetInt(_levelKey, 0) == 1;
		BuildHud();
		if (_recordCollected)
		{
			LunarProgression.RecordAlreadyCollected();
		}
		if (_recordCollected)
		{
			return;
		}
		PlayerController playerController = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
		Muestra[] array = UnityEngine.Object.FindObjectsByType<Muestra>();
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("Ground");
		Collider2D collider2D = null;
		GameObject[] array3 = array2;
		for (int i = 0; i < array3.Length; i++)
		{
			Collider2D component = array3[i].GetComponent<Collider2D>();
			if (component != null && (collider2D == null || component.bounds.size.x > collider2D.bounds.size.x))
			{
				collider2D = component;
			}
		}
		float num = ((collider2D != null) ? (collider2D.bounds.min.x + 1.2f) : (-8f));
		float num2 = ((collider2D != null) ? (collider2D.bounds.max.x - 1.2f) : 8f);
		if (array.Length != 0)
		{
			num = array[0].transform.position.x;
			num2 = num;
			Muestra[] array4 = array;
			foreach (Muestra muestra in array4)
			{
				num = Mathf.Min(num, muestra.transform.position.x);
				num2 = Mathf.Max(num2, muestra.transform.position.x);
			}
			num += 0.8f;
			num2 -= 0.8f;
		}
		if (num2 <= num)
		{
			num -= 2f;
			num2 += 2f;
		}
		float x = UnityEngine.Random.Range(num, num2);
		float num3 = ((collider2D != null) ? collider2D.bounds.max.y : (-2.8f));
		Vector2 vector = new Vector2(x, num3 + 0.22f);
		for (int j = 0; j < 32; j++)
		{
			x = UnityEngine.Random.Range(num, num2);
			float num4 = num3;
			RaycastHit2D raycastHit2D = Physics2D.Raycast(new Vector2(x, num3 + 4f), Vector2.down, 8f);
			if (raycastHit2D.collider != null && raycastHit2D.collider.CompareTag("Ground"))
			{
				num4 = raycastHit2D.point.y;
			}
			Vector2 vector2 = new Vector2(x, num4 + 0.22f);
			bool flag = false;
			Collider2D[] array5 = Physics2D.OverlapCircleAll(vector2, 0.24f);
			foreach (Collider2D collider2D2 in array5)
			{
				if (!(collider2D2 == null) && !collider2D2.isTrigger && !collider2D2.CompareTag("Ground"))
				{
					flag = true;
					break;
				}
			}
			bool flag2 = playerController != null && Mathf.Abs(playerController.transform.position.x - x) < 2f;
			bool flag3 = false;
			Muestra[] array4 = array;
			for (int i = 0; i < array4.Length; i++)
			{
				if (Mathf.Abs(array4[i].transform.position.x - x) < 1.15f)
				{
					flag3 = true;
					break;
				}
			}
			if (!(flag | flag2 | flag3))
			{
				vector = vector2;
				break;
			}
		}
		GameObject gameObject = new GameObject("Muestra_Especial_Cofre");
		gameObject.transform.position = new Vector3(vector.x, vector.y, 0f);
		CircleCollider2D circleCollider2D = gameObject.AddComponent<CircleCollider2D>();
		circleCollider2D.isTrigger = true;
		circleCollider2D.radius = 0.34f;
		gameObject.AddComponent<LunarScienceRecordPickup>().Initialize(this, GetSprite(), GetSound(), _recordCollected);
	}

	public void Collected()
	{
		if (!_recordCollected)
		{
			_recordCollected = true;
			PlayerPrefs.SetInt(_levelKey, 1);
			PlayerPrefs.Save();
			int num = 0;
			for (int i = 1; i <= 5; i++)
			{
				num += PlayerPrefs.GetInt("Lunar.Record.Level_0" + i, 0);
			}
			if (num >= 5)
			{
				PlayerPrefs.SetInt("Lunar.Unlock.Explorer", 1);
				PlayerPrefs.SetInt("Lunar.Unlock.SpecialSuit", 1);
				PlayerPrefs.Save();
			}
			UpdateHud(num);
			LunarProgression.RecordCollected();
		}
	}

	private void BuildHud()
	{
		Canvas canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>();
		if (!(canvas == null))
		{
			GameObject gameObject = new GameObject("HUD_MuestraEspecial", typeof(RectTransform), typeof(Image));
			gameObject.transform.SetParent(canvas.transform, worldPositionStays: false);
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(1f, 0f);
			component.anchorMax = new Vector2(1f, 0f);
			component.pivot = new Vector2(1f, 0f);
			component.anchoredPosition = new Vector2(-24f, 24f);
			component.sizeDelta = new Vector2(360f, 62f);
			Image component2 = gameObject.GetComponent<Image>();
			component2.sprite = Resources.Load<Sprite>("Panel_Rounded");
			component2.type = Image.Type.Sliced;
			component2.color = new Color(0.012f, 0.035f, 0.075f, 0.94f);
			GameObject gameObject2 = new GameObject("Texto_MuestraEspecial", typeof(RectTransform), typeof(TextMeshProUGUI));
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			RectTransform component3 = gameObject2.GetComponent<RectTransform>();
			component3.anchorMin = Vector2.zero;
			component3.anchorMax = Vector2.one;
			component3.offsetMin = new Vector2(10f, 5f);
			component3.offsetMax = new Vector2(-10f, -5f);
			_hudLabel = gameObject2.GetComponent<TextMeshProUGUI>();
			_hudLabel.fontSize = 19f;
			_hudLabel.color = Color.white;
			_hudLabel.alignment = TextAlignmentOptions.Center;
			UpdateHud();
		}
	}

	private void UpdateHud(int collectedCount = -1)
	{
		if (_hudLabel == null)
		{
			return;
		}
		if (collectedCount < 0)
		{
			collectedCount = 0;
			for (int i = 1; i <= 5; i++)
			{
				collectedCount += PlayerPrefs.GetInt("Lunar.Record.Level_0" + i, 0);
			}
		}
		string text = "MUESTRA " + (_recordCollected ? "1/1" : "0/1") + " · TOTAL " + collectedCount + "/5";
		if (collectedCount >= 5)
		{
			text = "TOTAL 5/5 · TRAJE NEGRO DESBLOQUEADO";
		}
		_hudLabel.text = "<color=#42D9F5><b>MUESTRA ESPECIAL</b></color>  <color=#FFD43B>" + text + "</color>";
	}

	private static Sprite GetSprite()
	{
		if (_recordSprite == null)
		{
			_recordSprite = Resources.Load<Sprite>("SpecialChest");
		}
		if (_recordSprite != null)
		{
			return _recordSprite;
		}
		Texture2D texture2D = new Texture2D(32, 32, TextureFormat.RGBA32, mipChain: false)
		{
			filterMode = FilterMode.Bilinear,
			name = "Icono_Registro_Lunar"
		};
		Color[] array = new Color[1024];
		for (int i = 0; i < 32; i++)
		{
			for (int j = 0; j < 32; j++)
			{
				float num = Mathf.Abs((float)j - 15.5f) + Mathf.Abs((float)i - 15.5f);
				array[i * 32 + j] = ((num < 10f) ? new Color(0.45f, 0.95f, 1f, 1f) : Color.clear);
			}
		}
		texture2D.SetPixels(array);
		texture2D.Apply();
		_recordSprite = Sprite.Create(texture2D, new Rect(0f, 0f, 32f, 32f), new Vector2(0.5f, 0.5f), 32f);
		return _recordSprite;
	}

	private static AudioClip GetSound()
	{
		if (_recordSound != null)
		{
			return _recordSound;
		}
		_recordSound = Resources.Load<AudioClip>("Audio/Collectible");
		if (_recordSound != null)
		{
			return _recordSound;
		}
		int num = 21168;
		float[] array = new float[num];
		float[] array2 = new float[3] { 784f, 1174f, 1568f };
		for (int i = 0; i < num; i++)
		{
			float num2 = (float)i / 44100f;
			int num3 = Mathf.Clamp((int)(num2 / (0.48f / (float)array2.Length)), 0, array2.Length - 1);
			float num4 = (num2 - (float)num3 * (0.48f / (float)array2.Length)) / (0.48f / (float)array2.Length);
			float num5 = Mathf.Sin(MathF.PI * num4) * Mathf.Clamp01((0.48f - num2) * 5f);
			array[i] = Mathf.Sin(MathF.PI * 2f * array2[num3] * num2) * num5 * 0.42f;
		}
		_recordSound = AudioClip.Create("SFX_Muestra_Especial", num, 1, 44100, stream: false);
		_recordSound.SetData(array, 0);
		return _recordSound;
	}
}
