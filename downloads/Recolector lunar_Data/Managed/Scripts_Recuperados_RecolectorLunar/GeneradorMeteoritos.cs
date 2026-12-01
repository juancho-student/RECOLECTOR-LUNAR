using UnityEngine;

public class GeneradorMeteoritos : MonoBehaviour
{
	[Header("Configuracion")]
	public GameObject prefabMeteorito;

	public Camera camaraPrincipal;

	[Header("Tiempo entre meteoritos")]
	public float tiempoMinimo = 1.5f;

	public float tiempoMaximo = 3.5f;

	[Header("Altura sobre la camara")]
	public float alturaSobreCamara = 3f;

	[Header("Sistema de Oleadas (Opcional)")]
	public bool usarOleadas;

	public float duracionOleada = 4f;

	public float pausaEntreOleadas = 7f;

	public float avisoPrevioTiempo = 2f;

	public string mensajeAviso = "¡ALERTA: METEORITOS EN APROXIMACIÓN!";

	[Header("Restricción de Zona Horizontal (Opcional)")]
	public bool limitarAZonaX;

	public float zonaMinX;

	public float zonaMaxX = 100f;

	private float temporizador;

	private float temporizadorOleada;

	private bool enOleada;

	private bool avisoDado;

	private GameManager gameManager;

	private void Start()
	{
		if (camaraPrincipal == null)
		{
			camaraPrincipal = Camera.main;
		}
		gameManager = Object.FindAnyObjectByType<GameManager>();
		if (usarOleadas)
		{
			temporizadorOleada = pausaEntreOleadas;
			enOleada = false;
			avisoDado = false;
		}
		ProgramarSiguienteMeteorito();
	}

	private void Update()
	{
		if (usarOleadas)
		{
			ActualizarOleadas();
			return;
		}
		temporizador -= Time.deltaTime;
		if (temporizador <= 0f)
		{
			CrearMeteorito();
			ProgramarSiguienteMeteorito();
		}
	}

	private void ActualizarOleadas()
	{
		if (limitarAZonaX && camaraPrincipal != null)
		{
			float x = camaraPrincipal.transform.position.x;
			if (x < zonaMinX - 8f || x > zonaMaxX + 8f)
			{
				return;
			}
		}
		temporizadorOleada -= Time.deltaTime;
		if (!enOleada)
		{
			if (!avisoDado && temporizadorOleada <= avisoPrevioTiempo)
			{
				avisoDado = true;
				if (gameManager != null && !string.IsNullOrEmpty(mensajeAviso))
				{
					gameManager.MostrarAviso(mensajeAviso);
				}
			}
			if (temporizadorOleada <= 0f)
			{
				enOleada = true;
				temporizadorOleada = duracionOleada;
				ProgramarSiguienteMeteorito();
			}
		}
		else
		{
			temporizador -= Time.deltaTime;
			if (temporizador <= 0f)
			{
				CrearMeteorito();
				ProgramarSiguienteMeteorito();
			}
			if (temporizadorOleada <= 0f)
			{
				enOleada = false;
				avisoDado = false;
				temporizadorOleada = pausaEntreOleadas;
			}
		}
	}

	private void CrearMeteorito()
	{
		if (prefabMeteorito == null || camaraPrincipal == null)
		{
			Debug.LogWarning("Asigna el prefab del meteorito y verifica que la camara principal tenga el tag MainCamera.");
			return;
		}
		float orthographicSize = camaraPrincipal.orthographicSize;
		float num = orthographicSize * camaraPrincipal.aspect;
		float num2 = camaraPrincipal.transform.position.x - num;
		float num3 = camaraPrincipal.transform.position.x + num;
		if (limitarAZonaX)
		{
			num2 = Mathf.Max(num2, zonaMinX);
			num3 = Mathf.Min(num3, zonaMaxX);
			if (num2 >= num3)
			{
				return;
			}
		}
		float x = Random.Range(num2, num3);
		float y = camaraPrincipal.transform.position.y + orthographicSize + alturaSobreCamara;
		Object.Instantiate(position: new Vector3(x, y, 0f), original: prefabMeteorito, rotation: Quaternion.identity);
	}

	private void ProgramarSiguienteMeteorito()
	{
		temporizador = Random.Range(tiempoMinimo, tiempoMaximo);
	}
}
