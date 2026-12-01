using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RadarMuestras : MonoBehaviour
{
	private sealed class Indicator
	{
		public RectTransform Rect;

		public Image Icon;

		public GameObject Arrow;
	}

	[Header("Referencias")]
	[SerializeField]
	private PlayerController _player;

	[SerializeField]
	private PlayerHealth _health;

	[SerializeField]
	private GameManager _manager;

	[SerializeField]
	private RectTransform _area;

	[SerializeField]
	private GameObject _markerTemplate;

	[SerializeField]
	private TMP_Text _status;

	[SerializeField]
	private CanvasGroup _visibility;

	[SerializeField]
	private Muestra[] _muestras = new Muestra[0];

	[Header("Radar relativo: X derecha, Y arriba")]
	[Min(0.1f)]
	[SerializeField]
	private float _range = 30f;

	[Min(1f)]
	[SerializeField]
	private float _updatesPerSecond = 12f;

	[Min(0f)]
	[SerializeField]
	private float _edgePadding = 12f;

	[Min(0f)]
	[SerializeField]
	private float _markerSpacing = 15f;

	private readonly List<Vector2> _placed = new List<Vector2>(8);

	[SerializeField]
	private Color _nearColor = new Color(0.2f, 0.95f, 0.85f);

	[SerializeField]
	private Color _farColor = new Color(1f, 0.72f, 0.3f);

	private readonly Dictionary<Muestra, Indicator> _markers = new Dictionary<Muestra, Indicator>();

	private readonly Stack<Indicator> _pool = new Stack<Indicator>();

	private float _nextUpdate;

	private int _lastCount = -1;

	public int MuestrasVisibles => _markers.Count;

	private void OnEnable()
	{
		Muestra.Registrada += Add;
		Muestra.Retirada += Remove;
		foreach (Indicator value in _markers.Values)
		{
			value.Rect.gameObject.SetActive(value: false);
			_pool.Push(value);
		}
		_markers.Clear();
		Muestra[] muestras = _muestras;
		foreach (Muestra sample in muestras)
		{
			Add(sample);
		}
		GameObject[] rootGameObjects = gameObject.scene.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			muestras = rootGameObjects[i].GetComponentsInChildren<Muestra>();
			foreach (Muestra sample2 in muestras)
			{
				Add(sample2);
			}
		}
		_nextUpdate = 0f;
	}

	private void Add(Muestra sample)
	{
		if (!(sample == null) && !sample.Recogida && sample.isActiveAndEnabled && !(sample.Manager != _manager) && !_markers.ContainsKey(sample) && !(_area == null) && !(_markerTemplate == null))
		{
			Indicator indicator;
			if (_pool.Count > 0)
			{
				indicator = _pool.Pop();
			}
			else
			{
				GameObject gameObject = Object.Instantiate(_markerTemplate, _area, worldPositionStays: false);
				indicator = new Indicator
				{
					Rect = (gameObject.transform as RectTransform),
					Icon = gameObject.GetComponent<Image>()
				};
				Transform transform = gameObject.transform.Find("Direccion");
				indicator.Arrow = ((transform == null) ? null : transform.gameObject);
			}
			indicator.Rect.gameObject.SetActive(value: true);
			_markers.Add(sample, indicator);
			_nextUpdate = 0f;
			UpdateStatus();
		}
	}

	private void Remove(Muestra sample)
	{
		if (_markers.TryGetValue(sample, out var value))
		{
			_markers.Remove(sample);
			value.Rect.gameObject.SetActive(value: false);
			_pool.Push(value);
			UpdateStatus();
		}
	}

	private void UpdateStatus()
	{
		if (!(_status == null) && _lastCount != _markers.Count)
		{
			_lastCount = _markers.Count;
			_status.text = ((_lastCount == 0) ? "Sin muestras pendientes" : ("Pendientes: " + _lastCount));
		}
	}

	private void LateUpdate()
	{
		if (_player == null || _area == null)
		{
			return;
		}
		bool flag = _player.isActiveAndEnabled && (_health == null || !_health.GameOver) && (_manager == null || !_manager.NivelFinalizado);
		if (_visibility != null)
		{
			_visibility.alpha = (flag ? 1f : 0f);
		}
		if (!flag || Time.unscaledTime < _nextUpdate)
		{
			return;
		}
		_nextUpdate = Time.unscaledTime + 1f / Mathf.Max(1f, _updatesPerSecond);
		float num = Mathf.Max(0f, Mathf.Min(_area.rect.width, _area.rect.height) * 0.5f - _edgePadding);
		_placed.Clear();
		foreach (KeyValuePair<Muestra, Indicator> marker in _markers)
		{
			if (marker.Key == null)
			{
				marker.Value.Rect.gameObject.SetActive(value: false);
				continue;
			}
			Vector2 vector = marker.Key.transform.position - _player.transform.position;
			bool flag2 = vector.sqrMagnitude > _range * _range;
			Vector2 vector2 = (flag2 ? (vector.normalized * num) : (vector / Mathf.Max(0.1f, _range) * num));
			if (flag2 && num > 0f)
			{
				float num2 = Mathf.Atan2(vector.y, vector.x);
				float num3 = _markerSpacing / num;
				for (int i = 0; i < 16; i++)
				{
					bool flag3 = false;
					foreach (Vector2 item in _placed)
					{
						if ((item - vector2).sqrMagnitude < _markerSpacing * _markerSpacing)
						{
							flag3 = true;
							break;
						}
					}
					if (!flag3)
					{
						break;
					}
					int num4 = (i / 2 + 1) * ((i % 2 == 0) ? 1 : (-1));
					float f = num2 + (float)num4 * num3;
					vector2 = new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * num;
				}
			}
			_placed.Add(vector2);
			marker.Value.Rect.anchoredPosition = vector2;
			marker.Value.Rect.localRotation = (flag2 ? Quaternion.Euler(0f, 0f, Mathf.Atan2(vector.y, vector.x) * 57.29578f - 90f) : Quaternion.identity);
			if (marker.Value.Icon != null)
			{
				marker.Value.Icon.color = (flag2 ? _farColor : _nearColor);
			}
			if (marker.Value.Arrow != null)
			{
				marker.Value.Arrow.SetActive(flag2);
			}
		}
	}

	private void OnDisable()
	{
		Muestra.Registrada -= Add;
		Muestra.Retirada -= Remove;
	}
}
