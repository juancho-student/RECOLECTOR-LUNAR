using System;
using UnityEngine;

public class MeteoriteDamage : MonoBehaviour
{
	[Header("Audio")]
	public AudioClip clipImpactoSuelo;

	private bool destruido;

	private void Awake()
	{
		clipImpactoSuelo = Resources.Load<AudioClip>("Audio/Meteorite") ?? clipImpactoSuelo;
		if (clipImpactoSuelo == null)
		{
			clipImpactoSuelo = GenerarClipImpactoSuelo();
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		ProcesarImpacto(collision.gameObject);
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		ProcesarImpacto(other.gameObject);
	}

	public void ProcesarImpacto(GameObject objetivo)
	{
		if (destruido || objetivo == null)
		{
			return;
		}
		bool num = objetivo.CompareTag("Player") || objetivo.GetComponentInParent<PlayerHealth>() != null;
		bool flag = objetivo.CompareTag("Ground") || objetivo.name.ToLower().Contains("ground") || objetivo.name.ToLower().Contains("suelo");
		if (num)
		{
			PlayerHealth playerHealth = objetivo.GetComponent<PlayerHealth>();
			if (playerHealth == null)
			{
				playerHealth = objetivo.GetComponentInParent<PlayerHealth>();
			}
			if (playerHealth != null)
			{
				playerHealth.PerderVida();
			}
			DestruirMeteorito(reproducirSonido: false);
		}
		else if (flag)
		{
			DestruirMeteorito(reproducirSonido: true);
		}
	}

	private void DestruirMeteorito(bool reproducirSonido)
	{
		destruido = true;
		if (reproducirSonido && clipImpactoSuelo != null)
		{
			AudioSource.PlayClipAtPoint(clipImpactoSuelo, transform.position, 0.7f);
		}
		UnityEngine.Object.Destroy(gameObject);
	}

	private void Update()
	{
		if (transform.position.y < -15f)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private AudioClip GenerarClipImpactoSuelo()
	{
		int num = 44100;
		float num2 = 0.22f;
		int num3 = (int)((float)num * num2);
		float[] array = new float[num3];
		for (int i = 0; i < num3; i++)
		{
			float num4 = (float)i / (float)num;
			float num5 = Mathf.Clamp01(1f - num4 / num2);
			float num6 = (UnityEngine.Random.value * 2f - 1f) * 0.5f;
			float num7 = Mathf.Lerp(110f, 40f, num4 / num2);
			array[i] = (Mathf.Sin(MathF.PI * 2f * num7 * num4) * 0.6f + num6 * 0.4f) * num5 * num5;
		}
		AudioClip audioClip = AudioClip.Create("SFX_Meteorito_Impacto", num3, 1, num, stream: false);
		audioClip.SetData(array, 0);
		return audioClip;
	}
}
