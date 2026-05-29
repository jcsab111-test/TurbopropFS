using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	[NativeHeader("Runtime/Graphics/ScreenManager.h")]
	[StaticAccessor("GetScreenManager()", StaticAccessorType.Dot)]
	[NativeHeader("Runtime/Graphics/WindowLayout.h")]
	[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
	public sealed class Screen
	{
		public static int width
		{
			[NativeMethod(Name = "GetWidth", IsThreadSafe = true)]
			get
			{
				return 0;
			}
		}

		public static int height
		{
			[NativeMethod(Name = "GetHeight", IsThreadSafe = true)]
			get
			{
				return 0;
			}
		}

		public static float dpi
		{
			[NativeName("GetDPI")]
			get
			{
				return 0f;
			}
		}

		[NativeProperty("ScreenTimeout")]
		public static int sleepTimeout
		{
			set
			{
			}
		}

		public static Rect safeArea => default(Rect);

		[SpecialName]
		private static void get_safeArea_Injected(out Rect ret)
		{
			ret = default(Rect);
		}
	}
}
