using System;
using UnityEngine;

[DefaultExecutionOrder(900)]
public sealed class LunarWindDust : MonoBehaviour
{
	private Camera levelCamera;

	private SpriteRenderer gustRenderer;

	private Transform gustTransform;

	private float nextGustIn;

	private float gustElapsed;

	private float gustDuration;

	private float gustDirection;

	private float gustStartX;

	private float gustEndX;

	private float gustY;

	private float gustAlpha;

	private bool gustActive;

	private void Start()
	{
		levelCamera = GetComponent<Camera>();
		if (levelCamera == null)
		{
			levelCamera = Camera.main;
		}
		if (levelCamera != null && GetComponent<LunarSpaceStreaks>() == null)
		{
			base.gameObject.AddComponent<LunarSpaceStreaks>();
		}
		if (levelCamera == null)
		{
			enabled = false;
			return;
		}
		Sprite sprite = Resources.Load<Sprite>("LunarWindDustArtCutout");
		if (sprite == null)
		{
			enabled = false;
			return;
		}
		GameObject gameObject = new GameObject("Rafaga_Polvo_Lunar");
		gustTransform = gameObject.transform;
		gustTransform.SetParent(levelCamera.transform, worldPositionStays: false);
		gustRenderer = gameObject.AddComponent<SpriteRenderer>();
		gustRenderer.sprite = sprite;
		gustRenderer.sortingOrder = 8;
		gustRenderer.color = new Color(1f, 0.96f, 0.86f, 0f);
		gustRenderer.enabled = false;
		nextGustIn = UnityEngine.Random.Range(1.5f, 3.5f);
	}

	private void Update()
	{
		if (!gustActive)
		{
			nextGustIn -= Time.deltaTime;
			if (nextGustIn <= 0f)
			{
				StartGust();
			}
			return;
		}
		gustElapsed += Time.deltaTime;
		float num = Mathf.Clamp01(gustElapsed / gustDuration);
		float x = Mathf.Lerp(gustStartX, gustEndX, num);
		gustTransform.localPosition = new Vector3(x, gustY + Mathf.Sin(num * MathF.PI * 2f) * 0.14f, 10f);
		float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.32f, gustElapsed));
		float b = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.9f, gustDuration - gustElapsed));
		gustRenderer.color = new Color(1f, 0.96f, 0.86f, gustAlpha * Mathf.Min(a, b));
		if (gustElapsed >= gustDuration)
		{
			gustRenderer.enabled = false;
			gustActive = false;
			nextGustIn = UnityEngine.Random.Range(1.5f, 3.5f);
		}
	}

	private void StartGust()
	{
		gustActive = true;
		gustElapsed = 0f;
		gustDuration = UnityEngine.Random.Range(2.6f, 4.4f);
		gustDirection = ((UnityEngine.Random.value < 0.5f) ? 1f : (-1f));
		float num = levelCamera.orthographicSize * levelCamera.aspect;
		float num2 = gustRenderer.sprite.bounds.extents.x * UnityEngine.Random.Range(0.7f, 1f);
		float num3 = num + num2;
		gustStartX = (0f - num3) * gustDirection;
		gustEndX = num3 * gustDirection;
		gustY = UnityEngine.Random.Range((0f - levelCamera.orthographicSize) * 0.78f, (0f - levelCamera.orthographicSize) * 0.18f);
		gustAlpha = UnityEngine.Random.Range(0.48f, 0.72f);
		gustTransform.localScale = new Vector3(UnityEngine.Random.Range(0.7f, 1f), UnityEngine.Random.Range(0.17f, 0.25f), 1f);
		gustTransform.localPosition = new Vector3(gustStartX, gustY, 10f);
		gustRenderer.enabled = true;
	}
}
