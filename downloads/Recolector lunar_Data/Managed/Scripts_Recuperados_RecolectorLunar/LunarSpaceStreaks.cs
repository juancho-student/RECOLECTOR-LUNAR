using UnityEngine;

[DefaultExecutionOrder(901)]
public sealed class LunarSpaceStreaks : MonoBehaviour
{
	private sealed class Streak
	{
		public Transform transform;

		public SpriteRenderer renderer;

		public float timer;

		public float elapsed;

		public float duration;

		public float maxAlpha;

		public Vector3 start;

		public Vector3 end;
	}

	private const int StreakCount = 4;

	private readonly Streak[] streaks = new Streak[4];

	private Camera levelCamera;

	private Sprite streakSprite;

	private void Start()
	{
		levelCamera = GetComponent<Camera>();
		if (levelCamera == null)
		{
			levelCamera = Camera.main;
		}
		streakSprite = Resources.Load<Sprite>("LunarSpaceStreak");
		if (levelCamera == null || streakSprite == null)
		{
			enabled = false;
			return;
		}
		for (int i = 0; i < streaks.Length; i++)
		{
			GameObject gameObject = new GameObject("Estela_Espacial_" + (i + 1));
			gameObject.transform.SetParent(levelCamera.transform, worldPositionStays: false);
			Streak streak = new Streak
			{
				transform = gameObject.transform,
				renderer = gameObject.AddComponent<SpriteRenderer>()
			};
			streak.renderer.sprite = streakSprite;
			streak.renderer.sortingOrder = -100;
			streak.renderer.color = Color.white;
			streak.renderer.enabled = false;
			streak.timer = Random.Range((i == 0) ? 0f : 0.2f, (i == 0) ? 0.8f : 1.8f);
			streaks[i] = streak;
		}
	}

	private void Update()
	{
		float orthographicSize = levelCamera.orthographicSize;
		float halfWidth = orthographicSize * levelCamera.aspect;
		Streak[] array = streaks;
		foreach (Streak streak in array)
		{
			if (!streak.renderer.enabled)
			{
				streak.timer -= Time.deltaTime;
				if (streak.timer <= 0f)
				{
					StartStreak(streak, halfWidth, orthographicSize);
				}
				continue;
			}
			streak.elapsed += Time.deltaTime;
			float num = Mathf.Clamp01(streak.elapsed / streak.duration);
			streak.transform.localPosition = Vector3.Lerp(streak.start, streak.end, num);
			float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.16f, num));
			float b = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.72f, 1f, num));
			Color color = streak.renderer.color;
			color.a = streak.maxAlpha * Mathf.Min(a, b);
			streak.renderer.color = color;
			if (num >= 1f)
			{
				streak.renderer.enabled = false;
				streak.timer = Random.Range(0.2f, 0.9f);
			}
		}
	}

	private void StartStreak(Streak item, float halfWidth, float halfHeight)
	{
		item.elapsed = 0f;
		item.duration = Random.Range(3.5f, 5.5f);
		item.maxAlpha = Random.Range(0.32f, 0.48f);
		float num = Random.Range(0.045f, 0.07f);
		item.transform.localScale = new Vector3(num, num, 1f);
		item.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-7f, 7f));
		float num2 = streakSprite.bounds.extents.x * num;
		float num3 = streakSprite.bounds.extents.y * num;
		float num4 = halfWidth + num2;
		item.renderer.flipX = false;
		item.start = new Vector3(num4, halfHeight + num3, 10f);
		item.end = new Vector3(0f - num4, 0f - halfHeight - num3, 10f);
		item.transform.localPosition = item.start;
		item.renderer.color = new Color(1f, 1f, 1f, 0f);
		item.renderer.enabled = true;
	}
}
