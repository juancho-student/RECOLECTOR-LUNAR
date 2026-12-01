using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InstructionsScreenController : MonoBehaviour
{
	[Header("Configuración de Escenas")]
	public string escenaNivel1 = "Level_01";

	public string escenaTitulo = "TitleScreen";

	[Header("Botones de Navegación")]
	public Button botonContinuar;

	public Button botonVolver;

	[Header("Audio")]
	public AudioSource audioSource;

	public AudioClip clipContinuar;

	public AudioClip clipVolver;

	private bool avanzando;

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
		if (clipContinuar == null)
		{
			clipContinuar = GenerarClipBoton(confirmar: true);
		}
		if (clipVolver == null)
		{
			clipVolver = GenerarClipBoton(confirmar: false);
		}
	}

	private void Start()
	{
		Time.timeScale = 1f;
		if (botonContinuar != null)
		{
			botonContinuar.onClick.AddListener(ContinuarAlNivel1);
		}
		if (botonVolver != null)
		{
			botonVolver.onClick.AddListener(VolverAlTitulo);
		}
	}

	private void Update()
	{
		if (!avanzando)
		{
			if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
			{
				ContinuarAlNivel1();
			}
			else if (Input.GetKeyDown(KeyCode.Escape))
			{
				VolverAlTitulo();
			}
		}
	}

	public void ContinuarAlNivel1()
	{
		if (!avanzando)
		{
			avanzando = true;
			if (audioSource != null && clipContinuar != null)
			{
				audioSource.PlayOneShot(clipContinuar, 0.9f);
			}
			Invoke("CargarNivel1", 0.25f);
		}
	}

	public void VolverAlTitulo()
	{
		if (!avanzando)
		{
			avanzando = true;
			if (audioSource != null && clipVolver != null)
			{
				audioSource.PlayOneShot(clipVolver, 0.8f);
			}
			Invoke("CargarTitulo", 0.2f);
		}
	}

	private void CargarNivel1()
	{
		PlayerPrefs.SetString("Lunar.NextLevel", "Level_01");
		PlayerPrefs.Save();
		SceneManager.LoadScene("SuitSelection");
	}

	private void CargarTitulo()
	{
		SceneManager.LoadScene(escenaTitulo);
	}

	private AudioClip GenerarClipBoton(bool confirmar)
	{
		int num = 44100;
		float num2 = (confirmar ? 0.35f : 0.2f);
		int num3 = (int)((float)num * num2);
		float[] array = new float[num3];
		float num4 = (confirmar ? 660f : 350f);
		for (int i = 0; i < num3; i++)
		{
			float num5 = (float)i / (float)num;
			float num6 = Mathf.Clamp01(1f - num5 / num2);
			array[i] = Mathf.Sin(MathF.PI * 2f * num4 * num5) * num6 * 0.6f;
		}
		AudioClip audioClip = AudioClip.Create(confirmar ? "SFX_Continuar" : "SFX_Volver", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}
}
