using System;
using UnityEngine.Bindings;

namespace UnityEngine
{
	[NativeHeader("Runtime/Misc/ResourceManagerUtility.h")]
	[NativeHeader("Runtime/Export/Resources/Resources.bindings.h")]
	public sealed class Resources
	{
		public static Object[] FindObjectsOfTypeAll(Type type)
		{
			return null;
		}

		public static Object Load(string path)
		{
			return null;
		}

		public static T Load<T>(string path) where T : Object
		{
			return null;
		}

		public static Object Load(string path, Type systemTypeInstance)
		{
			return null;
		}

		[FreeFunction("Resources_Bindings::UnloadUnusedAssets")]
		public static AsyncOperation UnloadUnusedAssets()
		{
			return null;
		}
	}
}
