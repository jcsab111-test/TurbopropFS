using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;

namespace UnityEngine
{
	[NativeConditional("ENABLE_ONSCREEN_KEYBOARD")]
	[NativeHeader("Runtime/Input/KeyboardOnScreen.h")]
	[NativeHeader("Runtime/Export/TouchScreenKeyboard/TouchScreenKeyboard.bindings.h")]
	public class TouchScreenKeyboard
	{
		public enum Status
		{
			Visible = 0,
			Done = 1,
			Canceled = 2,
			LostFocus = 3
		}

		[NonSerialized]
		internal IntPtr m_Ptr;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static bool _003CdisableInPlaceEditing_003Ek__BackingField;

		public string text
		{
			[NativeName("GetText")]
			get
			{
				return null;
			}
			[NativeName("SetText")]
			set
			{
			}
		}

		public bool active
		{
			[NativeName("SetActive")]
			set
			{
			}
		}

		public Status status
		{
			[NativeName("GetKeyboardStatus")]
			get
			{
				return default(Status);
			}
		}

		[FreeFunction("TouchScreenKeyboard_Destroy", IsThreadSafe = true)]
		private static void Internal_Destroy(IntPtr ptr)
		{
		}

		private void Destroy()
		{
		}

		~TouchScreenKeyboard()
		{
		}

		public TouchScreenKeyboard(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit)
		{
		}

		[FreeFunction("TouchScreenKeyboard_InternalConstructorHelper")]
		private static IntPtr TouchScreenKeyboard_InternalConstructorHelper(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, string text, string textPlaceholder)
		{
			return (IntPtr)0;
		}

		public static TouchScreenKeyboard Open(string text, [DefaultValue("TouchScreenKeyboardType.Default")] TouchScreenKeyboardType keyboardType, [DefaultValue("true")] bool autocorrection, [DefaultValue("false")] bool multiline, [DefaultValue("false")] bool secure, [DefaultValue("false")] bool alert, [DefaultValue("\"\"")] string textPlaceholder, [DefaultValue("0")] int characterLimit)
		{
			return null;
		}

		[ExcludeFromDocs]
		public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure)
		{
			return null;
		}

		[ExcludeFromDocs]
		public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection)
		{
			return null;
		}
	}
}
