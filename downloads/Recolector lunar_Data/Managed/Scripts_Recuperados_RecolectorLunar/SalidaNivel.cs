using UnityEngine;

public class SalidaNivel : MonoBehaviour
{
	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.CompareTag("Player"))
		{
			GameManager gameManager = Object.FindAnyObjectByType<GameManager>();
			if (gameManager != null)
			{
				gameManager.IntentarSalirDelNivel();
			}
			else
			{
				Debug.LogWarning("No se encontró GameManager.");
			}
		}
	}
}
