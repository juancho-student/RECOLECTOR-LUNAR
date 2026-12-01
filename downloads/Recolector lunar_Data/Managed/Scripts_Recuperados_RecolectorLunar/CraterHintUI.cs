using TMPro;
using UnityEngine;

public class CraterHintUI : MonoBehaviour
{
	[Header("Referencias")]
	[SerializeField]
	private PlayerController _player;

	[SerializeField]
	private PlayerHealth _health;

	[SerializeField]
	private GameManager _gameManager;

	[SerializeField]
	private Camera _camera;

	[SerializeField]
	private Canvas _canvas;

	[SerializeField]
	private RectTransform _panel;

	[SerializeField]
	private TMP_Text _text;

	[SerializeField]
	private CraterPropulsorHint[] _craters = new CraterPropulsorHint[0];

	[Header("Presentación")]
	[SerializeField]
	private Vector2 _offset = new Vector2(0f, 65f);

	[Min(0f)]
	[SerializeField]
	private float _screenMargin = 20f;

	[Min(0f)]
	[SerializeField]
	private float _hudClearance = 215f;

	[Min(0f)]
	[SerializeField]
	private float _characterClearance = 100f;

	[SerializeField]
	private RectTransform _radar;

	private readonly Vector3[] _radarCorners = new Vector3[4];

	private float _nextBindingRead;

	private string _binding;

	private int _respawnVersion;

	private string _lastBinding;

	private RectTransform _canvasRect;

	public bool IsVisible
	{
		get
		{
			if (_panel != null)
			{
				return _panel.gameObject.activeSelf;
			}
			return false;
		}
	}

	private void Awake()
	{
		if (_canvas != null)
		{
			_canvasRect = _canvas.transform as RectTransform;
		}
		if (_player != null)
		{
			_respawnVersion = _player.VersionRespawn;
		}
	}

	private void LateUpdate()
	{
		if (_player == null || _camera == null || _panel == null || _text == null || _canvasRect == null)
		{
			return;
		}
		CraterPropulsorHint[] craters;
		if (_respawnVersion != _player.VersionRespawn)
		{
			_respawnVersion = _player.VersionRespawn;
			craters = _craters;
			foreach (CraterPropulsorHint craterPropulsorHint in craters)
			{
				if (craterPropulsorHint != null)
				{
					craterPropulsorHint.ResetVisit();
				}
			}
			_panel.gameObject.SetActive(value: false);
			return;
		}
		if (!_player.isActiveAndEnabled || (_health != null && _health.GameOver) || (_gameManager != null && (_gameManager.NivelFinalizado || (_gameManager.panelAviso != null && _gameManager.panelAviso.activeSelf))))
		{
			_panel.gameObject.SetActive(value: false);
			return;
		}
		float num = float.PositiveInfinity;
		Vector3 position = Vector3.zero;
		bool flag = false;
		craters = _craters;
		foreach (CraterPropulsorHint craterPropulsorHint2 in craters)
		{
			if (!(craterPropulsorHint2 == null) && craterPropulsorHint2.Evaluate(_player.transform.position, out var anchor, out var distance) && distance < num)
			{
				num = distance;
				position = anchor;
				flag = true;
			}
		}
		if (!flag)
		{
			_panel.gameObject.SetActive(value: false);
			return;
		}
		if (Time.unscaledTime >= _nextBindingRead || _binding == null)
		{
			_binding = _player.ControlPropulsor;
			_nextBindingRead = Time.unscaledTime + 0.5f;
		}
		string binding = _binding;
		if (string.IsNullOrEmpty(binding))
		{
			_panel.gameObject.SetActive(value: false);
			return;
		}
		Vector3 vector = _camera.WorldToScreenPoint(position);
		if (vector.z <= 0f)
		{
			_panel.gameObject.SetActive(value: false);
			return;
		}
		Camera cam = ((_canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : _canvas.worldCamera);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRect, vector, cam, out var localPoint);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRect, _camera.WorldToScreenPoint(_player.transform.position), cam, out var localPoint2);
		Vector2 vector2 = _panel.rect.size * 0.5f;
		localPoint += _offset;
		if (Mathf.Abs(localPoint.x - localPoint2.x) < vector2.x + _characterClearance)
		{
			localPoint.y = Mathf.Max(localPoint.y, localPoint2.y + vector2.y + _characterClearance);
		}
		Rect rect = _canvasRect.rect;
		float num2 = rect.xMin + vector2.x + _screenMargin;
		float num3 = rect.xMax - vector2.x - _screenMargin;
		float num4 = rect.yMin + vector2.y + _screenMargin;
		float num5 = rect.yMax - vector2.y - _hudClearance;
		if (num3 < num2 || num5 < num4)
		{
			_panel.gameObject.SetActive(value: false);
			return;
		}
		localPoint.x = Mathf.Clamp(localPoint.x, num2, num3);
		localPoint.y = Mathf.Clamp(localPoint.y, num4, num5);
		if (Mathf.Abs(localPoint.x - localPoint2.x) < vector2.x + 45f && Mathf.Abs(localPoint.y - localPoint2.y) < vector2.y + 65f)
		{
			_panel.gameObject.SetActive(value: false);
			return;
		}
		if (_radar != null && _radar.gameObject.activeInHierarchy)
		{
			_radar.GetWorldCorners(_radarCorners);
			Vector2 vector3 = _canvasRect.InverseTransformPoint(_radarCorners[0]);
			Vector2 vector4 = _canvasRect.InverseTransformPoint(_radarCorners[2]);
			if (localPoint.x + vector2.x > vector3.x && localPoint.x - vector2.x < vector4.x && localPoint.y + vector2.y > vector3.y && localPoint.y - vector2.y < vector4.y)
			{
				localPoint.x = vector3.x - vector2.x - _screenMargin;
				if (localPoint.x < num2)
				{
					_panel.gameObject.SetActive(value: false);
					return;
				}
			}
		}
		_panel.anchoredPosition = localPoint;
		if (_lastBinding != binding)
		{
			_lastBinding = binding;
			_text.text = "Presiona " + binding + " para usar el propulsor";
		}
		_panel.gameObject.SetActive(value: true);
	}

	private void OnDisable()
	{
		if (_panel != null)
		{
			_panel.gameObject.SetActive(value: false);
		}
	}
}
