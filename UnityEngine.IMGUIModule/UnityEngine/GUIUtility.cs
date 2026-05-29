using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[NativeHeader("Runtime/Utilities/CopyPaste.h")]
	[NativeHeader("Runtime/Input/InputManager.h")]
	[NativeHeader("Runtime/Camera/RenderLayers/GUITexture.h")]
	[NativeHeader("Modules/IMGUI/GUIUtility.h")]
	[NativeHeader("Modules/IMGUI/GUIManager.h")]
	[NativeHeader("Runtime/Input/InputBindings.h")]
	public class GUIUtility
	{
		internal static int s_ControlCount;

		internal static int s_SkinMode;

		internal static int s_OriginalID;

		internal static Action takeCapture;

		internal static Action releaseCapture;

		internal static Func<int, IntPtr, bool> processEvent;

		internal static Func<Exception, bool> endContainerGUIFromException;

		internal static Action guiChanged;

		internal static Action<EventType, KeyCode> beforeEventProcessed;

		private static Event m_Event;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static bool _003CguiIsExiting_003Ek__BackingField;

		internal static Func<bool> s_HasCurrentWindowKeyFocusFunc;

		[NativeProperty("GetGUIState().m_PixelsPerPoint", true, TargetType.Field)]
		internal static float pixelsPerPoint => 0f;

		[NativeProperty("GetGUIState().m_OnGUIDepth", true, TargetType.Field)]
		internal static int guiDepth => 0;

		public static string systemCopyBuffer
		{
			[FreeFunction("GetCopyBuffer")]
			get
			{
				return null;
			}
			[FreeFunction("SetCopyBuffer")]
			set
			{
			}
		}

		internal static bool guiIsExiting
		{
			[CompilerGenerated]
			set
			{
				_003CguiIsExiting_003Ek__BackingField = value;
			}
		}

		public static int hotControl => 0;

		public static int keyboardControl => 0;

		[FreeFunction("GetGUIState().GetControlID")]
		private static int Internal_GetControlID(int hint, FocusType focusType, Rect rect)
		{
			return 0;
		}

		public static int GetControlID(int hint, FocusType focusType, Rect rect)
		{
			return 0;
		}

		private static int Internal_GetHotControl()
		{
			return 0;
		}

		private static int Internal_GetKeyboardControl()
		{
			return 0;
		}

		private static object Internal_GetDefaultSkin(int skinMode)
		{
			return null;
		}

		private static void Internal_ExitGUI()
		{
		}

		[RequiredByNativeCode]
		private static void MarkGUIChanged()
		{
		}

		public static int GetControlID(int hint, FocusType focus)
		{
			return 0;
		}

		[RequiredByNativeCode]
		internal static void TakeCapture()
		{
		}

		[RequiredByNativeCode]
		internal static void RemoveCapture()
		{
		}

		internal static bool HasKeyFocus(int controlID)
		{
			return false;
		}

		internal static GUISkin GetDefaultSkin()
		{
			return null;
		}

		[RequiredByNativeCode]
		internal static void ProcessEvent(int instanceID, IntPtr nativeEventPtr, out bool result)
		{
			result = default(bool);
		}

		[RequiredByNativeCode]
		internal static void BeginGUI(int skinMode, int instanceID, int useGUILayout)
		{
		}

		[RequiredByNativeCode]
		internal static void DestroyGUI(int instanceID)
		{
		}

		[RequiredByNativeCode]
		internal static void EndGUI(int layoutType)
		{
		}

		[RequiredByNativeCode]
		internal static bool EndGUIFromException(Exception exception)
		{
			return false;
		}

		[RequiredByNativeCode]
		internal static bool EndContainerGUIFromException(Exception exception)
		{
			return false;
		}

		internal static void ResetGlobalState()
		{
		}

		internal static bool IsExitGUIException(Exception exception)
		{
			return false;
		}

		internal static bool ShouldRethrowException(Exception exception)
		{
			return false;
		}

		internal static void CheckOnGUI()
		{
		}

		internal static bool HitTest(Rect rect, Vector2 point, int offset)
		{
			return false;
		}

		internal static bool HitTest(Rect rect, Vector2 point, bool isDirectManipulationDevice)
		{
			return false;
		}

		internal static bool HitTest(Rect rect, Event evt)
		{
			return false;
		}

		private static int Internal_GetControlID_Injected(int hint, FocusType focusType, ref Rect rect)
		{
			return 0;
		}
	}
}
