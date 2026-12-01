using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
	[Header("Muestras")]
	public int muestras;

	public int muestrasNecesarias = 5;

	[Header("Textos de pantalla")]
	public TextMeshProUGUI textoMuestras;

	public TextMeshProUGUI textoVictoria;

	public TextMeshProUGUI textoAviso;

	[Header("Paneles Mejorados")]
	public GameObject panelVictoria;

	public GameObject panelAviso;

	[Header("Progresión")]
	public string siguienteEscena = "Level_02";

	public float tiempoEsperaTransicion = 0.6f;

	[Header("Audio")]
	public AudioSource audioSource;

	public AudioClip clipRecogerMuestra;

	public AudioClip clipVictoria;

	public AudioClip clipAviso;

	public AudioClip clipMisionIniciada;

	[Header("Feedback de muestras")]
	[SerializeField]
	private LunarSoundVariation _variacionMuestra = new LunarSoundVariation();

	[SerializeField]
	private AudioSource _audioMuestras;

	[Range(0f, 1f)]
	[SerializeField]
	private float _volumenMuestra = 0.95f;

	[Header("Celebración y final de aventura")]
	[SerializeField]
	private bool _ultimoNivel;

	[SerializeField]
	private AudioClip _clipFinalJuego;

	[Range(0f, 1f)]
	[SerializeField]
	private float _volumenNivel = 0.9f;

	[Range(0f, 1f)]
	[SerializeField]
	private float _volumenFinal = 1f;

	private bool _cargandoEscena;

	private float _pulsoMuestra;

	private Color _colorMuestras;

	private Coroutine ocultarAviso;

	private bool nivelCompletado;

	public bool NivelFinalizado => nivelCompletado;

	private void Awake()
	{
		if (textoMuestras != null)
		{
			_colorMuestras = textoMuestras.color;
		}
		if (audioSource == null)
		{
			audioSource = GetComponent<AudioSource>();
			if (audioSource == null)
			{
				audioSource = gameObject.AddComponent<AudioSource>();
			}
		}
		audioSource.playOnAwake = false;
		clipRecogerMuestra = Resources.Load<AudioClip>("Audio/SamplePickup") ?? clipRecogerMuestra;
		clipVictoria = Resources.Load<AudioClip>("Audio/LevelCompleted") ?? clipVictoria;
		_clipFinalJuego = Resources.Load<AudioClip>("Audio/GameCompleted") ?? _clipFinalJuego;
		GenerarSonidosProcedimentales();
	}

	private void Start()
	{
		if (panelVictoria != null)
		{
			panelVictoria.SetActive(value: false);
		}
		if (textoVictoria != null)
		{
			textoVictoria.gameObject.SetActive(value: false);
		}
		if (panelAviso != null)
		{
			panelAviso.SetActive(value: false);
		}
		if (textoAviso != null)
		{
			textoAviso.gameObject.SetActive(value: false);
		}
		ActualizarContador();
		if (UnityEngine.Object.FindAnyObjectByType<LetreroNivel>() == null)
		{
			MostrarAviso("MISIÓN INICIADA");
			if (!LunarIntroMusic.HasReachedLevelOne)
			{
				ReproducirClip(clipMisionIniciada, 0.9f);
			}
		}
	}

	public void RecogerMuestra()
	{
		if (!nivelCompletado)
		{
			muestras++;
			Debug.Log("Muestras: " + muestras + " / " + muestrasNecesarias);
			ActualizarContador();
			if (LunarAudioFeedback.Instance != null)
			{
				LunarAudioFeedback.Instance.PlayPickup(clipRecogerMuestra, _volumenMuestra);
			}
			else
			{
				_variacionMuestra.Play((_audioMuestras != null) ? _audioMuestras : audioSource, clipRecogerMuestra, _volumenMuestra);
			}
			_pulsoMuestra = 0.4f;
		}
	}

	private void ActualizarContador()
	{
		if (textoMuestras != null)
		{
			textoMuestras.text = muestras + "/" + muestrasNecesarias;
			textoMuestras.gameObject.SetActive(value: true);
		}
	}

	public void IntentarSalirDelNivel()
	{
		if (!nivelCompletado)
		{
			if (muestras >= muestrasNecesarias)
			{
				NivelCompletado();
				return;
			}
			MostrarAviso("Faltan " + (muestrasNecesarias - muestras) + " muestras");
			ReproducirClip(clipAviso, 0.75f);
		}
	}

	private void NivelCompletado()
	{
		if (nivelCompletado)
		{
			return;
		}
		nivelCompletado = true;
		Debug.Log("¡NIVEL COMPLETADO! Transladando a: " + siguienteEscena);
		PlayerController playerController = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
		if (playerController != null)
		{
			Rigidbody2D component = playerController.GetComponent<Rigidbody2D>();
			if (component != null)
			{
				component.linearVelocity = Vector2.zero;
			}
			playerController.enabled = false;
		}
		if (panelVictoria != null)
		{
			panelVictoria.SetActive(value: true);
		}
		if (textoVictoria != null)
		{
			textoVictoria.text = "¡MISIÓN CUMPLIDA!";
			textoVictoria.gameObject.SetActive(value: true);
		}
		if (panelAviso != null)
		{
			panelAviso.SetActive(value: false);
		}
		if (textoAviso != null)
		{
			textoAviso.gameObject.SetActive(value: false);
		}
		if (LunarAudioFeedback.Instance != null)
		{
			LunarAudioFeedback.Instance.PlayCompletion(gameObject.scene.name, _ultimoNivel, _ultimoNivel ? _clipFinalJuego : clipVictoria, _ultimoNivel ? _volumenFinal : _volumenNivel);
		}
		else
		{
			ReproducirClip((_ultimoNivel && _clipFinalJuego != null) ? _clipFinalJuego : clipVictoria, _ultimoNivel ? _volumenFinal : _volumenNivel);
		}
		StartCoroutine(RutinaTransladarSiguienteNivel());
	}

	private IEnumerator RutinaTransladarSiguienteNivel()
	{
		yield return new WaitForSeconds(tiempoEsperaTransicion);
		CargarSiguienteNivel();
	}

	public void CargarSiguienteNivel()
	{
		if (!_cargandoEscena && !string.IsNullOrEmpty(siguienteEscena))
		{
			_cargandoEscena = true;
			Time.timeScale = 1f;
			if (_ultimoNivel)
			{
				SceneManager.LoadScene(siguienteEscena);
				return;
			}
			PlayerPrefs.SetString("Lunar.NextLevel", siguienteEscena);
			PlayerPrefs.Save();
			SceneManager.LoadScene("SuitSelection");
		}
	}

	private void Update()
	{
		if (_pulsoMuestra > 0f && textoMuestras != null)
		{
			_pulsoMuestra = Mathf.Max(0f, _pulsoMuestra - Time.deltaTime);
			textoMuestras.color = Color.Lerp(_colorMuestras, new Color(0.45f, 1f, 0.85f, 1f), _pulsoMuestra / 0.4f);
		}
		if (nivelCompletado && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)))
		{
			StopAllCoroutines();
			CargarSiguienteNivel();
		}
	}

	public void MostrarAviso(string mensaje)
	{
		if (panelAviso != null)
		{
			panelAviso.SetActive(value: true);
		}
		if (textoAviso != null)
		{
			textoAviso.text = mensaje;
			textoAviso.gameObject.SetActive(value: true);
		}
		if (ocultarAviso != null)
		{
			StopCoroutine(ocultarAviso);
		}
		ocultarAviso = StartCoroutine(OcultarAvisoRutina());
	}

	private IEnumerator OcultarAvisoRutina()
	{
		yield return new WaitForSecondsRealtime(2.5f);
		if (textoAviso != null)
		{
			textoAviso.gameObject.SetActive(value: false);
		}
		if (panelAviso != null)
		{
			panelAviso.SetActive(value: false);
		}
	}

	public void ReproducirClip(AudioClip clip, float volumen = 1f)
	{
		if (clip != null && audioSource != null)
		{
			audioSource.PlayOneShot(clip, volumen);
		}
	}

	private void GenerarSonidosProcedimentales()
	{
		if (clipRecogerMuestra == null)
		{
			clipRecogerMuestra = CrearClipMuestra();
		}
		if (clipVictoria == null)
		{
			clipVictoria = CrearClipVictoria();
		}
		if (clipAviso == null)
		{
			clipAviso = CrearClipAlerta();
		}
		if (clipMisionIniciada == null)
		{
			clipMisionIniciada = CrearClipInicio();
		}
	}

	private AudioClip CrearClipMuestra()
	{
		int num = 44100;
		float num2 = 0.32f;
		int num3 = (int)((float)num * num2);
		float[] array = new float[num3];
		for (int i = 0; i < num3; i++)
		{
			float num4 = (float)i / (float)num;
			float num5;
			if (num4 < 0.1f)
			{
				num5 = 880f;
			}
			else
			{
				num5 = ((num4 < 0.2f) ? 1318f : 1760f);
			}
			float num6 = Mathf.Clamp01(1f - num4 / num2);
			array[i] = Mathf.Sin(MathF.PI * 2f * num5 * num4) * num6 * num6 * 0.7f;
		}
		AudioClip audioClip = AudioClip.Create("SFX_Muestra", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}

	private AudioClip CrearClipVictoria()
	{
		int num = 44100;
		float num2 = 1.5f;
		int num3 = (int)((float)num * num2);
		float[] array = new float[num3];
		float[] array2 = new float[4] { 523.25f, 659.25f, 783.99f, 1046.5f };
		for (int i = 0; i < num3; i++)
		{
			float num4 = (float)i / (float)num;
			int num5 = Mathf.Clamp((int)(num4 / 0.25f), 0, array2.Length - 1);
			float num6 = Mathf.Clamp01(1f - num4 / num2);
			array[i] = (Mathf.Sin(MathF.PI * 2f * array2[num5] * num4) * 0.6f + Mathf.Sin(MathF.PI * 4f * array2[num5] * num4) * 0.2f) * num6;
		}
		AudioClip audioClip = AudioClip.Create("SFX_Victoria", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}

	private AudioClip CrearClipAlerta()
	{
		int num = 44100;
		float num2 = 0.25f;
		int num3 = (int)((float)num * num2);
		float[] array = new float[num3];
		for (int i = 0; i < num3; i++)
		{
			float num4 = (float)i / (float)num;
			float num5 = ((num4 < 0.12f) ? 750f : 580f);
			float num6 = Mathf.Sin(MathF.PI * (num4 / num2));
			array[i] = Mathf.Sin(MathF.PI * 2f * num5 * num4) * num6 * 0.6f;
		}
		AudioClip audioClip = AudioClip.Create("SFX_Alerta", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}

	private AudioClip CrearClipInicio()
	{
		int num = 44100;
		float num2 = 0.85f;
		int num3 = (int)((float)num * num2);
		float[] array = new float[num3];
		float[] array2 = new float[4] { 440f, 554.37f, 659.25f, 880f };
		float num4 = num2 / (float)array2.Length;
		for (int i = 0; i < num3; i++)
		{
			float num5 = (float)i / (float)num;
			int num6 = Mathf.Clamp((int)(num5 / num4), 0, array2.Length - 1);
			float f = Mathf.Clamp01(1f - (num5 - (float)num6 * num4) / num4);
			array[i] = Mathf.Sin(MathF.PI * 2f * array2[num6] * num5) * Mathf.Pow(f, 1.2f) * 0.6f;
		}
		AudioClip audioClip = AudioClip.Create("SFX_Inicio", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}
}
