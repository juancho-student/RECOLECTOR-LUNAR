using System;
using System.Collections;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
	[Header("Visuales de la Bandera")]
	public SpriteRenderer spriteRenderer;

	public SpriteMask spriteMask;

	public Sprite spriteInactivo;

	public Sprite spriteActivo;

	[Header("Estado")]
	public bool estaActivado;

	public Vector3 offsetRespawn = new Vector3(0f, 0.45f, 0f);

	[Header("Audio y Efectos")]
	public AudioSource audioSource;

	public AudioClip clipActivacion;

	[SerializeField]
	private LunarSoundVariation _variacionActivacion = new LunarSoundVariation();

	[SerializeField]
	private GameManager _gameManager;

	[Min(0.05f)]
	[SerializeField]
	private float _duracionPulso = 0.4f;

	[Range(0f, 1f)]
	[SerializeField]
	private float _intensidadPulso = 0.35f;

	private Color _colorBase;

	private Vector3 escalaBase = Vector3.one;

	private Coroutine corrutinaAnimacion;

	private void Awake()
	{
		if (spriteRenderer == null)
		{
			spriteRenderer = GetComponent<SpriteRenderer>();
		}
		if (spriteMask == null)
		{
			spriteMask = GetComponent<SpriteMask>();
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
		escalaBase = transform.localScale;
		if (clipActivacion == null)
		{
			clipActivacion = GenerarClipActivacion();
		}
	}

	private void Start()
	{
		ActualizarVisuales();
	}

	public void ActualizarVisuales()
	{
		if (spriteRenderer != null)
		{
			spriteRenderer.sprite = (estaActivado ? spriteActivo : spriteInactivo);
		}
		if (spriteMask != null && spriteMask.sprite == null)
		{
			spriteMask.sprite = ((spriteActivo != null) ? spriteActivo : spriteInactivo);
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.CompareTag("Player"))
		{
			PlayerHealth component = other.GetComponent<PlayerHealth>();
			Vector3 nuevaPosicion = transform.position + offsetRespawn;
			if (component != null)
			{
				component.ActivarCheckpoint(nuevaPosicion);
			}
			if (!estaActivado)
			{
				Activar();
			}
		}
	}

	public void Activar()
	{
		if (!estaActivado)
		{
			estaActivado = true;
			ActualizarVisuales();
			if (spriteRenderer != null)
			{
				_colorBase = spriteRenderer.color;
			}
			_variacionActivacion.Play(audioSource, clipActivacion, 0.75f);
			if (_gameManager != null)
			{
				_gameManager.MostrarAviso("CHECKPOINT ALCANZADO");
			}
			if (corrutinaAnimacion != null)
			{
				StopCoroutine(corrutinaAnimacion);
			}
			corrutinaAnimacion = StartCoroutine(AnimarActivacion());
			Debug.Log("¡Checkpoint alcanzado y activado!: " + gameObject.name);
		}
	}

	private IEnumerator AnimarActivacion()
	{
		float t = 0f;
		while (t < _duracionPulso)
		{
			t += Time.deltaTime;
			float num = Mathf.Sin(Mathf.Clamp01(t / Mathf.Max(0.05f, _duracionPulso)) * MathF.PI);
			if (spriteRenderer != null)
			{
				Color color = Color.Lerp(_colorBase, new Color(0.5f, 1f, 0.85f, _colorBase.a), num * _intensidadPulso);
				spriteRenderer.color = color;
			}
			yield return null;
		}
		if (spriteRenderer != null)
		{
			spriteRenderer.color = _colorBase;
		}
		corrutinaAnimacion = null;
	}

	private void OnDisable()
	{
		if (corrutinaAnimacion != null)
		{
			StopCoroutine(corrutinaAnimacion);
			corrutinaAnimacion = null;
			if (spriteRenderer != null)
			{
				spriteRenderer.color = _colorBase;
			}
		}
	}

	private AudioClip GenerarClipActivacion()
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
			float num7 = array2[num6];
			float f = Mathf.Clamp01(1f - num5 / num2);
			float num8 = Mathf.Sin(MathF.PI * 2f * num7 * num5) * 0.5f + Mathf.Sin(MathF.PI * 4f * num7 * num5) * 0.25f;
			array[i] = num8 * Mathf.Pow(f, 1.2f) * 0.65f;
		}
		AudioClip audioClip = AudioClip.Create("SFX_Checkpoint", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}
}
