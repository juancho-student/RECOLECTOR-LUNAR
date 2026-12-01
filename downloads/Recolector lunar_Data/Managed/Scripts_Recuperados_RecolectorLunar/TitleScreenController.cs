using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleScreenController : MonoBehaviour
{
	[Header("Configuración de Escena")]
	public string escenaInstrucciones = "StoryScreen";

	[Header("Elementos de UI")]
	public Button botonIniciar;

	public Button botonParticipantes;

	public Button botonSalir;

	public GameObject panelParticipantes;

	public Button botonCerrarParticipantes;

	public Button botonCerrarX;

	public TMP_Text textoParticipantes;

	public TMP_Text textoIndicacion;

	[Header("Audio")]
	public AudioSource audioSource;

	public AudioClip clipIniciar;

	private bool iniciando;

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
		if (clipIniciar == null)
		{
			clipIniciar = GenerarClipIniciar();
		}
	}

	private void Start()
	{
		Time.timeScale = 1f;
		if (botonIniciar != null)
		{
			botonIniciar.onClick.AddListener(IniciarJuego);
		}
		if (botonParticipantes != null)
		{
			botonParticipantes.onClick.AddListener(AbrirParticipantes);
		}
		if (botonSalir != null)
		{
			botonSalir.onClick.AddListener(SalirDelJuego);
		}
		if (botonCerrarParticipantes != null)
		{
			botonCerrarParticipantes.onClick.AddListener(CerrarParticipantes);
		}
		if (botonCerrarX != null)
		{
			botonCerrarX.onClick.AddListener(CerrarParticipantes);
		}
		if (panelParticipantes != null)
		{
			panelParticipantes.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (panelParticipantes != null && panelParticipantes.activeSelf)
		{
			if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
			{
				CerrarParticipantes();
			}
		}
		else if (!iniciando)
		{
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				SalirDelJuego();
			}
			else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
			{
				IniciarJuego();
			}
		}
	}

	public void SalirDelJuego()
	{
		Debug.Log("Saliendo del juego...");
		Application.Quit();
	}

	public void AbrirParticipantes()
	{
		if (panelParticipantes != null)
		{
			panelParticipantes.SetActive(value: true);
		}
	}

	public void CerrarParticipantes()
	{
		if (panelParticipantes != null)
		{
			panelParticipantes.SetActive(value: false);
		}
	}

	public void IniciarJuego()
	{
		if (!iniciando)
		{
			iniciando = true;
			Invoke("CargarEscenaInstrucciones", 1.1f);
		}
	}

	private void CargarEscenaInstrucciones()
	{
		SceneManager.LoadScene(escenaInstrucciones);
	}

	private AudioClip GenerarClipIniciar()
	{
		int num = 44100;
		float num2 = 0.45f;
		int num3 = (int)((float)num * num2);
		float[] array = new float[num3];
		float[] array2 = new float[3] { 440f, 659.25f, 880f };
		float num4 = num2 / (float)array2.Length;
		for (int i = 0; i < num3; i++)
		{
			float num5 = (float)i / (float)num;
			int num6 = Mathf.Clamp((int)(num5 / num4), 0, array2.Length - 1);
			float f = Mathf.Clamp01(1f - (num5 - (float)num6 * num4) / num4);
			array[i] = Mathf.Sin(MathF.PI * 2f * array2[num6] * num5) * Mathf.Pow(f, 1.2f) * 0.7f;
		}
		AudioClip audioClip = AudioClip.Create("SFX_Title_Start", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}
}
