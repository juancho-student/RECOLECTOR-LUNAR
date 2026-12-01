using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PropulsorHUD : MonoBehaviour
{
	[Header("Referencias")]
	[SerializeField]
	private PlayerController _player;

	[SerializeField]
	private Image _fill;

	[SerializeField]
	private TMP_Text _status;

	[Header("Colores")]
	[SerializeField]
	private Color _readyColor = new Color(0.22f, 0.85f, 0.78f);

	[SerializeField]
	private Color _chargingColor = new Color(1f, 0.64f, 0.3f);

	private int _previousState = -1;

	private float _previousEnergy = -1f;

	private void LateUpdate()
	{
		if (!(_player == null) && !(_fill == null) && !(_status == null))
		{
			float energiaNormalizada = _player.EnergiaNormalizada;
			if (!Mathf.Approximately(energiaNormalizada, _previousEnergy))
			{
				_fill.fillAmount = energiaNormalizada;
				_previousEnergy = energiaNormalizada;
			}
			int num = (_player.PropulsorBloqueado ? 2 : (_player.PropulsorActivo ? 1 : ((energiaNormalizada < 0.999f) ? 3 : 0)));
			if (num != _previousState)
			{
				_previousState = num;
				_fill.color = ((num == 2 || num == 3) ? _chargingColor : _readyColor);
				_status.text = num switch
				{
					3 => "RECARGANDO", 
					1 => "EN USO", 
					2 => "RECARGANDO · BLOQUEADO", 
					_ => "LISTO", 
				};
			}
		}
	}

	private void OnEnable()
	{
		_previousState = -1;
		_previousEnergy = -1f;
	}
}
