using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryScreenController : MonoBehaviour
{
	[Header("Configuración de Escena")]
	public string escenaTitulo = "TitleScreen";

	[Header("Elementos de UI")]
	public Button botonMenuPrincipal;

	public TMP_Text textoAgradecimiento;

	[Header("Audio")]
	public AudioSource audioSource;

	public AudioClip clipVictoria;

	private bool regresando;

	private void Awake()
	{
		if (audioSource == null)
		{
			audioSource = GetComponent<AudioSource>();
			if (audioSource == null)
			{
				audioSource = gameObject.AddComponent<AudioSource>();
			}
		}
		audioSource.playOnAwake = false;
		if (clipVictoria == null)
		{
			clipVictoria = GenerarClipFanfarria();
		}
	}

	private void Start()
	{
		Time.timeScale = 1f;
		if (botonMenuPrincipal != null)
		{
			botonMenuPrincipal.onClick.AddListener(VolverAlMenu);
		}
		if (LunarAudioFeedback.Instance != null)
		{
			if (!LunarAudioFeedback.Instance.HasFinalCelebration)
			{
				LunarAudioFeedback.Instance.PlayCompletion("FinalJuego", final: true, clipVictoria, 1f);
			}
		}
		else if (clipVictoria != null && audioSource != null)
		{
			audioSource.PlayOneShot(clipVictoria, 1f);
		}
	}

	private void Update()
	{
		if (!regresando && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape)))
		{
			VolverAlMenu();
		}
	}

	public void VolverAlMenu()
	{
		if (!regresando)
		{
			regresando = true;
			Invoke("CargarMenu", 0.25f);
		}
	}

	private void CargarMenu()
	{
		SceneManager.LoadScene(escenaTitulo);
	}

	private AudioClip GenerarClipFanfarria()
	{
		int num = 44100;
		float num2 = 2.2f;
		int num3 = (int)((float)num * num2);
		float[] array = new float[num3];
		float[] array2 = new float[6] { 523.25f, 523.25f, 659.25f, 783.99f, 1046.5f, 1318.51f };
		float num4 = 0.32f;
		for (int i = 0; i < num3; i++)
		{
			float num5 = (float)i / (float)num;
			int num6 = Mathf.Clamp((int)(num5 / num4), 0, array2.Length - 1);
			float num7 = array2[num6];
			float f = Mathf.Clamp01(1f - num5 / num2);
			float num8 = Mathf.Sin(MathF.PI * 2f * num7 * num5) * 0.5f + Mathf.Sin(MathF.PI * 4f * num7 * num5) * 0.25f + Mathf.Sin(MathF.PI * 6f * num7 * num5) * 0.1f;
			array[i] = num8 * Mathf.Pow(f, 0.8f) * 0.75f;
		}
		AudioClip audioClip = AudioClip.Create("SFX_Victory_Fanfare", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}
}
