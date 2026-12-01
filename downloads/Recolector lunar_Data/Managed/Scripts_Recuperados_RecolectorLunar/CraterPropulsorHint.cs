using UnityEngine;

public class CraterPropulsorHint : MonoBehaviour
{
	[Header("Identificación explícita")]
	[Tooltip("Habilitar solo si este obstáculo requiere propulsor. El tamaño del dibujo no demuestra que sea obligatorio.")]
	[SerializeField]
	private bool _requiresJetpack;

	[Tooltip("Recordatorio útil por altura o exploración, aunque sea posible cruzar sin propulsor.")]
	[SerializeField]
	private bool _usefulReminder;

	[SerializeField]
	private Collider2D _hazard;

	[Header("Zona de aproximación (unidades de mundo)")]
	[Min(0.1f)]
	[SerializeField]
	private float _approachDistance = 5f;

	[Min(0f)]
	[SerializeField]
	private float _exitMargin = 0.6f;

	[SerializeField]
	private Vector2 _verticalRange = new Vector2(-1f, 6f);

	[SerializeField]
	private bool _fromLeft = true;

	[SerializeField]
	private bool _fromRight = true;

	private int _entrySide;

	private int _completedSide;

	public bool RequiresJetpack => _requiresJetpack;

	public Collider2D Hazard => _hazard;

	public void ResetVisit()
	{
		_entrySide = 0;
		_completedSide = 0;
	}

	public bool Evaluate(Vector3 playerPosition, out Vector3 anchor, out float distance)
	{
		anchor = transform.position;
		distance = float.PositiveInfinity;
		if ((!_requiresJetpack && !_usefulReminder) || !isActiveAndEnabled || _hazard == null || !_hazard.enabled)
		{
			return false;
		}
		Bounds bounds = _hazard.bounds;
		float x = playerPosition.x;
		if (_entrySide == -1 && x > bounds.max.x + _exitMargin)
		{
			_completedSide = 1;
			_entrySide = 0;
		}
		else if (_entrySide == 1 && x < bounds.min.x - _exitMargin)
		{
			_completedSide = -1;
			_entrySide = 0;
		}
		if (x < bounds.min.x - _approachDistance - _exitMargin || x > bounds.max.x + _approachDistance + _exitMargin)
		{
			ResetVisit();
			return false;
		}
		if (playerPosition.y < transform.position.y + _verticalRange.x || playerPosition.y > transform.position.y + _verticalRange.y)
		{
			return false;
		}
		if (_completedSide != 0)
		{
			return false;
		}
		if (_entrySide == 0)
		{
			if (x < bounds.min.x && _fromLeft && bounds.min.x - x <= _approachDistance)
			{
				_entrySide = -1;
			}
			else
			{
				if (!(x > bounds.max.x) || !_fromRight || !(x - bounds.max.x <= _approachDistance))
				{
					return false;
				}
				_entrySide = 1;
			}
		}
		anchor = new Vector3((_entrySide == -1) ? bounds.min.x : bounds.max.x, transform.position.y + 2f, transform.position.z);
		distance = Mathf.Abs(x - anchor.x);
		return true;
	}

	private void OnDrawGizmosSelected()
	{
		if (!(_hazard == null))
		{
			Bounds bounds = _hazard.bounds;
			Gizmos.color = (_requiresJetpack ? new Color(0.2f, 0.9f, 0.8f) : Color.yellow);
			float y = Mathf.Max(0.1f, _verticalRange.y - _verticalRange.x);
			float y2 = transform.position.y + (_verticalRange.x + _verticalRange.y) * 0.5f;
			if (_fromLeft)
			{
				Gizmos.DrawWireCube(new Vector3(bounds.min.x - _approachDistance * 0.5f, y2, 0f), new Vector3(_approachDistance, y, 0f));
			}
			if (_fromRight)
			{
				Gizmos.DrawWireCube(new Vector3(bounds.max.x + _approachDistance * 0.5f, y2, 0f), new Vector3(_approachDistance, y, 0f));
			}
		}
	}
}
