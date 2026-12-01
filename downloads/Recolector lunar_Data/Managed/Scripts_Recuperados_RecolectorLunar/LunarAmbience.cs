using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class LunarAmbience : MonoBehaviour
{
	[Header("Ambiente de traje y equipo")]
	[Tooltip("Opcional: loop real sin clics. Si falta, se puede usar el ambiente sintético.")]
	[SerializeField]
	private AudioClip _clip;

	[SerializeField]
	private bool _useProceduralFallback = true;

	[Range(0f, 1f)]
	[SerializeField]
	private float _volume = 0.08f;

	[Min(0.01f)]
	[SerializeField]
	private float _fadeSeconds = 1.5f;

	[Header("Prioridad de efectos")]
	[SerializeField]
	private PlayerController _player;

	[SerializeField]
	private PlayerHealth _health;

	[SerializeField]
	private GameManager _gameManager;

	[Range(0f, 1f)]
	[SerializeField]
	private float _effectDucking = 0.55f;

	private AudioSource _source;

	private AudioClip _generatedClip;

	[SerializeField]
	private AudioSource _transitionSource;

	private LunarAudioFeedback _effects;

	private bool _owner;

	private bool _playableScene;

	private bool _switching;

	public static LunarAmbience Instance { get; private set; }

	public float MusicTime
	{
		get
		{
			if (!(_source == null))
			{
				return _source.time;
			}
			return 0f;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatic()
	{
		Instance = null;
	}

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			if (_clip != null)
			{
				Instance.ChangeClip(_clip);
			}
			enabled = false;
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		Instance = this;
		_owner = true;
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		_effects = GetComponent<LunarAudioFeedback>();
		if (_effects == null)
		{
			_effects = gameObject.AddComponent<LunarAudioFeedback>();
		}
		if (_transitionSource == null)
		{
			_transitionSource = gameObject.AddComponent<AudioSource>();
		}
		_transitionSource.playOnAwake = false;
		_transitionSource.loop = true;
		_transitionSource.volume = 0f;
		_transitionSource.spatialBlend = 0f;
		_transitionSource.priority = 200;
		_source = GetComponent<AudioSource>();
		_source.playOnAwake = false;
		_source.loop = true;
		_source.spatialBlend = 0f;
		_source.priority = 200;
		_source.volume = 0f;
		if (_clip == null && _useProceduralFallback)
		{
			float[] array = new float[88200];
			for (int i = 0; i < array.Length; i++)
			{
				float num = (float)i / 22050f;
				float num2 = 0.85f + 0.15f * Mathf.Cos(MathF.PI / 2f * num);
				array[i] = (Mathf.Sin(MathF.PI * 110f * num) * 0.14f + Mathf.Sin(MathF.PI * 166f * num) * 0.045f + Mathf.Sin(MathF.PI * 220f * num) * 0.025f) * num2;
			}
			_generatedClip = AudioClip.Create("Ambiente_Equipo_Lunar", array.Length, 1, 22050, stream: false);
			_generatedClip.SetData(array, 0);
		}
		_source.clip = ((_clip != null) ? _clip : _generatedClip);
	}

	public void ChangeClip(AudioClip clip)
	{
		if (!(clip == null) && !(_source == null) && !(_source.clip == clip) && !(_transitionSource.clip == clip))
		{
			_transitionSource.clip = clip;
			_transitionSource.volume = 0f;
			_transitionSource.Play();
			_switching = true;
		}
	}

	private void Rebind(Scene scene, LoadSceneMode mode)
	{
		_player = null;
		_health = null;
		_gameManager = null;
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (_player == null)
			{
				_player = gameObject.GetComponentInChildren<PlayerController>(includeInactive: true);
			}
			if (_gameManager == null)
			{
				_gameManager = gameObject.GetComponentInChildren<GameManager>(includeInactive: true);
			}
		}
		if (_player != null)
		{
			_health = _player.GetComponent<PlayerHealth>();
		}
		_playableScene = _gameManager != null || scene.name == "VictoryScreen";
	}

	private void OnEnable()
	{
		if (_owner)
		{
			SceneManager.sceneLoaded += Rebind;
			Rebind(SceneManager.GetActiveScene(), LoadSceneMode.Single);
			if (_source != null && _source.clip != null && !_source.isPlaying)
			{
				_source.Play();
			}
		}
	}

	private void Update()
	{
		if (!_owner)
		{
			return;
		}
		bool flag = _health != null && _health.GameOver;
		bool flag2 = (_player != null && _player.PropulsorActivo) || (_gameManager != null && _gameManager.panelAviso != null && _gameManager.panelAviso.activeSelf) || (_effects != null && _effects.ImportantSoundPlaying);
		float num = (((!_playableScene | flag) || Time.timeScale <= 0f) ? 0f : (_volume * (flag2 ? _effectDucking : 1f)));
		float maxDelta = Time.unscaledDeltaTime * Mathf.Max(0.01f, _volume) / Mathf.Max(0.01f, _fadeSeconds);
		_source.volume = Mathf.MoveTowards(_source.volume, _switching ? 0f : num, maxDelta);
		if (_switching)
		{
			_transitionSource.volume = Mathf.MoveTowards(_transitionSource.volume, num, maxDelta);
			if (_source.volume <= 0.0001f)
			{
				_source.Stop();
				AudioSource source = _source;
				_source = _transitionSource;
				_transitionSource = source;
				_switching = false;
			}
		}
		if (!_playableScene && _source.volume <= 0.0001f && (_effects == null || !_effects.ImportantSoundPlaying))
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private void OnDisable()
	{
		if (_owner)
		{
			SceneManager.sceneLoaded -= Rebind;
			if (_source != null)
			{
				_source.Stop();
				_source.volume = 0f;
			}
			if (_transitionSource != null)
			{
				_transitionSource.Stop();
				_transitionSource.volume = 0f;
			}
		}
	}

	private void OnDestroy()
	{
		if (Instance == this)
		{
			Instance = null;
		}
		if (_generatedClip != null)
		{
			UnityEngine.Object.Destroy(_generatedClip);
		}
	}
}
