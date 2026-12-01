using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LunarAudioFeedback : MonoBehaviour
{
	private struct Request
	{
		public AudioClip Clip;

		public float Volume;

		public float Pitch;
	}

	[Header("Fuentes persistentes")]
	[SerializeField]
	private AudioSource[] _pickupSources = new AudioSource[5];

	[SerializeField]
	private AudioSource _completionSource;

	[Header("Ganancias y variación de muestras")]
	[Range(0f, 1f)]
	[SerializeField]
	private float _pickupGain = 0.9f;

	[SerializeField]
	private Vector2 _pickupPitch = new Vector2(0.98f, 1.02f);

	[SerializeField]
	private AudioClip[] _sampleVariants = new AudioClip[0];

	[SerializeField]
	private AudioClip _levelClip;

	[SerializeField]
	private AudioClip _finalClip;

	[Range(0f, 1f)]
	[SerializeField]
	private float _levelGain = 0.85f;

	[Range(0f, 1f)]
	[SerializeField]
	private float _finalGain = 0.9f;

	private readonly Queue<Request> _pending = new Queue<Request>();

	private readonly Queue<Request> _pendingCompletions = new Queue<Request>();

	private readonly HashSet<string> _completedLevels = new HashSet<string>();

	private float[] _voiceVolumes;

	private AudioClip _generatedFinal;

	private AudioClip _lastSample;

	private int _activeVoices;

	private bool _owner;

	public static LunarAudioFeedback Instance { get; private set; }

	public bool HasFinalCelebration { get; private set; }

	public int PickupRequests { get; private set; }

	public int CompletionCount { get; private set; }

	public int QueuedPickups => _pending.Count;

	public bool ImportantSoundPlaying
	{
		get
		{
			if ((!(_completionSource != null) || !_completionSource.isPlaying) && _activeVoices <= 0 && _pending.Count <= 0)
			{
				return _pendingCompletions.Count > 0;
			}
			return true;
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
			enabled = false;
			return;
		}
		Instance = this;
		_owner = true;
		if (_sampleVariants == null || _sampleVariants.Length == 0)
		{
			AudioClip audioClip = Resources.Load<AudioClip>("Audio/SamplePickup");
			if (audioClip != null)
			{
				_sampleVariants = new AudioClip[1] { audioClip };
			}
		}
		if (_levelClip == null)
		{
			_levelClip = Resources.Load<AudioClip>("Audio/LevelCompleted");
		}
		if (_finalClip == null)
		{
			_finalClip = Resources.Load<AudioClip>("Audio/GameCompleted");
		}
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		if (_pickupSources == null || _pickupSources.Length == 0)
		{
			_pickupSources = new AudioSource[5];
		}
		_voiceVolumes = new float[_pickupSources.Length];
		for (int i = 0; i < _pickupSources.Length; i++)
		{
			if (_pickupSources[i] == null)
			{
				_pickupSources[i] = gameObject.AddComponent<AudioSource>();
			}
			_pickupSources[i].playOnAwake = false;
			_pickupSources[i].loop = false;
			_pickupSources[i].spatialBlend = 0f;
			_pickupSources[i].priority = 64;
		}
		if (_completionSource == null)
		{
			_completionSource = gameObject.AddComponent<AudioSource>();
		}
		_completionSource.playOnAwake = false;
		_completionSource.loop = false;
		_completionSource.spatialBlend = 0f;
		_completionSource.priority = 32;
		SceneManager.sceneLoaded += SceneLoaded;
	}

	private void SceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (!(scene.name != "TitleScreen"))
		{
			_completedLevels.Clear();
			HasFinalCelebration = false;
		}
	}

	public void PlayPickup(AudioClip fallback, float volume)
	{
		AudioClip audioClip = fallback;
		if (_sampleVariants != null && _sampleVariants.Length != 0)
		{
			int num = UnityEngine.Random.Range(0, _sampleVariants.Length);
			for (int i = 0; i < _sampleVariants.Length; i++)
			{
				AudioClip audioClip2 = _sampleVariants[(num + i) % _sampleVariants.Length];
				if (audioClip2 != null && (audioClip2 != _lastSample || audioClip == null))
				{
					audioClip = audioClip2;
					break;
				}
			}
		}
		if (!(audioClip == null))
		{
			_lastSample = audioClip;
			PickupRequests++;
			_pending.Enqueue(new Request
			{
				Clip = audioClip,
				Volume = Mathf.Clamp01(volume),
				Pitch = UnityEngine.Random.Range(Mathf.Clamp(Mathf.Min(_pickupPitch.x, _pickupPitch.y), 0.1f, 3f), Mathf.Clamp(Mathf.Max(_pickupPitch.x, _pickupPitch.y), 0.1f, 3f))
			});
			Dispatch();
		}
	}

	private void Dispatch()
	{
		if (!_completionSource.isPlaying && _pendingCompletions.Count > 0)
		{
			Request request = _pendingCompletions.Dequeue();
			_completionSource.clip = request.Clip;
			_completionSource.pitch = 1f;
			_completionSource.volume = request.Volume;
			_completionSource.Play();
		}
		for (int i = 0; i < _pickupSources.Length; i++)
		{
			if (_pending.Count <= 0)
			{
				break;
			}
			if (!_pickupSources[i].isPlaying)
			{
				Request request2 = _pending.Dequeue();
				_voiceVolumes[i] = request2.Volume;
				_pickupSources[i].clip = request2.Clip;
				_pickupSources[i].pitch = request2.Pitch;
				_pickupSources[i].volume = 0f;
				_pickupSources[i].Play();
			}
		}
		_activeVoices = 0;
		AudioSource[] pickupSources = _pickupSources;
		for (int j = 0; j < pickupSources.Length; j++)
		{
			if (pickupSources[j].isPlaying)
			{
				_activeVoices++;
			}
		}
		float num = (_completionSource.isPlaying ? 0.5f : 1f);
		for (int k = 0; k < _pickupSources.Length; k++)
		{
			_pickupSources[k].volume = _pickupGain * num * _voiceVolumes[k] / (float)Mathf.Max(1, _activeVoices);
		}
	}

	private void Update()
	{
		if (_owner)
		{
			Dispatch();
		}
	}

	public bool PlayCompletion(string levelKey, bool final, AudioClip fallback, float volume)
	{
		if (!_completedLevels.Add(levelKey) || (final && HasFinalCelebration))
		{
			return false;
		}
		AudioClip audioClip;
		if (final)
		{
			audioClip = ((_finalClip != null) ? _finalClip : fallback);
		}
		else
		{
			audioClip = ((_levelClip != null) ? _levelClip : fallback);
		}
		if (final && audioClip == null)
		{
			audioClip = GenerateFinal();
		}
		if (audioClip == null)
		{
			return false;
		}
		if (final)
		{
			HasFinalCelebration = true;
		}
		CompletionCount++;
		_pendingCompletions.Enqueue(new Request
		{
			Clip = audioClip,
			Volume = Mathf.Clamp01(volume) * (final ? _finalGain : _levelGain),
			Pitch = 1f
		});
		Dispatch();
		return true;
	}

	private AudioClip GenerateFinal()
	{
		if (_generatedFinal != null)
		{
			return _generatedFinal;
		}
		float[] array = new float[61740];
		float[] array2 = new float[6] { 523.25f, 659.25f, 783.99f, 1046.5f, 1318.51f, 1567.98f };
		for (int i = 0; i < array.Length; i++)
		{
			float num = (float)i / 22050f;
			int num2 = Mathf.Min(array2.Length - 1, (int)(num / 0.32f));
			float num3 = Mathf.Clamp01(num / 0.025f);
			float num4 = Mathf.Clamp01((2.8f - num) / 0.65f);
			float num5 = array2[num2];
			array[i] = (Mathf.Sin(MathF.PI * 2f * num5 * num) * 0.5f + Mathf.Sin(MathF.PI * 2f * num5 * 0.5f * num) * 0.15f + Mathf.Sin(MathF.PI * 4f * num5 * num) * 0.1f) * num3 * num4;
		}
		_generatedFinal = AudioClip.Create("SFX_Final_Aventura_Lunar", array.Length, 1, 22050, stream: false);
		_generatedFinal.SetData(array, 0);
		return _generatedFinal;
	}

	private void OnDestroy()
	{
		if (_owner)
		{
			SceneManager.sceneLoaded -= SceneLoaded;
			if (Instance == this)
			{
				Instance = null;
			}
			if (_generatedFinal != null)
			{
				UnityEngine.Object.Destroy(_generatedFinal);
			}
		}
	}
}
