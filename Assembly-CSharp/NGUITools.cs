using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public static class NGUITools
{
	private static AudioListener mListener;

	private static bool mLoaded;

	private static float mGlobalVolume;

	private static Color mInvisible;

	private static PropertyInfo mSystemCopyBuffer;

	public static float soundVolume
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public static bool fileAccess => false;

	public static string clipboard
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static AudioSource PlaySound(AudioClip clip)
	{
		return null;
	}

	public static AudioSource PlaySound(AudioClip clip, float volume)
	{
		return null;
	}

	public static AudioSource PlaySound(AudioClip clip, float volume, float pitch)
	{
		return null;
	}

	public static int RandomRange(int min, int max)
	{
		return 0;
	}

	public static string GetHierarchy(GameObject obj)
	{
		return null;
	}

	public static Color ParseColor(string text, int offset)
	{
		return default(Color);
	}

	public static string EncodeColor(Color c)
	{
		return null;
	}

	public static int ParseSymbol(string text, int index, List<Color> colors, bool premultiply)
	{
		return 0;
	}

	public static string StripSymbols(string text)
	{
		return null;
	}

	public static T[] FindActive<T>() where T : Component
	{
		return null;
	}

	public static Camera FindCameraForLayer(int layer)
	{
		return null;
	}

	public static BoxCollider AddWidgetCollider(GameObject go)
	{
		return null;
	}

	public static string GetName<T>() where T : Component
	{
		return null;
	}

	public static GameObject AddChild(GameObject parent)
	{
		return null;
	}

	public static GameObject AddChild(GameObject parent, GameObject prefab)
	{
		return null;
	}

	public static int CalculateNextDepth(GameObject go)
	{
		return 0;
	}

	public static T AddChild<T>(GameObject parent) where T : Component
	{
		return null;
	}

	public static T AddWidget<T>(GameObject go) where T : UIWidget
	{
		return null;
	}

	public static UISprite AddSprite(GameObject go, UIAtlas atlas, string spriteName)
	{
		return null;
	}

	public static GameObject GetRoot(GameObject go)
	{
		return null;
	}

	public static T FindInParents<T>(GameObject go) where T : Component
	{
		return null;
	}

	public static void Destroy(Object obj)
	{
	}

	public static void DestroyImmediate(Object obj)
	{
	}

	public static void Broadcast(string funcName)
	{
	}

	public static void Broadcast(string funcName, object param)
	{
	}

	public static bool IsChild(Transform parent, Transform child)
	{
		return false;
	}

	private static void Activate(Transform t)
	{
	}

	private static void Deactivate(Transform t)
	{
	}

	public static void SetActive(GameObject go, bool state)
	{
	}

	public static void SetActiveChildren(GameObject go, bool state)
	{
	}

	public static bool GetActive(GameObject go)
	{
		return false;
	}

	public static void SetActiveSelf(GameObject go, bool state)
	{
	}

	public static void SetLayer(GameObject go, int layer)
	{
	}

	public static Vector3 Round(Vector3 v)
	{
		return default(Vector3);
	}

	public static void MakePixelPerfect(Transform t)
	{
	}

	public static bool Save(string fileName, byte[] bytes)
	{
		return false;
	}

	public static byte[] Load(string fileName)
	{
		return null;
	}

	public static Color ApplyPMA(Color c)
	{
		return default(Color);
	}

	public static void MarkParentAsChanged(GameObject go)
	{
	}

	private static PropertyInfo GetSystemCopyBufferProperty()
	{
		return null;
	}
}
