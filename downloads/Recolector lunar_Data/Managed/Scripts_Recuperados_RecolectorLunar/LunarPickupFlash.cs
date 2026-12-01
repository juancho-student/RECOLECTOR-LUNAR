using UnityEngine;

public class LunarPickupFlash : MonoBehaviour
{
	[Header("Destello en espacio mundial")]
	[SerializeField]
	private ParticleSystem _flashes;

	[Min(0.02f)]
	[SerializeField]
	private float _duration = 0.32f;

	[Min(0.01f)]
	[SerializeField]
	private float _radius = 0.4f;

	[SerializeField]
	private Color _color = new Color(0.65f, 1f, 0.93f, 0.65f);

	public int Emisiones { get; private set; }

	public void Play(Vector3 position)
	{
		if (!(_flashes == null))
		{
			ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams
			{
				position = position,
				velocity = Vector3.zero,
				startLifetime = Mathf.Max(0.02f, _duration),
				startSize = Mathf.Max(0.01f, _radius) * 2f,
				startColor = _color
			};
			_flashes.Emit(emitParams, 1);
			Emisiones++;
		}
	}
}
