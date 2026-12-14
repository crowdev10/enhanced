using UnityEngine;

public sealed class ForceFullscreen : MonoBehaviour
{
#if UNITY_ANDROID && !UNITY_EDITOR
	private const int AndroidImmersiveFlags = 0x00000100
		| 0x00000200
		| 0x00000400
		| 0x00000002
		| 0x00000004
		| 0x00001000;
#endif

	private void Awake()
	{
		ApplyFullscreen();
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (hasFocus)
			ApplyFullscreen();
	}

	private void OnApplicationPause(bool isPaused)
	{
		if (!isPaused)
			ApplyFullscreen();
	}

	private static void ApplyFullscreen()
	{
		if (Application.isEditor)
			return;

		Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
		Screen.fullScreen = true;

#if UNITY_ANDROID && !UNITY_EDITOR
		using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
		{
			if (activity == null)
			{
				Debug.LogWarning("ForceFullscreen: Android activity is unavailable; system bars were not hidden.");
				return;
			}

			using (var window = activity.Call<AndroidJavaObject>("getWindow"))
			{
				if (window == null)
				{
					Debug.LogWarning("ForceFullscreen: Android window is unavailable; system bars were not hidden.");
					return;
				}

				using (var decorView = window.Call<AndroidJavaObject>("getDecorView"))
				{
					if (decorView == null)
					{
						Debug.LogWarning("ForceFullscreen: Android decor view is unavailable; system bars were not hidden.");
						return;
					}

					if (!HideSystemBarsWithInsetsController(window))
						decorView.Call("setSystemUiVisibility", AndroidImmersiveFlags);
				}
			}
		}
#endif
	}

#if UNITY_ANDROID && !UNITY_EDITOR
	private static bool HideSystemBarsWithInsetsController(AndroidJavaObject window)
	{
		using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
		{
			if (version.GetStatic<int>("SDK_INT") < 30)
				return false;
		}

		using (var controller = window.Call<AndroidJavaObject>("getInsetsController"))
		{
			if (controller == null)
				return false;

			using (var types = new AndroidJavaClass("android.view.WindowInsets$Type"))
			{
				int bars = types.CallStatic<int>("statusBars")
					| types.CallStatic<int>("navigationBars");
				controller.Call("hide", bars);
				controller.Call("setSystemBarsBehavior", 2);
			}
		}

		return true;
	}
#endif
}
