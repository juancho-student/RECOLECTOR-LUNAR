using System;
using UnityEngine;

public class Muestra : MonoBehaviour
{
	[SerializeField]
	private GameManager _gameManager;

	private bool _recogida;

	private Vector3 posicionInicial;

	private float desfaseAleatorio;

	private bool _registrada;

	public bool Recogida => _recogida;

	public GameManager Manager => _gameManager;

	public static event Action<Muestra> Registrada;

	public static event Action<Muestra> Retirada;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetEvents()
	{
		Registrada = null;
		Retirada = null;
	}

	private void OnEnable()
	{
		if (!_recogida)
		{
			_registrada = true;
			Registrada?.Invoke(this);
		}
	}

	private void OnDisable()
	{
		if (_registrada)
		{
			_registrada = false;
			Retirada?.Invoke(this);
		}
	}

	private void Start()
	{
		posicionInicial = transform.position;
		desfaseAleatorio = UnityEngine.Random.Range(0f, 6.28f);
	}

	private void Update()
	{
		float num = Mathf.Sin(Time.time * 2.5f + desfaseAleatorio) * 0.12f;
		transform.position = new Vector3(posicionInicial.x, posicionInicial.y + num, posicionInicial.z);
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (_recogida || !other.CompareTag("Player"))
		{
			return;
		}
		PlayerHealth component = other.GetComponent<PlayerHealth>();
		if (!(component == null) && !component.GameOver && !(_gameManager == null) && !_gameManager.NivelFinalizado)
		{
			_recogida = true;
			_registrada = false;
			Retirada?.Invoke(this);
			PlayerController component2 = other.GetComponent<PlayerController>();
			if (component2 != null)
			{
				component2.TriggerPickupAnimation();
			}
			LunarFeedback component3 = other.GetComponent<LunarFeedback>();
			if (component3 != null)
			{
				component3.PlayPickup(transform.position);
			}
			_gameManager.RecogerMuestra();
			Debug.Log("¡Muestra recogida!");
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
