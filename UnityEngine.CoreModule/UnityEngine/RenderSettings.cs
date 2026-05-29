using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	[NativeHeader("Runtime/Graphics/QualitySettingsTypes.h")]
	[NativeHeader("Runtime/Camera/RenderSettings.h")]
	[StaticAccessor("GetRenderSettings()", StaticAccessorType.Dot)]
	public sealed class RenderSettings : Object
	{
		public static Color fogColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public static float fogDensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public static Color ambientSkyColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public static Color ambientEquatorColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public static Color ambientGroundColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public static float ambientIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[NativeProperty("AmbientSkyColor")]
		public static Color ambientLight
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		[SpecialName]
		private static void get_fogColor_Injected(out Color ret)
		{
			ret = default(Color);
		}

		[SpecialName]
		private static void set_fogColor_Injected(ref Color value)
		{
		}

		[SpecialName]
		private static void get_ambientSkyColor_Injected(out Color ret)
		{
			ret = default(Color);
		}

		[SpecialName]
		private static void set_ambientSkyColor_Injected(ref Color value)
		{
		}

		[SpecialName]
		private static void get_ambientEquatorColor_Injected(out Color ret)
		{
			ret = default(Color);
		}

		[SpecialName]
		private static void set_ambientEquatorColor_Injected(ref Color value)
		{
		}

		[SpecialName]
		private static void get_ambientGroundColor_Injected(out Color ret)
		{
			ret = default(Color);
		}

		[SpecialName]
		private static void set_ambientGroundColor_Injected(ref Color value)
		{
		}

		[SpecialName]
		private static void get_ambientLight_Injected(out Color ret)
		{
			ret = default(Color);
		}

		[SpecialName]
		private static void set_ambientLight_Injected(ref Color value)
		{
		}
	}
}
