using UnityEngine;

public class LunarFeedback : MonoBehaviour
{
	[Header("Referencias visuales existentes")]
	[SerializeField]
	private SpriteRenderer[] _renderers = new SpriteRenderer[0];

	[SerializeField]
	private ParticleSystem _pickupParticles;

	[SerializeField]
	private LunarPickupFlash _pickupFlash;

	[Header("Feedback moderado")]
	[Min(0.05f)]
	[SerializeField]
	private float _flashDuration = 0.45f;

	[Range(0f, 1f)]
	[SerializeField]
	private float _flashStrength = 0.55f;

	[SerializeField]
	private Color _damageColor = new Color(1f, 0.35f, 0.3f, 1f);

	[Range(1f, 20f)]
	[SerializeField]
	private int _pickupCount = 8;

	private Color[] _baseColors;

	private float _flashRemaining;

	private void Awake()
	{
		_baseColors = new Color[_renderers.Length];
		for (int i = 0; i < _renderers.Length; i++)
		{
			if (_renderers[i] != null)
			{
				_baseColors[i] = _renderers[i].color;
			}
		}
	}

	public void PlayPickup(Vector3 position)
	{
		if (_pickupFlash != null)
		{
			_pickupFlash.Play(position);
		}
		if (!(_pickupParticles == null))
		{
			ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams
			{
				position = position
			};
			_pickupParticles.Emit(emitParams, _pickupCount);
		}
	}

	public void PlayDamage()
	{
		_flashRemaining = _flashDuration;
	}

	private void LateUpdate()
	{
		if (_flashRemaining <= 0f)
		{
			return;
		}
		_flashRemaining = Mathf.Max(0f, _flashRemaining - Time.deltaTime);
		float t = _flashStrength * _flashRemaining / Mathf.Max(0.05f, _flashDuration);
		for (int i = 0; i < _renderers.Length; i++)
		{
			if (!(_renderers[i] == null))
			{
				Color color = Color.Lerp(_baseColors[i], _damageColor, t);
				color.a = _baseColors[i].a;
				_renderers[i].color = color;
			}
		}
	}

	private void OnDisable()
	{
		_flashRemaining = 0f;
		if (_baseColors == null)
		{
			return;
		}
		for (int i = 0; i < _renderers.Length; i++)
		{
			if (_renderers[i] != null)
			{
				_renderers[i].color = _baseColors[i];
			}
		}
	}
}
