using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[NativeHeader("Runtime/Misc/BuildSettings.h")]
	[NativeHeader("Runtime/Input/TargetFrameRate.h")]
	[NativeHeader("Runtime/Application/ApplicationInfo.h")]
	[NativeHeader("Runtime/Logging/LogSystem.h")]
	[NativeHeader("Runtime/Export/Application/Application.bindings.h")]
	[NativeHeader("Runtime/Misc/Player.h")]
	[NativeHeader("Runtime/Misc/PlayerSettings.h")]
	[NativeHeader("Runtime/Application/AdsIdHandler.h")]
	[NativeHeader("Runtime/Input/GetInput.h")]
	[NativeHeader("Runtime/Network/NetworkUtility.h")]
	[NativeHeader("Runtime/Input/InputManager.h")]
	[NativeHeader("Runtime/Misc/SystemInfo.h")]
	[NativeHeader("Runtime/PreloadManager/LoadSceneOperation.h")]
	[NativeHeader("Runtime/PreloadManager/PreloadManager.h")]
	[NativeHeader("Runtime/Utilities/Argv.h")]
	[NativeHeader("Runtime/Utilities/URLUtility.h")]
	[NativeHeader("Runtime/File/ApplicationSpecificPersistentDataPath.h")]
	[NativeHeader("Runtime/BaseClasses/IsPlaying.h")]
	public class Application
	{
		public delegate void LowMemoryCallback();

		public delegate void MemoryUsageChangedCallback(in ApplicationMemoryUsageChange usage);

		public delegate void LogCallback(string condition, string stackTrace, LogType type);

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static LowMemoryCallback lowMemory;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static MemoryUsageChangedCallback memoryUsageChanged;

		private static LogCallback s_LogCallbackHandler;

		private static LogCallback s_LogCallbackHandlerThreaded;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<bool> focusChanged;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action<string> deepLinkActivated;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Func<bool> wantsToQuit;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action unloading;

		private static CancellationTokenSource s_currentCancellationTokenSource;

		public static bool isPlaying
		{
			[FreeFunction("IsWorldPlaying")]
			get
			{
				return false;
			}
		}

		public static string buildGUID
		{
			[FreeFunction("Application_Bindings::GetBuildGUID")]
			get
			{
				return null;
			}
		}

		public static string streamingAssetsPath
		{
			[FreeFunction("GetStreamingAssetsPath", IsThreadSafe = true)]
			get
			{
				return null;
			}
		}

		public static string persistentDataPath
		{
			[FreeFunction("GetPersistentDataPathApplicationSpecific")]
			get
			{
				return null;
			}
		}

		public static string unityVersion
		{
			[FreeFunction("Application_Bindings::GetUnityVersion", IsThreadSafe = true)]
			get
			{
				return null;
			}
		}

		public static string version
		{
			[FreeFunction("GetApplicationInfo().GetVersion")]
			get
			{
				return null;
			}
		}

		public static string identifier
		{
			[FreeFunction("GetApplicationInfo().GetApplicationIdentifier")]
			get
			{
				return null;
			}
		}

		public static string cloudProjectId
		{
			[FreeFunction("GetPlayerSettings().GetCloudProjectId")]
			get
			{
				return null;
			}
		}

		public static int targetFrameRate
		{
			[FreeFunction("GetTargetFrameRate")]
			get
			{
				return 0;
			}
			[FreeFunction("SetTargetFrameRate")]
			set
			{
			}
		}

		public static ThreadPriority backgroundLoadingPriority
		{
			[FreeFunction("GetPreloadManager().SetThreadPriority")]
			set
			{
			}
		}

		public static RuntimePlatform platform
		{
			[FreeFunction("systeminfo::GetRuntimePlatform", IsThreadSafe = true)]
			get
			{
				return default(RuntimePlatform);
			}
		}

		public static bool isEditor => false;

		public static event Action quitting
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[FreeFunction("OpenURL")]
		public static void OpenURL(string url)
		{
		}

		[RequiredByNativeCode]
		internal static void CallLowMemory(ApplicationMemoryUsage usage)
		{
		}

		[RequiredByNativeCode]
		internal static bool HasLogCallback()
		{
			return false;
		}

		[RequiredByNativeCode]
		private static void CallLogCallback(string logString, string stackTrace, LogType type, bool invokedOnMainThread)
		{
		}

		[RequiredByNativeCode]
		private static bool Internal_ApplicationWantsToQuit()
		{
			return false;
		}

		[RequiredByNativeCode]
		private static void Internal_ApplicationInit()
		{
		}

		[RequiredByNativeCode]
		private static void Internal_ApplicationQuit()
		{
		}

		[RequiredByNativeCode]
		private static void Internal_ApplicationUnload()
		{
		}

		[RequiredByNativeCode]
		internal static void InvokeOnBeforeRender()
		{
		}

		[RequiredByNativeCode]
		internal static void InvokeFocusChanged(bool focus)
		{
		}

		[RequiredByNativeCode]
		internal static void InvokeDeepLinkActivated(string url)
		{
		}

		[Obsolete("Use SceneManager.LoadSceneAsync")]
		public static AsyncOperation LoadLevelAsync(int index)
		{
			return null;
		}
	}
}
