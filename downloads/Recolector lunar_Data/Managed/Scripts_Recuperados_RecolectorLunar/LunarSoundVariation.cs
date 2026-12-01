using System;
using UnityEngine;

[Serializable]
public class LunarSoundVariation
{
	[Tooltip("Opcional: variantes reales. Sin clips se reutiliza el sonido existente.")]
	[SerializeField]
	private AudioClip[] _clips = new AudioClip[0];

	[SerializeField]
	private Vector2 _pitch = new Vector2(0.95f, 1.05f);

	[SerializeField]
	private Vector2 _volume = new Vector2(0.9f, 1f);

	[Min(0f)]
	[SerializeField]
	private float _minimumInterval = 0.15f;

	private AudioClip _lastClip;

	private float _nextTime;

	public bool Play(AudioSource source, AudioClip fallback, float volume)
	{
		if (source == null || source.isPlaying || Time.unscaledTime < _nextTime)
		{
			return false;
		}
		AudioClip audioClip = fallback;
		if (_clips == null)
		{
			_clips = new AudioClip[0];
		}
		int num = 0;
		for (int i = 0; i < _clips.Length; i++)
		{
			if (_clips[i] != null && _clips[i] != _lastClip)
			{
				num++;
			}
		}
		if (num > 0)
		{
			int num2 = UnityEngine.Random.Range(0, num);
			for (int j = 0; j < _clips.Length; j++)
			{
				if (!(_clips[j] == null) && !(_clips[j] == _lastClip) && num2-- == 0)
				{
					audioClip = _clips[j];
					break;
				}
			}
		}
		else
		{
			for (int k = 0; k < _clips.Length; k++)
			{
				if (_clips[k] != null)
				{
					audioClip = _clips[k];
					break;
				}
			}
		}
		if (audioClip == null)
		{
			return false;
		}
		_lastClip = audioClip;
		_nextTime = Time.unscaledTime + Mathf.Max(0f, _minimumInterval);
		source.pitch = UnityEngine.Random.Range(Mathf.Clamp(Mathf.Min(_pitch.x, _pitch.y), 0.1f, 3f), Mathf.Clamp(Mathf.Max(_pitch.x, _pitch.y), 0.1f, 3f));
		source.PlayOneShot(audioClip, Mathf.Clamp01(volume * UnityEngine.Random.Range(Mathf.Min(_volume.x, _volume.y), Mathf.Max(_volume.x, _volume.y))));
		return true;
	}
}
