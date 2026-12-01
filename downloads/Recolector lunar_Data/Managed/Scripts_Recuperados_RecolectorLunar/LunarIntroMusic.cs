using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(-10000)]
public sealed class LunarIntroMusic : MonoBehaviour
{
	private static LunarIntroMusic instance;

	private AudioSource musicSource;

	private AudioSource uiSource;

	private static AudioClip buttonClip;

	private static Sprite buttonSprite;

	private readonly HashSet<Button> wiredButtons = new HashSet<Button>();

	public static bool IsPlaying
	{
		get
		{
			if (instance != null && instance.musicSource != null)
			{
				return instance.musicSource.isPlaying;
			}
			return false;
		}
	}

	public static bool HasReachedLevelOne { get; private set; }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		instance = null;
		HasReachedLevelOne = false;
		buttonClip = null;
		buttonSprite = null;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void CreateAtGameStart()
	{
		if (!(instance != null))
		{
			new GameObject("LunarIntroMusic").AddComponent<LunarIntroMusic>();
		}
	}

	private void Awake()
	{
		if (instance != null && instance != this)
		{
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		instance = this;
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		musicSource = gameObject.AddComponent<AudioSource>();
		musicSource.playOnAwake = false;
		musicSource.loop = true;
		musicSource.spatialBlend = 0f;
		musicSource.volume = 0.78f;
		musicSource.clip = Resources.Load<AudioClip>("Audio/Intro");
		uiSource = gameObject.AddComponent<AudioSource>();
		uiSource.playOnAwake = false;
		uiSource.loop = false;
		uiSource.spatialBlend = 0f;
		uiSource.priority = 48;
		uiSource.volume = 0.8f;
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void Start()
	{
		if (IsIntroMusicScene(SceneManager.GetActiveScene().name))
		{
			PlayIntroIfNeeded();
		}
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (scene.name == "TitleScreen")
		{
			HasReachedLevelOne = false;
		}
		else if (scene.name.StartsWith("Level_"))
		{
			HasReachedLevelOne = true;
		}
		Button[] array = UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Include);
		for (int i = 0; i < array.Length; i++)
		{
			AttachButton(array[i]);
		}
		if (IsIntroMusicScene(scene.name))
		{
			PlayIntroIfNeeded();
		}
		else if (musicSource != null && musicSource.isPlaying)
		{
			musicSource.Stop();
		}
	}

	private static bool IsIntroMusicScene(string sceneName)
	{
		switch (sceneName)
		{
		default:
			return sceneName == "VictoryScreen";
		case "TitleScreen":
		case "StoryScreen":
		case "InstructionsScreen":
			return true;
		}
	}

	private void PlayIntroIfNeeded()
	{
		if (!(musicSource == null) && !(musicSource.clip == null) && !musicSource.isPlaying)
		{
			musicSource.time = 0f;
			musicSource.Play();
		}
	}

	public static void AttachButton(Button button)
	{
		if (instance == null || button == null || !instance.wiredButtons.Add(button))
		{
			return;
		}
		Image image = button.targetGraphic as Image;
		if (image == null)
		{
			image = button.GetComponent<Image>();
		}
		if (image != null)
		{
			if (buttonSprite == null)
			{
				buttonSprite = Resources.Load<Sprite>("UI/LunarButtonMask");
			}
			if (buttonSprite != null)
			{
				image.sprite = buttonSprite;
				image.type = Image.Type.Simple;
				image.preserveAspect = false;
				image.color = Color.white;
			}
			image.raycastTarget = true;
			button.targetGraphic = image;
			ColorBlock colors = button.colors;
			colors.normalColor = Color.white;
			colors.highlightedColor = new Color(0.78f, 0.96f, 1f, 1f);
			colors.pressedColor = new Color(0.58f, 0.83f, 0.92f, 1f);
			colors.selectedColor = colors.highlightedColor;
			colors.disabledColor = new Color(0.42f, 0.48f, 0.55f, 0.72f);
			button.colors = colors;
		}
		button.onClick.AddListener(PlayButtonClick);
	}

	public static void PlayButtonClick()
	{
		if (instance == null || instance.uiSource == null)
		{
			return;
		}
		if (buttonClip == null)
		{
			buttonClip = Resources.Load<AudioClip>("Audio/SelectionButton");
			if (buttonClip == null)
			{
				buttonClip = CreateFallbackButtonClip();
			}
		}
		instance.uiSource.PlayOneShot(buttonClip, 0.8f);
	}

	private static AudioClip CreateFallbackButtonClip()
	{
		int num = Mathf.RoundToInt(1653.7501f);
		float[] array = new float[num];
		for (int i = 0; i < num; i++)
		{
			float num2 = (float)i / 22050f;
			float num3 = Mathf.Pow(1f - num2 / 0.075f, 2.4f);
			float num4 = Mathf.Lerp(1120f, 760f, num2 / 0.075f);
			array[i] = Mathf.Sin(MathF.PI * 2f * num4 * num2) * num3 * 0.42f;
		}
		AudioClip audioClip = AudioClip.Create("SFX_Vestidor_Button_Click", num, 1, 22050, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}

	private void OnDestroy()
	{
		if (!(instance != this))
		{
			SceneManager.sceneLoaded -= OnSceneLoaded;
			instance = null;
			HasReachedLevelOne = false;
		}
	}
}
