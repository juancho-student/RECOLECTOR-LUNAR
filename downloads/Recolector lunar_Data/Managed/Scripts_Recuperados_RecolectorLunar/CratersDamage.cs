using UnityEngine;

public class CratersDamage : MonoBehaviour
{
	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.CompareTag("Player"))
		{
			PlayerHealth component = other.GetComponent<PlayerHealth>();
			if (component != null)
			{
				component.PerderVida();
			}
		}
	}
}
