using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class LunarProgression : MonoBehaviour
{
	private const string SampleUnlock = "Lunar.Unlock.Explorer";

	private const string NoDamageUnlock = "Lunar.Unlock.Resilient";

	private const string SpecialSuitUnlock = "Lunar.Unlock.SpecialSuit";

	private static bool _booted;

	private static readonly Color[] SuitTints = new Color[6]
	{
		new Color(0.78f, 0.9f, 1f),
		new Color(1f, 0.72f, 0.4f),
		new Color(0.62f, 0.92f, 0.48f),
		new Color(0.78f, 0.52f, 0.95f),
		new Color(1f, 0.83f, 0.25f),
		new Color(0.12f, 0.14f, 0.18f)
	};

	private static readonly string[] SuitNames = new string[7] { "Azul", "Naranja", "Verde", "Púrpura", "Dorado", "Negro", "Original" };

	private readonly List<SpriteRenderer> _bodySprites = new List<SpriteRenderer>();

	private LunarSuitVisual _suitVisual;

	private GameManager _manager;

	private PlayerController _player;

	private PlayerHealth _health;

	private TextMeshProUGUI _label;

	private int _samplesTotal;

	private int _samplesCollected;

	private bool _recordCollected;

	private int _jetpackBursts;

	private int _selectedSuit;

	private bool _wasJetpackActive;

	private bool _noDamageRecorded;

	private bool _jetpackChallengeCompleted;

	private float _messageUntil;

	private string _message;

	private bool _hudDirty = true;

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
		if (scene.IsValid() && !scene.name.StartsWith("Title") && !scene.name.StartsWith("Instructions") && !(Object.FindAnyObjectByType<GameManager>() == null) && !(Object.FindAnyObjectByType<LunarProgression>() != null))
		{
			new GameObject("LunarProgression").AddComponent<LunarProgression>();
		}
	}

	private void Awake()
	{
		_manager = Object.FindAnyObjectByType<GameManager>();
		_player = Object.FindAnyObjectByType<PlayerController>();
		_health = ((_player != null) ? _player.GetComponent<PlayerHealth>() : null);
		_samplesTotal = Object.FindObjectsByType<Muestra>().Length;
		_recordCollected = PlayerPrefs.GetInt("Lunar.Record." + gameObject.scene.name, 0) == 1;
		_selectedSuit = Mathf.Clamp(PlayerPrefs.GetInt("Lunar.SelectedSuit", 0), 0, SuitNames.Length - 1);
		Muestra.Retirada += OnSampleRemoved;
		BuildHud();
		CacheBodySprites();
		ApplySuit();
	}

	private void OnDestroy()
	{
		Muestra.Retirada -= OnSampleRemoved;
	}

	private void OnSampleRemoved(Muestra sample)
	{
		if (!(sample == null) && sample.Recogida)
		{
			_samplesCollected = Mathf.Min(_samplesTotal, _samplesCollected + 1);
			_hudDirty = true;
			RefreshHud();
		}
	}

	private void Update()
	{
		if (_player == null)
		{
			_player = Object.FindAnyObjectByType<PlayerController>();
		}
		if (_health == null && _player != null)
		{
			_health = _player.GetComponent<PlayerHealth>();
		}
		bool flag = _player != null && _player.PropulsorActivo;
		if (flag && !_wasJetpackActive)
		{
			_jetpackBursts++;
			_hudDirty = true;
			RefreshHud();
		}
		_wasJetpackActive = flag;
		if (_manager != null && _manager.NivelFinalizado && !_noDamageRecorded)
		{
			_noDamageRecorded = true;
			if (_health != null && _health.vidas >= _health.vidasMaximas)
			{
				PlayerPrefs.SetInt("Lunar.Unlock.Resilient", 1);
				PlayerPrefs.Save();
				ShowMessage("¡Traje Resistente desbloqueado!");
			}
		}
		if (!string.IsNullOrEmpty(_message) && Time.unscaledTime >= _messageUntil)
		{
			_message = null;
			_hudDirty = true;
		}
		RefreshHud();
	}

	private void BuildHud()
	{
		Canvas canvas = Object.FindAnyObjectByType<Canvas>();
		if (!(canvas == null))
		{
			GameObject gameObject = new GameObject("HUD_RetosLunares", typeof(RectTransform), typeof(Image));
			gameObject.transform.SetParent(canvas.transform, worldPositionStays: false);
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0f, 0f);
			component.anchorMax = new Vector2(0f, 0f);
			component.pivot = new Vector2(0f, 0f);
			component.anchoredPosition = new Vector2(18f, 18f);
			component.sizeDelta = new Vector2(500f, 152f);
			Image component2 = gameObject.GetComponent<Image>();
			component2.sprite = Resources.Load<Sprite>("Panel_Rounded");
			component2.type = Image.Type.Sliced;
			component2.color = new Color(0.012f, 0.035f, 0.075f, 0.94f);
			GameObject gameObject2 = new GameObject("Texto_RetosLunares", typeof(RectTransform), typeof(TextMeshProUGUI));
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			RectTransform component3 = gameObject2.GetComponent<RectTransform>();
			component3.anchorMin = Vector2.zero;
			component3.anchorMax = Vector2.one;
			component3.offsetMin = new Vector2(12f, 8f);
			component3.offsetMax = new Vector2(-12f, -8f);
			_label = gameObject2.GetComponent<TextMeshProUGUI>();
			_label.fontSize = 20f;
			_label.color = Color.white;
			_label.alignment = TextAlignmentOptions.Left;
			_label.textWrappingMode = TextWrappingModes.Normal;
			RefreshHud();
		}
	}

	private void CacheBodySprites()
	{
		if (_player == null)
		{
			return;
		}
		SpriteRenderer[] componentsInChildren = _player.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
		foreach (SpriteRenderer spriteRenderer in componentsInChildren)
		{
			string text = spriteRenderer.name.ToLowerInvariant();
			if (!text.Contains("flame") && !text.Contains("llama") && !text.Contains("shadow") && !text.Contains("sombra"))
			{
				_bodySprites.Add(spriteRenderer);
			}
		}
		_suitVisual = _player.GetComponent<LunarSuitVisual>();
		if (_suitVisual == null)
		{
			_suitVisual = _player.gameObject.AddComponent<LunarSuitVisual>();
		}
		_suitVisual.Initialize(_bodySprites, _selectedSuit);
	}

	private bool SuitIsUnlocked(int suit)
	{
		if (suit >= 0 && suit <= 4)
		{
			return true;
		}
		return suit switch
		{
			5 => PlayerPrefs.GetInt("Lunar.Unlock.SpecialSuit", 0) == 1, 
			6 => true, 
			_ => false, 
		};
	}

	private void ApplySuit()
	{
		if (_selectedSuit > 0 && !SuitIsUnlocked(_selectedSuit))
		{
			_selectedSuit = 0;
		}
		if (_player == null)
		{
			_player = Object.FindAnyObjectByType<PlayerController>();
		}
		if (!(_player == null))
		{
			if (_suitVisual == null)
			{
				_suitVisual = _player.GetComponent<LunarSuitVisual>();
			}
			if (_suitVisual == null)
			{
				_suitVisual = _player.gameObject.AddComponent<LunarSuitVisual>();
			}
			if (_bodySprites.Count == 0)
			{
				CacheBodySprites();
			}
			_suitVisual.Initialize(_bodySprites, _selectedSuit);
			_suitVisual.SetSuit(_selectedSuit);
		}
	}

	private void ShowMessage(string message)
	{
		_message = message;
		_messageUntil = Time.unscaledTime + 3.5f;
		_hudDirty = true;
		RefreshHud();
	}

	public static void RecordAlreadyCollected()
	{
		LunarProgression lunarProgression = Object.FindAnyObjectByType<LunarProgression>();
		if (lunarProgression != null)
		{
			lunarProgression._recordCollected = true;
			lunarProgression._hudDirty = true;
			lunarProgression.RefreshHud();
		}
	}

	public static void RecordCollected()
	{
		LunarProgression lunarProgression = Object.FindAnyObjectByType<LunarProgression>();
		if (!(lunarProgression == null))
		{
			lunarProgression._recordCollected = true;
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
				lunarProgression.ShowMessage("¡5 muestras especiales! Traje Negro desbloqueado");
			}
			else
			{
				lunarProgression.ShowMessage("Muestra especial recuperada");
			}
			lunarProgression._hudDirty = true;
			lunarProgression.RefreshHud();
		}
	}

	private void RefreshHud()
	{
		if (!(_label == null) && _hudDirty)
		{
			_hudDirty = false;
			string text = ((!string.IsNullOrEmpty(_message) && Time.unscaledTime < _messageUntil) ? ("\n" + _message) : string.Empty);
			_label.text = "<color=#42D9F5><b>EXPLORACIÓN LUNAR</b></color>\n<color=#FFD43B><b>TRAJE " + SuitNames[_selectedSuit].ToUpperInvariant() + "</b></color>  ·  Muestras " + _samplesCollected + "/" + _samplesTotal + "\nPropulsor " + Mathf.Min(_jetpackBursts, 3) + "/3  ·  Muestra especial: " + (_recordCollected ? "RECOGIDA" : "BUSCA LA MUESTRA") + "\n<color=#9CB6CE>5 muestras especiales desbloquean el traje Negro</color>\nDesafío: termina el nivel sin perder vidas" + text;
		}
	}
}
