using System;
using UnityEngine;

public sealed class LunarDustField : MonoBehaviour
{
	private SpriteRenderer dustRenderer;

	private Texture2D dustTexture;

	private Sprite dustSprite;

	private void Start()
	{
		SpriteRenderer component = GetComponent<SpriteRenderer>();
		Collider2D collider2D = GameObject.FindGameObjectWithTag("Ground")?.GetComponent<Collider2D>();
		if (!(component == null) && !(collider2D == null))
		{
			dustTexture = CreateDustTexture();
			dustSprite = Sprite.Create(dustTexture, new Rect(0f, 0f, dustTexture.width, dustTexture.height), new Vector2(0.5f, 0.5f), 64f);
			GameObject gameObject = new GameObject("Polvo lunar fino");
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			dustRenderer = gameObject.AddComponent<SpriteRenderer>();
			dustRenderer.sprite = dustSprite;
			dustRenderer.sortingLayerID = component.sortingLayerID;
			dustRenderer.sortingOrder = component.sortingOrder + 1;
			dustRenderer.color = Color.white;
			Bounds bounds = collider2D.bounds;
			gameObject.transform.position = new Vector3(bounds.center.x, bounds.max.y - 0.12f, component.transform.position.z - 0.02f);
			gameObject.transform.localScale = new Vector3(Mathf.Max(1f, bounds.size.x / 16f), 0.22f, 1f);
		}
	}

	private static Texture2D CreateDustTexture()
	{
		Texture2D texture2D = new Texture2D(1024, 64, TextureFormat.RGBA32, mipChain: false)
		{
			name = "Polvo lunar crema",
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Repeat
		};
		Color32[] array = new Color32[65536];
		System.Random random = new System.Random(41873);
		int num = 390;
		for (int i = 0; i < num; i++)
		{
			int num2 = random.Next(1024);
			int num3 = random.Next(4, 60);
			int num4 = random.Next(1, 3);
			byte a = (byte)random.Next(75, 165);
			Color32 color = new Color32((byte)random.Next(210, 239), (byte)random.Next(194, 222), (byte)random.Next(157, 190), a);
			for (int j = -num4; j <= num4; j++)
			{
				for (int k = -num4; k <= num4; k++)
				{
					if (k * k + j * j <= num4 * num4)
					{
						int num5 = (num2 + k + 1024) % 1024;
						int num6 = num3 + j;
						array[num6 * 1024 + num5] = color;
					}
				}
			}
		}
		texture2D.SetPixels32(array);
		texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: true);
		return texture2D;
	}

	private void OnDestroy()
	{
		if (dustSprite != null)
		{
			UnityEngine.Object.Destroy(dustSprite);
		}
		if (dustTexture != null)
		{
			UnityEngine.Object.Destroy(dustTexture);
		}
	}
}
