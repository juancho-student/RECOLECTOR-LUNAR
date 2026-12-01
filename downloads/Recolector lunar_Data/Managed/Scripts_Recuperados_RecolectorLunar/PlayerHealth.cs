using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
	[Header("Configuración de Vidas")]
	public int vidasMaximas = 3;

	public int vidas = 3;

	[Header("Interfaz de Vidas")]
	public TMP_Text textoVidas;

	public Image[] iconosVidas;

	[Header("Pantalla Game Over")]
	public GameObject panelGameOver;

	public GameObject textoGameOver;

	public GameObject botonReintentar;

	[Header("Audio")]
	public AudioSource audioSource;

	public AudioClip clipDano;

	public AudioClip clipGameOver;

	[Header("Feedback de daño")]
	[SerializeField]
	private LunarSoundVariation _variacionDano = new LunarSoundVariation();

	[Min(0f)]
	[SerializeField]
	private float _proteccionTrasDano = 0.65f;

	private float _siguienteDano;

	private LunarFeedback _feedback;

	private PlayerController _controller;

	private Rigidbody2D _body;

	private Vector3 posicionCheckpoint;

	private bool gameOver;

	public bool GameOver => gameOver;

	private void Awake()
	{
		_feedback = GetComponent<LunarFeedback>();
		_controller = GetComponent<PlayerController>();
		_body = GetComponent<Rigidbody2D>();
		if (audioSource == null)
		{
			audioSource = GetComponent<AudioSource>();
			if (audioSource == null)
			{
				audioSource = gameObject.AddComponent<AudioSource>();
			}
		}
		audioSource.playOnAwake = false;
		clipDano = Resources.Load<AudioClip>("Audio/LifeLost") ?? clipDano;
		clipGameOver = Resources.Load<AudioClip>("Audio/GameOver") ?? clipGameOver;
		if (clipDano == null)
		{
			clipDano = GenerarClipDano();
		}
		if (clipGameOver == null)
		{
			clipGameOver = GenerarClipGameOver();
		}
	}

	private void Start()
	{
		posicionCheckpoint = transform.position;
		vidas = vidasMaximas;
		ActualizarContadorVidas();
		if (panelGameOver != null)
		{
			panelGameOver.SetActive(value: false);
		}
		if (textoGameOver != null)
		{
			textoGameOver.SetActive(value: false);
		}
		if (botonReintentar != null)
		{
			botonReintentar.SetActive(value: false);
		}
		Time.timeScale = 1f;
	}

	public void ActivarCheckpoint(Vector3 nuevaPosicion)
	{
		posicionCheckpoint = nuevaPosicion;
		Debug.Log("Nuevo checkpoint guardado.");
	}

	public void PerderVida()
	{
		if (vidas > 0 && !gameOver && !(Time.time < _siguienteDano))
		{
			_siguienteDano = Time.time + _proteccionTrasDano;
			vidas--;
			if (_feedback != null)
			{
				_feedback.PlayDamage();
			}
			ActualizarContadorVidas();
			Debug.Log("Vidas restantes: " + vidas);
			if (vidas > 0)
			{
				_variacionDano.Play(audioSource, clipDano, 0.8f);
				Respawn();
			}
			else
			{
				MostrarGameOver();
			}
		}
	}

	private void ActualizarContadorVidas()
	{
		if (textoVidas != null)
		{
			textoVidas.text = "Vidas: " + vidas;
		}
		if (iconosVidas == null || iconosVidas.Length == 0)
		{
			return;
		}
		for (int i = 0; i < iconosVidas.Length; i++)
		{
			if (iconosVidas[i] != null)
			{
				iconosVidas[i].gameObject.SetActive(i < vidas);
			}
		}
	}

	private void MostrarGameOver()
	{
		gameOver = true;
		if (_controller != null)
		{
			_controller.DetenerTrasRespawn();
		}
		if (panelGameOver != null)
		{
			panelGameOver.SetActive(value: true);
		}
		if (textoGameOver != null)
		{
			textoGameOver.SetActive(value: true);
		}
		if (botonReintentar != null)
		{
			botonReintentar.SetActive(value: true);
		}
		if (clipGameOver != null && audioSource != null)
		{
			audioSource.PlayOneShot(clipGameOver, 1f);
		}
		Debug.Log("Game Over");
	}

	public void Respawn()
	{
		if (!gameOver)
		{
			transform.position = posicionCheckpoint;
			if (_body != null)
			{
				_body.linearVelocity = Vector2.zero;
			}
			if (_controller != null)
			{
				_controller.DetenerTrasRespawn();
			}
			Debug.Log("Astronauta reapareció en el último checkpoint.");
		}
	}

	public void ReiniciarNivel()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}

	private void Update()
	{
		if (!gameOver && transform.position.y < -12f)
		{
			PerderVida();
		}
		if (!gameOver && Input.GetKeyDown(KeyCode.H))
		{
			Respawn();
		}
		else if (gameOver && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.R)))
		{
			ReiniciarNivel();
		}
	}

	private AudioClip GenerarClipDano()
	{
		int num = 44100;
		float num2 = 0.35f;
		int num3 = (int)((float)num * num2);
		float[] array = new float[num3];
		for (int i = 0; i < num3; i++)
		{
			float num4 = (float)i / (float)num;
			float num5 = 1f - num4 / num2;
			float num6 = Mathf.Lerp(170f, 40f, num4 / num2);
			float num7 = (UnityEngine.Random.value * 2f - 1f) * 0.4f * num5;
			array[i] = (Mathf.Sin(MathF.PI * 2f * num6 * num4) * 0.7f + num7) * num5;
		}
		AudioClip audioClip = AudioClip.Create("SFX_Dano", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}

	private AudioClip GenerarClipGameOver()
	{
		int num = 44100;
		float num2 = 1.3f;
		int num3 = (int)((float)num * num2);
		float[] array = new float[num3];
		float[] array2 = new float[4] { 440f, 370f, 311f, 220f };
		float num4 = 0.3f;
		for (int i = 0; i < num3; i++)
		{
			float num5 = (float)i / (float)num;
			int num6 = Mathf.Clamp((int)(num5 / num4), 0, array2.Length - 1);
			float num7 = Mathf.Clamp01(1f - (num5 - (float)num6 * num4) / num4);
			array[i] = Mathf.Sin(MathF.PI * 2f * array2[num6] * num5) * num7 * 0.7f;
		}
		AudioClip audioClip = AudioClip.Create("SFX_GameOver", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}
}
