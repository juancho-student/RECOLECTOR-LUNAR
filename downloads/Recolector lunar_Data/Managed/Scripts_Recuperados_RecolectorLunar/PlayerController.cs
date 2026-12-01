using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
	[Header("Movimiento")]
	public float velocidad = 5f;

	public float fuerzaSalto = 8f;

	[Header("Mochila propulsora")]
	public float fuerzaPropulsor = 12f;

	public float duracionPropulsor = 2f;

	public float tiempoRecarga = 3f;

	[Header("Efectos visuales")]
	public Transform visualTransform;

	public Animator animator;

	public GameObject llamaPropulsor;

	public SpriteRenderer llamaSR;

	public Transform sombraTransform;

	public SpriteRenderer sombraSR;

	public ParticleSystem particulasPropulsor;

	public Sprite[] spritesLlama;

	[Header("Audio")]
	public AudioSource audioSource;

	public AudioClip clipSalto;

	public AudioClip clipPropulsor;

	[Header("Energía y control del propulsor")]
	[Tooltip("Mantener pulsado. Conserva F como control predeterminado, sin interacción Hold retardada.")]
	[SerializeField]
	private InputAction _accionPropulsor = new InputAction("Propulsor", InputActionType.Button, "<Keyboard>/f");

	[Min(0f)]
	[SerializeField]
	private float _retardoRecarga = 0.35f;

	[SerializeField]
	private AudioSource _audioPropulsor;

	[SerializeField]
	private AudioSource _audioEncendido;

	[SerializeField]
	private LunarSoundVariation _variacionEncendido = new LunarSoundVariation();

	[SerializeField]
	private AudioClip _clipEncendido;

	[Range(0f, 1f)]
	[SerializeField]
	private float _volumenPropulsor = 0.75f;

	private bool _propulsorPulsado;

	private bool _bloqueadoPorEnergia;

	private bool _requiereSoltar;

	private PlayerHealth _salud;

	private Rigidbody2D rb;

	private bool estaEnElSuelo;

	private bool estabaEnElSuelo;

	private float tiempoUsoPropulsor;

	private float tiempoRecargaRestante;

	private bool propulsorActivo;

	private float targetFacing = 1f;

	private float lastFacing = 1f;

	private Vector3 baseVisualScale = Vector3.one;

	public float EnergiaNormalizada => Mathf.Clamp01(1f - tiempoUsoPropulsor / Mathf.Max(0.01f, duracionPropulsor));

	public bool PropulsorActivo => propulsorActivo;

	public bool PropulsorBloqueado => _bloqueadoPorEnergia;

	public string ControlPropulsor
	{
		get
		{
			if (_accionPropulsor == null || _accionPropulsor.bindings.Count <= 0)
			{
				return string.Empty;
			}
			return _accionPropulsor.GetBindingDisplayString(0);
		}
	}

	public int VersionRespawn { get; private set; }

	private void OnValidate()
	{
		duracionPropulsor = Mathf.Max(0.01f, duracionPropulsor);
		tiempoRecarga = Mathf.Max(0.01f, tiempoRecarga);
		_retardoRecarga = Mathf.Max(0f, _retardoRecarga);
	}

	private void Awake()
	{
		rb = GetComponent<Rigidbody2D>();
		if (visualTransform == null)
		{
			Transform transform = base.transform.Find("VisualModel");
			visualTransform = ((transform != null) ? transform : base.transform);
		}
		if (animator == null && visualTransform != null)
		{
			animator = visualTransform.GetComponent<Animator>();
			if (animator == null)
			{
				animator = GetComponentInChildren<Animator>();
			}
		}
		baseVisualScale = ((visualTransform != null) ? visualTransform.localScale : Vector3.one);
		if (audioSource == null)
		{
			audioSource = GetComponent<AudioSource>();
			if (audioSource == null)
			{
				audioSource = gameObject.AddComponent<AudioSource>();
			}
		}
		audioSource.playOnAwake = false;
		clipSalto = Resources.Load<AudioClip>("Audio/Jump") ?? clipSalto;
		if (clipSalto == null)
		{
			clipSalto = GenerarClipSalto();
		}
		clipPropulsor = Resources.Load<AudioClip>("Audio/Propulsor") ?? clipPropulsor;
		if (clipPropulsor == null)
		{
			clipPropulsor = GenerarClipPropulsor();
		}
		_salud = GetComponent<PlayerHealth>();
		if (_audioPropulsor == null)
		{
			_audioPropulsor = gameObject.AddComponent<AudioSource>();
		}
		if (_audioEncendido == null)
		{
			_audioEncendido = gameObject.AddComponent<AudioSource>();
		}
		_audioPropulsor.playOnAwake = false;
		_audioEncendido.playOnAwake = false;
	}

	private void OnEnable()
	{
		_accionPropulsor.performed += PulsarPropulsor;
		_accionPropulsor.canceled += SoltarPropulsor;
		_accionPropulsor.Enable();
	}

	private void OnDisable()
	{
		_accionPropulsor.performed -= PulsarPropulsor;
		_accionPropulsor.canceled -= SoltarPropulsor;
		_accionPropulsor.Disable();
		_propulsorPulsado = false;
		DesactivarPropulsor();
	}

	private void OnDestroy()
	{
		_accionPropulsor.Dispose();
	}

	private void PulsarPropulsor(InputAction.CallbackContext context)
	{
		_propulsorPulsado = true;
	}

	private void SoltarPropulsor(InputAction.CallbackContext context)
	{
		_propulsorPulsado = false;
		_requiereSoltar = false;
	}

	public void DetenerTrasRespawn()
	{
		VersionRespawn++;
		DesactivarPropulsor();
		_requiereSoltar = _propulsorPulsado;
		estaEnElSuelo = false;
		estabaEnElSuelo = false;
		if (rb != null)
		{
			rb.linearVelocity = Vector2.zero;
		}
	}

	private void Start()
	{
		if (llamaPropulsor != null)
		{
			llamaPropulsor.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (_salud != null && _salud.GameOver)
		{
			DesactivarPropulsor();
			rb.linearVelocity = Vector2.zero;
			return;
		}
		float axisRaw = Input.GetAxisRaw("Horizontal");
		rb.linearVelocity = new Vector2(axisRaw * velocidad, rb.linearVelocity.y);
		if (axisRaw > 0.05f)
		{
			if (lastFacing < 0f && estaEnElSuelo && animator != null)
			{
				animator.SetTrigger("Turn");
			}
			targetFacing = 1f;
			lastFacing = 1f;
		}
		else if (axisRaw < -0.05f)
		{
			if (lastFacing > 0f && estaEnElSuelo && animator != null)
			{
				animator.SetTrigger("Turn");
			}
			targetFacing = -1f;
			lastFacing = -1f;
		}
		if (visualTransform != null)
		{
			visualTransform.localRotation = Quaternion.identity;
			visualTransform.localScale = new Vector3((0f - targetFacing) * Mathf.Abs(baseVisualScale.x), baseVisualScale.y, baseVisualScale.z);
		}
		if (Input.GetKeyDown(KeyCode.Space) && estaEnElSuelo)
		{
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
			estaEnElSuelo = false;
			if (clipSalto != null && audioSource != null)
			{
				audioSource.pitch = UnityEngine.Random.Range(0.96f, 1.05f);
				audioSource.PlayOneShot(clipSalto, 0.75f);
			}
		}
		if (_propulsorPulsado && !_requiereSoltar && !_bloqueadoPorEnergia && tiempoUsoPropulsor < Mathf.Max(0.01f, duracionPropulsor) && (_salud == null || _salud.vidas > 0) && Time.deltaTime > 0f)
		{
			ActivarPropulsor();
			tiempoRecargaRestante = _retardoRecarga;
			tiempoUsoPropulsor = Mathf.Min(duracionPropulsor, tiempoUsoPropulsor + Time.deltaTime);
			if (tiempoUsoPropulsor >= duracionPropulsor)
			{
				_bloqueadoPorEnergia = true;
				_requiereSoltar = true;
				DesactivarPropulsor();
			}
		}
		else
		{
			DesactivarPropulsor();
			if (tiempoRecargaRestante > 0f)
			{
				tiempoRecargaRestante -= Time.deltaTime;
			}
			else
			{
				tiempoUsoPropulsor = Mathf.Max(0f, tiempoUsoPropulsor - Time.deltaTime * Mathf.Max(0.01f, duracionPropulsor) / Mathf.Max(0.01f, tiempoRecarga));
			}
			if (tiempoUsoPropulsor <= 0f)
			{
				_bloqueadoPorEnergia = false;
			}
		}
		if (animator != null)
		{
			animator.SetFloat("Speed", Mathf.Abs(axisRaw));
			animator.SetBool("IsGrounded", estaEnElSuelo);
			animator.SetFloat("VerticalVelocity", rb.linearVelocity.y);
			animator.SetBool("IsJetpack", propulsorActivo);
		}
		if (llamaPropulsor != null && llamaPropulsor.activeSelf)
		{
			float x = UnityEngine.Random.Range(0.88f, 1.15f);
			float y = UnityEngine.Random.Range(0.92f, 1.25f);
			llamaPropulsor.transform.localScale = new Vector3(x, y, 1f);
			if (llamaSR != null)
			{
				if (spritesLlama != null && spritesLlama.Length != 0)
				{
					int num = (int)(Time.time * 14f) % spritesLlama.Length;
					llamaSR.sprite = spritesLlama[num];
				}
				llamaSR.color = new Color(1f, 1f, 1f, UnityEngine.Random.Range(0.9f, 1f));
			}
		}
		ActualizarSombraLunar();
		estabaEnElSuelo = estaEnElSuelo;
	}

	public void TriggerPickupAnimation()
	{
		if (animator != null)
		{
			animator.SetTrigger("Pickup");
		}
	}

	private void ActualizarSombraLunar()
	{
		if (!(sombraTransform == null) && !(sombraSR == null))
		{
			RaycastHit2D raycastHit2D = Physics2D.Raycast(transform.position, Vector2.down, 4.5f, LayerMask.GetMask("Default"));
			if (raycastHit2D.collider != null && raycastHit2D.collider.CompareTag("Ground"))
			{
				sombraTransform.gameObject.SetActive(value: true);
				float distance = raycastHit2D.distance;
				sombraTransform.position = new Vector3(transform.position.x, raycastHit2D.point.y + 0.005f, 0f);
				float t = Mathf.Clamp01(1f - distance / 3f);
				sombraTransform.localScale = new Vector3(Mathf.Lerp(0.18f, 0.5f, t), Mathf.Lerp(0.05f, 0.15f, t), 1f);
				sombraSR.color = new Color(0.04f, 0.06f, 0.1f, Mathf.Lerp(0.02f, 0.35f, t));
			}
			else
			{
				sombraTransform.gameObject.SetActive(value: false);
			}
		}
	}

	private void ActivarPropulsor()
	{
		if (!propulsorActivo)
		{
			if (_audioPropulsor != null && clipPropulsor != null)
			{
				_audioPropulsor.clip = clipPropulsor;
				_audioPropulsor.loop = true;
				_audioPropulsor.volume = _volumenPropulsor;
				_audioPropulsor.pitch = UnityEngine.Random.Range(0.96f, 1.04f);
				_audioPropulsor.Play();
			}
			if (particulasPropulsor != null)
			{
				particulasPropulsor.Emit(5);
			}
		}
		propulsorActivo = true;
		estaEnElSuelo = false;
		rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaPropulsor);
		if (llamaPropulsor != null)
		{
			llamaPropulsor.SetActive(value: true);
		}
		if (particulasPropulsor != null && !particulasPropulsor.isPlaying)
		{
			particulasPropulsor.Play();
		}
	}

	private void DesactivarPropulsor()
	{
		if (propulsorActivo)
		{
			propulsorActivo = false;
			if (_audioPropulsor != null)
			{
				_audioPropulsor.Stop();
			}
		}
		if (llamaPropulsor != null)
		{
			llamaPropulsor.SetActive(value: false);
		}
		if (particulasPropulsor != null && particulasPropulsor.isPlaying)
		{
			particulasPropulsor.Stop();
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (!collision.gameObject.CompareTag("Ground"))
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < collision.contactCount; i++)
		{
			if (collision.GetContact(i).normal.y > 0.5f)
			{
				flag = true;
				break;
			}
		}
		if (flag && rb.linearVelocity.y <= 0.2f)
		{
			estaEnElSuelo = true;
			if (!estabaEnElSuelo && animator != null)
			{
				animator.SetTrigger("Land");
			}
		}
	}

	private void OnCollisionStay2D(Collision2D collision)
	{
		if (!collision.gameObject.CompareTag("Ground") || !(rb.linearVelocity.y <= 0.2f))
		{
			return;
		}
		for (int i = 0; i < collision.contactCount; i++)
		{
			if (collision.GetContact(i).normal.y > 0.5f)
			{
				estaEnElSuelo = true;
				break;
			}
		}
	}

	private void OnCollisionExit2D(Collision2D collision)
	{
		if (collision.gameObject.CompareTag("Ground"))
		{
			estaEnElSuelo = false;
		}
	}

	private AudioClip GenerarClipSalto()
	{
		int num = 44100;
		float num2 = 0.2f;
		int num3 = (int)((float)num * num2);
		float[] array = new float[num3];
		for (int i = 0; i < num3; i++)
		{
			float num4 = (float)i / (float)num;
			float num5 = Mathf.Lerp(220f, 540f, num4 / num2);
			float num6 = Mathf.Pow(1f - num4 / num2, 1.5f);
			array[i] = (Mathf.Sin(MathF.PI * 2f * num5 * num4) + Mathf.Sin(MathF.PI * 4f * num5 * num4) * 0.3f) * num6 * 0.6f;
		}
		AudioClip audioClip = AudioClip.Create("SFX_Salto", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}

	private AudioClip GenerarClipPropulsor()
	{
		int num = 44100;
		float num2 = 0.5f;
		int num3 = (int)((float)num * num2);
		float[] array = new float[num3];
		for (int i = 0; i < num3; i++)
		{
			float num4 = (float)i / (float)num;
			float num5 = (UnityEngine.Random.value * 2f - 1f) * 0.5f;
			float num6 = Mathf.Sin(MathF.PI * 180f * num4) * 0.4f;
			array[i] = (num5 + num6) * 0.5f;
		}
		AudioClip audioClip = AudioClip.Create("SFX_Propulsor", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}
}
