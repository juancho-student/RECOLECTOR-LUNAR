using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LetreroNivel : MonoBehaviour
{
	[Header("Configuración")]
	[Tooltip("Texto a mostrar. Si está vacío, se autogenera según la escena (ej: ¡NIVEL 1!).")]
	public string textoNivel = "";

	[Tooltip("Tiempo que permanece visible el letrero antes de desvanecerse (1.5 segundos).")]
	public float duracionVisible = 1.5f;

	[Header("Referencias de UI")]
	public CanvasGroup canvasGroup;

	public RectTransform contenedorAnimado;

	public TextMeshProUGUI textoTitulo;

	public TextMeshProUGUI textoSubtitulo;

	[Header("Audio")]
	public AudioSource audioSource;

	public AudioClip clipAparicion;

	private void Awake()
	{
		if (canvasGroup == null)
		{
			canvasGroup = GetComponent<CanvasGroup>();
		}
		if (contenedorAnimado == null)
		{
			contenedorAnimado = GetComponent<RectTransform>();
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
		if (clipAparicion == null)
		{
			clipAparicion = GenerarClipFanfarria();
		}
	}

	private void Start()
	{
		if (string.IsNullOrEmpty(textoNivel))
		{
			textoNivel = FormatearNombreNivel(SceneManager.GetActiveScene().name);
		}
		if (textoTitulo != null)
		{
			textoTitulo.text = textoNivel;
		}
		StartCoroutine(RutinaAnimacionLetrero());
	}

	public static string FormatearNombreNivel(string sceneName)
	{
		if (sceneName.StartsWith("Level_0"))
		{
			string text = sceneName.Substring("Level_0".Length);
			return "¡NIVEL " + text + "!";
		}
		if (sceneName.StartsWith("Level_"))
		{
			string text2 = sceneName.Substring("Level_".Length);
			return "¡NIVEL " + text2 + "!";
		}
		return "¡MISIÓN INICIADA!";
	}

	private IEnumerator RutinaAnimacionLetrero()
	{
		if (canvasGroup != null)
		{
			canvasGroup.alpha = 0f;
		}
		if (contenedorAnimado != null)
		{
			contenedorAnimado.localScale = new Vector3(0.6f, 0.6f, 1f);
		}
		if (audioSource != null && clipAparicion != null)
		{
			audioSource.PlayOneShot(clipAparicion, 0.85f);
		}
		float duracionEntrada = 0.22f;
		float elapsed = 0f;
		while (elapsed < duracionEntrada)
		{
			elapsed += Time.deltaTime;
			float num = Mathf.Clamp01(elapsed / duracionEntrada);
			float num2 = Mathf.Lerp(0.6f, 1.06f, Mathf.Sin(num * MathF.PI * 0.5f));
			if (contenedorAnimado != null)
			{
				contenedorAnimado.localScale = new Vector3(num2, num2, 1f);
			}
			if (canvasGroup != null)
			{
				canvasGroup.alpha = num;
			}
			yield return null;
		}
		elapsed = 0f;
		while (elapsed < 0.08f)
		{
			elapsed += Time.deltaTime;
			float t = Mathf.Clamp01(elapsed / 0.08f);
			float num3 = Mathf.Lerp(1.06f, 1f, t);
			if (contenedorAnimado != null)
			{
				contenedorAnimado.localScale = new Vector3(num3, num3, 1f);
			}
			if (canvasGroup != null)
			{
				canvasGroup.alpha = 1f;
			}
			yield return null;
		}
		if (contenedorAnimado != null)
		{
			contenedorAnimado.localScale = Vector3.one;
		}
		if (canvasGroup != null)
		{
			canvasGroup.alpha = 1f;
		}
		yield return new WaitForSeconds(duracionVisible);
		float duracionSalida = 0.3f;
		elapsed = 0f;
		while (elapsed < duracionSalida)
		{
			elapsed += Time.deltaTime;
			float num4 = Mathf.Clamp01(elapsed / duracionSalida);
			if (canvasGroup != null)
			{
				canvasGroup.alpha = 1f - num4;
			}
			float num5 = Mathf.Lerp(1f, 1.08f, num4);
			if (contenedorAnimado != null)
			{
				contenedorAnimado.localScale = new Vector3(num5, num5, 1f);
			}
			yield return null;
		}
		if (canvasGroup != null)
		{
			canvasGroup.alpha = 0f;
		}
		gameObject.SetActive(value: false);
	}

	private AudioClip GenerarClipFanfarria()
	{
		int num = 44100;
		float num2 = 0.55f;
		int num3 = (int)((float)num * num2);
		float[] array = new float[num3];
		float[] array2 = new float[4] { 523.25f, 659.25f, 783.99f, 1046.5f };
		float num4 = num2 / (float)array2.Length;
		for (int i = 0; i < num3; i++)
		{
			float num5 = (float)i / (float)num;
			int num6 = Mathf.Clamp((int)(num5 / num4), 0, array2.Length - 1);
			float f = Mathf.Clamp01(1f - (num5 - (float)num6 * num4) / num4);
			array[i] = Mathf.Sin(MathF.PI * 2f * array2[num6] * num5) * Mathf.Pow(f, 1.3f) * 0.7f;
		}
		AudioClip audioClip = AudioClip.Create("SFX_NivelInicio", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}
}
