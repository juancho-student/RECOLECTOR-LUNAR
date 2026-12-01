using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class StoryScreenController : MonoBehaviour
{
	private bool loading;

	private ScrollRect storyScroll;

	private const string Story = "<color=#8DEBFF><b>Control Terrestre a Selene-7. ¿Me recibe, científico/a?</b></color>\n\nSi está escuchando esto, la señal por fin llegó. Llevamos tres días intentando contactarle.\n\nSabemos que la base está en silencio y que su tripulación sigue en hibernación. Usted es la única persona despierta, y por eso este mensaje es para usted.\n\nNuestros satélites detectaron una <color=#FFD152><b>señal térmica anómala</b></color> bajo el hielo del cráter Shackleton. No coincide con ningún modelo geológico que conozcamos.\n\nSu misión: <b>tome el taladro, salga a la superficie y recolecte muestras de regolito y hielo.</b> Todas las que pueda.\n\nTenga mucho cuidado. La superficie es inestable y peligrosa:\n\n<color=#FFD152>•</color> <b>Los cráteres</b> pueden ceder bajo su peso y provocar caídas graves.\n<color=#FFD152>•</color> <b>Los meteoritos</b> impactan sin aviso. Evádalos para sobrevivir.\n\nCada daño reducirá la integridad de su traje. Vigile su oxígeno, su energía y su estado general.\n\n<color=#8DEBFF>Lo que encuentre allá abajo podría cambiarlo todo.</color>\n\n<b>Buena suerte. La Tierra confía en usted.</b>\n\n<color=#7896AA><i>Fin de la transmisión.</i></color>";

	private void Start()
	{
		Time.timeScale = 1f;
		Canvas[] array = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include);
		foreach (Canvas canvas in array)
		{
			if (canvas != null)
			{
				canvas.gameObject.SetActive(value: false);
			}
		}
		EnsureEventSystem();
		BuildInterface();
	}

	private void Update()
	{
		if (!loading)
		{
			if (Keyboard.current != null && (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame))
			{
				ContinueToInstructions();
			}
			else if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
			{
				ReturnToTitle();
			}
		}
	}

	private void EnsureEventSystem()
	{
		if (!(UnityEngine.Object.FindAnyObjectByType<EventSystem>() != null))
		{
			new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule)).GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
		}
	}

	private void BuildInterface()
	{
		GameObject gameObject = new GameObject("StoryCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
		Canvas component = gameObject.GetComponent<Canvas>();
		component.renderMode = RenderMode.ScreenSpaceOverlay;
		component.sortingOrder = 100;
		CanvasScaler component2 = gameObject.GetComponent<CanvasScaler>();
		component2.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		component2.referenceResolution = new Vector2(1920f, 1080f);
		component2.matchWidthOrHeight = 0.5f;
		Sprite dot = CreateDotSprite();
		Image image = MakeImage("Fondo_Espacial", component.transform, null, Vector2.zero, new Vector2(1920f, 1080f), new Color(0.012f, 0.025f, 0.06f, 1f));
		Stretch(image.rectTransform);
		image.transform.SetAsFirstSibling();
		AddStars(component.transform, dot);
		Image image2 = MakeImage("Marco_Transmision", component.transform, null, Vector2.zero, new Vector2(1510f, 950f), new Color(0.12f, 0.78f, 0.96f, 0.72f));
		Outline outline = image2.gameObject.AddComponent<Outline>();
		outline.effectColor = new Color(0.15f, 0.72f, 0.95f, 0.58f);
		outline.effectDistance = new Vector2(2f, 2f);
		MakeImage("Panel_Transmision", image2.transform, null, Vector2.zero, new Vector2(1498f, 938f), new Color(0.018f, 0.055f, 0.105f, 0.97f));
		MakeText("Ubicacion", image2.transform, new Vector2(0f, 408f), new Vector2(1370f, 34f), "CENTRO DE CONTROL TERRESTRE  ·  BOGOTÁ  ·  AÑO 2089", 20f, new Color(0.55f, 0.88f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
		MakeText("Titulo_Historia", image2.transform, new Vector2(0f, 355f), new Vector2(1370f, 60f), "TRANSMISIÓN PARA SELENE-7", 42f, new Color(1f, 0.82f, 0.32f), TextAlignmentOptions.Center, FontStyles.Bold);
		MakeText("Estado_Transmision", image2.transform, new Vector2(0f, 307f), new Vector2(1370f, 32f), "// TRANSMISIÓN ENTRANTE: ENCRIPTADA //", 18f, new Color(0.66f, 0.91f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
		Image image3 = MakeImage("Ventana_Mensaje", image2.transform, null, new Vector2(0f, -8f), new Vector2(1360f, 575f), new Color(0.01f, 0.028f, 0.06f, 0.55f));
		image3.raycastTarget = true;
		image3.gameObject.AddComponent<Mask>().showMaskGraphic = true;
		storyScroll = image3.gameObject.AddComponent<ScrollRect>();
		storyScroll.horizontal = false;
		storyScroll.movementType = ScrollRect.MovementType.Clamped;
		storyScroll.scrollSensitivity = 38f;
		storyScroll.decelerationRate = 0.14f;
		GameObject gameObject2 = new GameObject("Contenido_Mensaje", typeof(RectTransform));
		gameObject2.transform.SetParent(image3.transform, worldPositionStays: false);
		RectTransform component3 = gameObject2.GetComponent<RectTransform>();
		component3.anchorMin = new Vector2(0f, 1f);
		component3.anchorMax = new Vector2(1f, 1f);
		component3.pivot = new Vector2(0.5f, 1f);
		component3.anchoredPosition = Vector2.zero;
		component3.sizeDelta = new Vector2(-54f, 1200f);
		TextMeshProUGUI textMeshProUGUI = MakeText("Texto_Mensaje", component3, Vector2.zero, new Vector2(1306f, 1200f), "<color=#8DEBFF><b>Control Terrestre a Selene-7. ¿Me recibe, científico/a?</b></color>\n\nSi está escuchando esto, la señal por fin llegó. Llevamos tres días intentando contactarle.\n\nSabemos que la base está en silencio y que su tripulación sigue en hibernación. Usted es la única persona despierta, y por eso este mensaje es para usted.\n\nNuestros satélites detectaron una <color=#FFD152><b>señal térmica anómala</b></color> bajo el hielo del cráter Shackleton. No coincide con ningún modelo geológico que conozcamos.\n\nSu misión: <b>tome el taladro, salga a la superficie y recolecte muestras de regolito y hielo.</b> Todas las que pueda.\n\nTenga mucho cuidado. La superficie es inestable y peligrosa:\n\n<color=#FFD152>•</color> <b>Los cráteres</b> pueden ceder bajo su peso y provocar caídas graves.\n<color=#FFD152>•</color> <b>Los meteoritos</b> impactan sin aviso. Evádalos para sobrevivir.\n\nCada daño reducirá la integridad de su traje. Vigile su oxígeno, su energía y su estado general.\n\n<color=#8DEBFF>Lo que encuentre allá abajo podría cambiarlo todo.</color>\n\n<b>Buena suerte. La Tierra confía en usted.</b>\n\n<color=#7896AA><i>Fin de la transmisión.</i></color>", 22f, new Color(0.85f, 0.92f, 0.98f), TextAlignmentOptions.TopLeft, FontStyles.Normal);
		textMeshProUGUI.textWrappingMode = TextWrappingModes.Normal;
		textMeshProUGUI.lineSpacing = 4f;
		textMeshProUGUI.margin = new Vector4(0f, 20f, 0f, 20f);
		RectTransform rectTransform = textMeshProUGUI.rectTransform;
		rectTransform.anchorMin = new Vector2(0f, 1f);
		rectTransform.anchorMax = new Vector2(1f, 1f);
		rectTransform.pivot = new Vector2(0.5f, 1f);
		rectTransform.anchoredPosition = Vector2.zero;
		rectTransform.sizeDelta = new Vector2(0f, 1200f);
		Canvas.ForceUpdateCanvases();
		float size = Mathf.Max(575f, textMeshProUGUI.preferredHeight + 42f);
		component3.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
		storyScroll.viewport = image3.rectTransform;
		storyScroll.content = component3;
		storyScroll.verticalNormalizedPosition = 1f;
		CreateButton("Volver_Titulo", image2.transform, new Vector2(-300f, -368f), new Vector2(380f, 68f), "←  VOLVER AL INICIO", new Color(0.05f, 0.28f, 0.42f), ReturnToTitle);
		CreateButton("Continuar_Instrucciones", image2.transform, new Vector2(300f, -368f), new Vector2(440f, 68f), "LEER INSTRUCCIONES  →", new Color(0.72f, 0.42f, 0.08f), ContinueToInstructions);
		MakeText("Ayuda_Navegacion", image2.transform, new Vector2(0f, -432f), new Vector2(1360f, 28f), "DESLIZA PARA LEER  ·  ENTER PARA CONTINUAR  ·  ESC PARA VOLVER", 15f, new Color(0.54f, 0.69f, 0.8f), TextAlignmentOptions.Center, FontStyles.Normal);
	}

	private void AddStars(Transform parent, Sprite dot)
	{
		System.Random random = new System.Random(2089);
		for (int i = 0; i < 92; i++)
		{
			float x = (float)random.NextDouble() * 1880f - 940f;
			float y = (float)random.NextDouble() * 1040f - 520f;
			float num = ((i % 9 == 0) ? 4f : (2f + (float)random.NextDouble() * 2f));
			Color color = ((i % 9 == 0) ? new Color(0.42f, 0.87f, 1f, 0.78f) : new Color(0.76f, 0.88f, 1f, 0.52f));
			MakeImage("Estrella", parent, dot, new Vector2(x, y), Vector2.one * num, color);
		}
	}

	private void CreateButton(string name, Transform parent, Vector2 position, Vector2 size, string label, Color color, UnityAction action)
	{
		Image image = MakeImage(name, parent, null, position, size, color);
		image.raycastTarget = true;
		Button button = image.gameObject.AddComponent<Button>();
		button.targetGraphic = image;
		ColorBlock colors = button.colors;
		colors.normalColor = color;
		colors.highlightedColor = Color.Lerp(color, Color.white, 0.2f);
		colors.pressedColor = Color.Lerp(color, Color.black, 0.15f);
		button.colors = colors;
		button.onClick.AddListener(action);
		LunarIntroMusic.AttachButton(button);
		MakeText(name + "_Texto", image.transform, Vector2.zero, size - new Vector2(20f, 8f), label, 22f, Color.white, TextAlignmentOptions.Center, FontStyles.Bold).raycastTarget = false;
	}

	private TextMeshProUGUI MakeText(string name, Transform parent, Vector2 position, Vector2 size, string value, float fontSize, Color color, TextAlignmentOptions alignment, FontStyles style)
	{
		GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		Vector2 anchorMin = (component.anchorMax = new Vector2(0.5f, 0.5f));
		component.anchorMin = anchorMin;
		component.anchoredPosition = position;
		component.sizeDelta = size;
		TextMeshProUGUI component2 = gameObject.GetComponent<TextMeshProUGUI>();
		component2.font = TMP_Settings.defaultFontAsset;
		component2.text = value;
		component2.fontSize = fontSize;
		component2.color = color;
		component2.alignment = alignment;
		component2.fontStyle = style;
		component2.textWrappingMode = TextWrappingModes.Normal;
		component2.raycastTarget = false;
		return component2;
	}

	private Image MakeImage(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size, Color color)
	{
		GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		Vector2 anchorMin = (component.anchorMax = new Vector2(0.5f, 0.5f));
		component.anchorMin = anchorMin;
		component.anchoredPosition = position;
		component.sizeDelta = size;
		Image component2 = gameObject.GetComponent<Image>();
		component2.sprite = sprite;
		component2.color = color;
		component2.raycastTarget = false;
		return component2;
	}

	private static void Stretch(RectTransform rect)
	{
		rect.anchorMin = Vector2.zero;
		rect.anchorMax = Vector2.one;
		rect.offsetMin = Vector2.zero;
		rect.offsetMax = Vector2.zero;
	}

	private static Sprite CreateDotSprite()
	{
		Texture2D texture2D = new Texture2D(8, 8, TextureFormat.RGBA32, mipChain: false)
		{
			name = "Pixel_Estrella_UI",
			filterMode = FilterMode.Bilinear
		};
		Color32[] array = new Color32[64];
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				float num = (float)j - 3.5f;
				float num2 = (float)i - 3.5f;
				byte a = (byte)(Mathf.Clamp01(1f - Mathf.Sqrt(num * num + num2 * num2) / 4f) * 255f);
				array[i * 8 + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, a);
			}
		}
		texture2D.SetPixels32(array);
		texture2D.Apply();
		return Sprite.Create(texture2D, new Rect(0f, 0f, 8f, 8f), new Vector2(0.5f, 0.5f), 8f);
	}

	public void ContinueToInstructions()
	{
		if (!loading)
		{
			loading = true;
			SceneManager.LoadScene("InstructionsScreen");
		}
	}

	public void ReturnToTitle()
	{
		if (!loading)
		{
			loading = true;
			SceneManager.LoadScene("TitleScreen");
		}
	}
}
