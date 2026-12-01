using UnityEngine;

public sealed class LunarScienceRecordPickup : MonoBehaviour
{
	private LunarScienceRecordSpawner _owner;

	private AudioClip _sound;

	private SpriteRenderer _renderer;

	private float _phase;

	private Vector3 _basePosition;

	private bool _collected;

	public void Initialize(LunarScienceRecordSpawner owner, Sprite sprite, AudioClip sound, bool alreadyCollected)
	{
		_owner = owner;
		_sound = sound;
		_collected = alreadyCollected;
		_phase = Random.Range(0f, 6.28f);
		_basePosition = transform.position;
		_renderer = gameObject.AddComponent<SpriteRenderer>();
		_renderer.sprite = sprite;
		_renderer.sortingOrder = 4;
		Shader shader = Resources.Load<Shader>("EarthTransparentChecker");
		if (shader != null)
		{
			_renderer.material = new Material(shader);
		}
		if (alreadyCollected)
		{
			_renderer.color = new Color(0.55f, 1f, 0.72f, 1f);
		}
		Collider2D component = GetComponent<Collider2D>();
		if (component != null)
		{
			component.enabled = !alreadyCollected;
		}
		transform.localScale = Vector3.one * 0.105f;
	}

	private void Update()
	{
		if (!_collected && !(_renderer == null))
		{
			transform.position = _basePosition;
			_renderer.color = Color.Lerp(Color.white, new Color(0.72f, 0.94f, 1f, 1f), (Mathf.Sin(Time.time * 2.6f + _phase) + 1f) * 0.08f);
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (_collected || !other.CompareTag("Player"))
		{
			return;
		}
		PlayerHealth component = other.GetComponent<PlayerHealth>();
		if (!(component == null) && !component.GameOver)
		{
			_collected = true;
			Collider2D component2 = GetComponent<Collider2D>();
			if (component2 != null)
			{
				component2.enabled = false;
			}
			if (_renderer != null)
			{
				_renderer.enabled = false;
			}
			if (_sound != null)
			{
				AudioSource.PlayClipAtPoint(_sound, transform.position, 0.62f);
			}
			if (_owner != null)
			{
				_owner.Collected();
			}
			Object.Destroy(gameObject, 0.12f);
		}
	}
}
