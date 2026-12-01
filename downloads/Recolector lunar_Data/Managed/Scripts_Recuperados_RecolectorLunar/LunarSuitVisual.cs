using System.Collections.Generic;
using UnityEngine;

public sealed class LunarSuitVisual : MonoBehaviour
{
	private sealed class RendererVariant
	{
		public SpriteRenderer Renderer;

		public Material OriginalMaterial;

		public Material SuitMaterial;
	}

	private const int OriginalSuit = 6;

	private static readonly Color[] SuitColors = new Color[6]
	{
		new Color(0.2f, 0.52f, 0.94f),
		new Color(0.96f, 0.43f, 0.12f),
		new Color(0.31f, 0.72f, 0.2f),
		new Color(0.61f, 0.31f, 0.82f),
		new Color(0.96f, 0.67f, 0.08f),
		new Color(0.004f, 0.005f, 0.008f)
	};

	private readonly List<RendererVariant> _renderers = new List<RendererVariant>();

	private bool _initialized;

	private int _suit;

	public void Initialize(IList<SpriteRenderer> originalRenderers, int suit)
	{
		if (!_initialized)
		{
			Shader shader = Resources.Load<Shader>("LunarSuitMask");
			if (shader == null)
			{
				shader = Shader.Find("Sprites/LunarSuitMask");
			}
			if (shader == null)
			{
				Debug.LogError("No se encontró el shader LunarSuitMask; se conserva el traje original.");
				_initialized = true;
				return;
			}
			foreach (SpriteRenderer originalRenderer in originalRenderers)
			{
				if (!(originalRenderer == null))
				{
					RendererVariant rendererVariant = new RendererVariant
					{
						Renderer = originalRenderer,
						OriginalMaterial = originalRenderer.sharedMaterial
					};
					if (originalRenderer.enabled)
					{
						rendererVariant.SuitMaterial = new Material(shader)
						{
							name = "VarianteTraje_" + originalRenderer.name
						};
						rendererVariant.SuitMaterial.SetColor("_Color", Color.white);
					}
					_renderers.Add(rendererVariant);
				}
			}
			_initialized = true;
		}
		SetSuit(suit);
	}

	public void SetSuit(int suit)
	{
		_suit = Mathf.Clamp(suit, 0, 6);
		if (!_initialized)
		{
			return;
		}
		bool flag = _suit == 6;
		foreach (RendererVariant renderer in _renderers)
		{
			if (!(renderer.Renderer == null))
			{
				if (renderer.SuitMaterial == null)
				{
					renderer.Renderer.sharedMaterial = renderer.OriginalMaterial;
					continue;
				}
				if (flag)
				{
					renderer.Renderer.sharedMaterial = renderer.OriginalMaterial;
					continue;
				}
				renderer.SuitMaterial.SetColor("_SuitColor", SuitColors[_suit]);
				renderer.SuitMaterial.SetColor("_SuitAccentColor", new Color(1f, 0.62f, 0.04f));
				renderer.Renderer.sharedMaterial = renderer.SuitMaterial;
			}
		}
	}

	private void OnDestroy()
	{
		foreach (RendererVariant renderer in _renderers)
		{
			if (renderer.SuitMaterial != null)
			{
				Object.Destroy(renderer.SuitMaterial);
			}
		}
	}
}
