using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class SuitSelectionController : MonoBehaviour
{
	private const string SelectedKey = "Lunar.SelectedSuit";

	private const string SpecialKey = "Lunar.Unlock.SpecialSuit";

	[SerializeField]
	private Sprite astronautPreview;

	[SerializeField]
	private Sprite panelSprite;

	[SerializeField]
	private Sprite orangeButtonSprite;

	[SerializeField]
	private Sprite turquoiseButtonSprite;

	private static readonly string[] SuitNames = new string[7] { "Azul", "Naranja", "Verde", "Púrpura", "Dorado", "Negro", "Original" };

	private readonly List<int> _unlocked = new List<int>();

	private int _suitIndex;

	private string _nextLevel;

	private Image _preview;

	private TextMeshProUGUI _suitLabel;

	private TextMeshProUGUI _detailLabel;

	private bool _loading;

	private void Start()
	{
		Time.timeScale = 1f;
		if (astronautPreview == null)
		{
			astronautPreview = Resources.Load<Sprite>("Astronaut_Hero");
		}
		_nextLevel = PlayerPrefs.GetString("Lunar.NextLevel", "Level_01");
		if (!IsPlayableLevel(_nextLevel))
		{
			_nextLevel = "Level_01";
		}
		RefreshUnlocked();
		_suitIndex = Mathf.Clamp(PlayerPrefs.GetInt("Lunar.SelectedSuit", 0), 0, SuitNames.Length - 1);
		if (!_unlocked.Contains(_suitIndex))
		{
			_suitIndex = 0;
		}
		BuildInterface();
		RefreshInterface();
	}

	private void Update()
	{
		if (!_loading)
		{
			if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
			{
				ChangeSuit(-1);
			}
			if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
			{
				ChangeSuit(1);
			}
			if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
			{
				BeginLevel();
			}
		}
	}

	private static bool IsPlayableLevel(string name)
	{
		switch (name)
		{
		default:
			return name == "Level_05";
		case "Level_01":
		case "Level_02":
		case "Level_03":
		case "Level_04":
			return true;
		}
	}

	private void RefreshUnlocked()
	{
		_unlocked.Clear();
		for (int i = 0; i < 5; i++)
		{
			_unlocked.Add(i);
		}
		if (PlayerPrefs.GetInt("Lunar.Unlock.SpecialSuit", 0) == 1)
		{
			_unlocked.Add(5);
		}
		_unlocked.Add(6);
	}

	private void BuildInterface()
	{
		if (Camera.main == null)
		{
			GameObject gameObject = new GameObject("VestidorCamera");
			Camera camera = gameObject.AddComponent<Camera>();
			gameObject.tag = "MainCamera";
			camera.orthographic = true;
			camera.orthographicSize = 5f;
			camera.clearFlags = CameraClearFlags.Color;
			camera.backgroundColor = new Color(0.012f, 0.025f, 0.06f, 1f);
			camera.depth = -10f;
		}
		Camera main = Camera.main;
		if (main != null && main.GetComponent<AudioListener>() == null)
		{
			main.gameObject.AddComponent<AudioListener>();
		}
		GameObject gameObject2 = new GameObject("VestidorCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
		Canvas component = gameObject2.GetComponent<Canvas>();
		component.renderMode = RenderMode.ScreenSpaceOverlay;
		CanvasScaler component2 = gameObject2.GetComponent<CanvasScaler>();
		component2.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		component2.referenceResolution = new Vector2(1920f, 1080f);
		component2.matchWidthOrHeight = 0.5f;
		if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() == null)
		{
			new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
		}
		Image image = MakeImage("Cielo_Lunar", component.transform, null, Vector2.zero, new Vector2(1920f, 1080f), new Color(0.012f, 0.025f, 0.06f, 1f));
		image.rectTransform.anchorMin = Vector2.zero;
		image.rectTransform.anchorMax = Vector2.one;
		image.rectTransform.offsetMin = Vector2.zero;
		image.rectTransform.offsetMax = Vector2.zero;
		image.transform.SetAsFirstSibling();
		AddStars(component.transform);
		Image image2 = MakeImage("Panel_Vestidor", component.transform, panelSprite, Vector2.zero, new Vector2(1120f, 710f), new Color(0.025f, 0.065f, 0.12f, 0.94f));
		if (panelSprite != null)
		{
			image2.type = Image.Type.Sliced;
		}
		MakeText("Titulo_Vestidor", image2.transform, new Vector2(0f, 275f), new Vector2(1000f, 80f), "EQUIPAMIENTO LUNAR", 42f, new Color(1f, 0.82f, 0.36f), TextAlignmentOptions.Center, FontStyles.Bold);
		MakeText("Subtitulo_Vestidor", image2.transform, new Vector2(0f, 225f), new Vector2(980f, 42f), "PREPARA TU TRAJE ANTES DE LA SIGUIENTE EXPEDICIÓN", 21f, new Color(0.78f, 0.9f, 1f), TextAlignmentOptions.Center, FontStyles.Normal);
		_preview = MakeImage("Vista_Previa_Astronauta", image2.transform, astronautPreview, new Vector2(-270f, 18f), new Vector2(280f, 360f), Color.white);
		_preview.preserveAspect = true;
		_suitLabel = MakeText("Nombre_Traje", image2.transform, new Vector2(245f, 132f), new Vector2(430f, 58f), "", 32f, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
		_detailLabel = MakeText("Detalle_Traje", image2.transform, new Vector2(245f, 42f), new Vector2(500f, 116f), "", 20f, new Color(0.76f, 0.9f, 1f), TextAlignmentOptions.Center, FontStyles.Normal);
		CreateButton("Anterior", image2.transform, new Vector2(-270f, -220f), new Vector2(120f, 64f), "<", turquoiseButtonSprite, () =>
		{
			ChangeSuit(-1);
		});
		CreateButton("Siguiente", image2.transform, new Vector2(-120f, -220f), new Vector2(120f, 64f), ">", turquoiseButtonSprite, () =>
		{
			ChangeSuit(1);
		});
		CreateButton("Iniciar_Expedicion", image2.transform, new Vector2(280f, -245f), new Vector2(400f, 82f), "COMENZAR NIVEL", orangeButtonSprite, BeginLevel);
		MakeText("Instruccion_Controles", image2.transform, new Vector2(0f, -320f), new Vector2(980f, 38f), "← / → CAMBIAR TRAJE     ·     ENTER PARA CONTINUAR", 17f, new Color(0.65f, 0.78f, 0.9f), TextAlignmentOptions.Center, FontStyles.Normal);
	}

	private void AddStars(Transform parent)
	{
		System.Random random = new System.Random(2741);
		for (int i = 0; i < 76; i++)
		{
			float x = (float)random.NextDouble() * 1840f - 920f;
			float y = (float)random.NextDouble() * 980f - 490f;
			float num = 2f + (float)random.NextDouble() * 3.5f;
			Color color = ((i % 7 == 0) ? new Color(0.45f, 0.88f, 1f, 0.78f) : new Color(0.8f, 0.9f, 1f, 0.56f));
			MakeImage("Estrella", parent, null, new Vector2(x, y), Vector2.one * num, color);
		}
	}

	private Image MakeImage(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size, Color color)
	{
		GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		Vector2 anchorMin = (component.anchorMax = new Vector2(0.5f, 0.5f));
		component.anchorMin = anchorMin;
		component.anchoredPosition = position;
		component.sizeDelta = size;
		Image component2 = gameObject.GetComponent<Image>();
		component2.sprite = sprite;
		component2.color = color;
		return component2;
	}

	private TextMeshProUGUI MakeText(string name, Transform parent, Vector2 position, Vector2 size, string text, float fontSize, Color color, TextAlignmentOptions alignment, FontStyles style)
	{
		GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		Vector2 anchorMin = (component.anchorMax = new Vector2(0.5f, 0.5f));
		component.anchorMin = anchorMin;
		component.anchoredPosition = position;
		component.sizeDelta = size;
		TextMeshProUGUI component2 = gameObject.GetComponent<TextMeshProUGUI>();
		component2.text = text;
		component2.fontSize = fontSize;
		component2.color = color;
		component2.alignment = alignment;
		component2.fontStyle = style;
		return component2;
	}

	private void CreateButton(string name, Transform parent, Vector2 position, Vector2 size, string text, Sprite sprite, UnityAction action)
	{
		Image image = MakeImage("Boton_" + name, parent, sprite, position, size, (sprite == null) ? new Color(0.04f, 0.55f, 0.58f, 1f) : Color.white);
		if (sprite != null)
		{
			image.type = Image.Type.Sliced;
		}
		Button button = image.gameObject.AddComponent<Button>();
		button.targetGraphic = image;
		LunarIntroMusic.AttachButton(button);
		button.onClick.AddListener(action);
		MakeText("Texto_" + name, image.transform, Vector2.zero, size - new Vector2(12f, 8f), text, 22f, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
	}

	private void ChangeSuit(int direction)
	{
		if (_unlocked.Count != 0)
		{
			int num = _unlocked.IndexOf(_suitIndex);
			num = (num + direction + _unlocked.Count) % _unlocked.Count;
			_suitIndex = _unlocked[num];
			PlayerPrefs.SetInt("Lunar.SelectedSuit", _suitIndex);
			PlayerPrefs.Save();
			RefreshInterface();
		}
	}

	private void RefreshInterface()
	{
		if (_preview != null)
		{
			Sprite sprite = Resources.Load<Sprite>((new string[7] { "Suit_Blue", "Suit_Orange", "Suit_Green", "Suit_Purple", "Suit_Gold", "Suit_Black", "Suit_Original" })[_suitIndex]);
			_preview.sprite = ((sprite != null) ? sprite : astronautPreview);
			_preview.color = Color.white;
		}
		if (_suitLabel != null)
		{
			_suitLabel.text = "TRAJE " + SuitNames[_suitIndex].ToUpperInvariant();
		}
		if (_detailLabel != null)
		{
			int num = CountSpecialSamples();
			string text = "Nivel " + LevelNumber(_nextLevel) + " listo para iniciar.\n";
			text = text + "MUESTRAS ESPECIALES  " + num + "/5\n";
			text += ((num >= 5) ? "TRAJE NEGRO DESBLOQUEADO" : "TRAJE NEGRO BLOQUEADO · recoge las 5 muestras especiales");
			if (!_unlocked.Contains(5))
			{
				text = text + "\nTrajes disponibles: " + _unlocked.Count + "  ·  usa ← / → para elegir";
			}
			_detailLabel.text = text;
		}
	}

	private void BeginLevel()
	{
		if (!_loading)
		{
			_loading = true;
			PlayerPrefs.SetInt("Lunar.SelectedSuit", _suitIndex);
			PlayerPrefs.Save();
			SceneManager.LoadScene(_nextLevel);
		}
	}

	private static int CountSpecialSamples()
	{
		int num = 0;
		for (int i = 1; i <= 5; i++)
		{
			num += PlayerPrefs.GetInt("Lunar.Record.Level_0" + i, 0);
		}
		return num;
	}

	private static int LevelNumber(string sceneName)
	{
		if (sceneName.Length < 2 || !int.TryParse(sceneName.Substring(sceneName.Length - 2), out var result))
		{
			return 1;
		}
		return result;
	}
}
