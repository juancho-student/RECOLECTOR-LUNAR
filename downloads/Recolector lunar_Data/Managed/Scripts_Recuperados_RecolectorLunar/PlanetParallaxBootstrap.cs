using UnityEngine;
using UnityEngine.SceneManagement;

internal static class PlanetParallaxBootstrap
{
	private static bool subscribed;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		if (!subscribed)
		{
			SceneManager.sceneLoaded += SceneLoaded;
			subscribed = true;
		}
		Install(SceneManager.GetActiveScene());
	}

	private static void SceneLoaded(Scene scene, LoadSceneMode mode)
	{
		Install(scene);
	}

	private static void Install(Scene scene)
	{
		if (scene.IsValid() && scene.name.StartsWith("Level_"))
		{
			GameObject gameObject = GameObject.Find("PlanetaTierra_Fondo");
			if (gameObject != null && gameObject.GetComponent<PlanetParallax>() == null)
			{
				gameObject.AddComponent<PlanetParallax>();
			}
			GameObject gameObject2 = GameObject.Find("Ground_Visuals");
			if (gameObject2 != null && gameObject2.GetComponent<LunarDustField>() == null)
			{
				gameObject2.AddComponent<LunarDustField>();
			}
		}
	}
}
