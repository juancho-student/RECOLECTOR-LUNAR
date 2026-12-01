using UnityEngine;

[DefaultExecutionOrder(1000)]
public class PlanetParallax : MonoBehaviour
{
	[SerializeField]
	private Transform followCamera;

	[SerializeField]
	private Transform planetVisual;

	[SerializeField]
	private Vector2 followOffset = new Vector2(0f, 7f);

	[SerializeField]
	[Min(0f)]
	private float smoothTime = 0.28f;

	[SerializeField]
	private int earthSortingOrder = -90;

	private Vector3 smoothVelocity;

	private float mapStartX;

	private float mapEndX;

	private float viewHalfWidth;

	private float visualStartZ;

	private void Start()
	{
		ResolveReferences();
		if (followCamera == null || planetVisual == null)
		{
			return;
		}
		CacheMapProgressRange();
		visualStartZ = planetVisual.position.z;
		SpriteRenderer component = planetVisual.GetComponent<SpriteRenderer>();
		if (component != null)
		{
			component.maskInteraction = SpriteMaskInteraction.None;
			component.sortingOrder = earthSortingOrder;
			Shader shader = Resources.Load<Shader>("EarthDiskMask");
			if (shader == null)
			{
				shader = Shader.Find("Sprites/EarthDiskMask");
			}
			if (shader != null)
			{
				component.sharedMaterial = new Material(shader);
			}
		}
		planetVisual.position = GetTargetPosition();
	}

	private void LateUpdate()
	{
		ResolveReferences();
		if (!(followCamera == null) && !(planetVisual == null))
		{
			Vector3 targetPosition = GetTargetPosition();
			planetVisual.position = ((smoothTime <= 0f) ? targetPosition : Vector3.SmoothDamp(planetVisual.position, targetPosition, ref smoothVelocity, smoothTime));
		}
	}

	private void ResolveReferences()
	{
		if (followCamera == null && Camera.main != null)
		{
			followCamera = Camera.main.transform;
		}
		if (!(planetVisual == null))
		{
			return;
		}
		planetVisual = transform.Find("Tierra_Fondo");
		if (!(planetVisual == null))
		{
			return;
		}
		SpriteRenderer[] componentsInChildren = GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
		foreach (SpriteRenderer spriteRenderer in componentsInChildren)
		{
			if (spriteRenderer.name == "Tierra_Fondo")
			{
				planetVisual = spriteRenderer.transform;
				break;
			}
		}
	}

	private void CacheMapProgressRange()
	{
		CameraFollow component = followCamera.GetComponent<CameraFollow>();
		mapStartX = ((component != null && component.player != null) ? component.player.position.x : followCamera.position.x);
		GameObject gameObject = GameObject.FindGameObjectWithTag("Ground");
		Collider2D collider2D = ((gameObject != null) ? gameObject.GetComponent<Collider2D>() : null);
		mapEndX = ((collider2D != null) ? collider2D.bounds.max.x : (mapStartX + 60f));
		if (mapEndX <= mapStartX + 1f)
		{
			mapEndX = mapStartX + 60f;
		}
		Camera component2 = followCamera.GetComponent<Camera>();
		viewHalfWidth = ((component2 != null) ? (component2.orthographicSize * component2.aspect) : 10f);
	}

	private Vector3 GetTargetPosition()
	{
		float t = Mathf.InverseLerp(mapStartX, mapEndX, followCamera.position.x);
		float num = Mathf.Lerp(viewHalfWidth * 0.62f, (0f - viewHalfWidth) * 0.62f, t);
		return new Vector3(followCamera.position.x + followOffset.x + num, followCamera.position.y + followOffset.y, visualStartZ);
	}
}
