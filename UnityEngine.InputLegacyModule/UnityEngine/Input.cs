using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	[NativeHeader("Runtime/Input/InputBindings.h")]
	public class Input
	{
		[NativeThrows]
		public static string inputString => null;

		[NativeThrows]
		public static Vector3 mousePosition => default(Vector3);

		public static IMECompositionMode imeCompositionMode
		{
			set
			{
			}
		}

		public static string compositionString => null;

		public static Vector2 compositionCursorPos
		{
			set
			{
			}
		}

		public static int touchCount
		{
			[FreeFunction("GetTouchCount")]
			get
			{
				return 0;
			}
		}

		public static Vector3 acceleration
		{
			[FreeFunction("GetAcceleration")]
			get
			{
				return default(Vector3);
			}
		}

		public static bool compensateSensors
		{
			[FreeFunction("SetCompensatingSensors")]
			set
			{
			}
		}

		public static float GetAxis(string axisName)
		{
			return 0f;
		}

		public static bool GetButtonDown(string buttonName)
		{
			return false;
		}

		[NativeThrows]
		private static bool GetKeyInt(KeyCode key)
		{
			return false;
		}

		[NativeThrows]
		private static bool GetKeyUpInt(KeyCode key)
		{
			return false;
		}

		[NativeThrows]
		private static bool GetKeyDownInt(KeyCode key)
		{
			return false;
		}

		[NativeThrows]
		public static bool GetMouseButton(int button)
		{
			return false;
		}

		[NativeThrows]
		public static bool GetMouseButtonDown(int button)
		{
			return false;
		}

		[NativeThrows]
		public static bool GetMouseButtonUp(int button)
		{
			return false;
		}

		[NativeThrows]
		public static Touch GetTouch(int index)
		{
			return default(Touch);
		}

		public static bool GetKey(KeyCode key)
		{
			return false;
		}

		public static bool GetKeyUp(KeyCode key)
		{
			return false;
		}

		public static bool GetKeyDown(KeyCode key)
		{
			return false;
		}

		internal static bool CheckDisabled()
		{
			return false;
		}

		private static void GetTouch_Injected(int index, out Touch ret)
		{
			ret = default(Touch);
		}

		[SpecialName]
		private static void get_mousePosition_Injected(out Vector3 ret)
		{
			ret = default(Vector3);
		}

		[SpecialName]
		private static void set_compositionCursorPos_Injected(ref Vector2 value)
		{
		}

		[SpecialName]
		private static void get_acceleration_Injected(out Vector3 ret)
		{
			ret = default(Vector3);
		}
	}
}
