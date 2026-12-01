using UnityEngine;
using UnityEngine.SceneManagement;

internal static class LunarSpaceStreaksBootstrap
{
	private static bool subscribed;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		if (subscribed)
		{
			SceneManager.sceneLoaded -= SceneLoaded;
		}
		subscribed = false;
	}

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
			Camera main = Camera.main;
			if (main != null && main.GetComponent<LunarSpaceStreaks>() == null)
			{
				main.gameObject.AddComponent<LunarSpaceStreaks>();
			}
		}
	}
}
