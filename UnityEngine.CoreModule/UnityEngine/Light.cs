using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	[NativeHeader("Runtime/Export/Graphics/Light.bindings.h")]
	[NativeHeader("Runtime/Camera/Light.h")]
	[RequireComponent(typeof(Transform))]
	[RequireComponent(typeof(Transform))]
	public sealed class Light : Behaviour
	{
		private int m_BakedIndex;

		[NativeProperty("LightType")]
		public LightType type => default(LightType);

		public float spotAngle => 0f;

		public Color color
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public float colorTemperature => 0f;

		public bool useColorTemperature => false;

		public float intensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bounceIntensity => 0f;

		public float range
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public LightBakingOutput bakingOutput => default(LightBakingOutput);

		public LightShadows shadows
		{
			[NativeMethod("GetShadowType")]
			get
			{
				return default(LightShadows);
			}
		}

		public float shadowStrength
		{
			get
			{
				return 0f;
			}
			[FreeFunction("Light_Bindings::SetShadowStrength", HasExplicitThis = true)]
			set
			{
			}
		}

		public float cookieSize => 0f;

		public Texture cookie => null;

		public LightRenderMode renderMode
		{
			get
			{
				return default(LightRenderMode);
			}
			[FreeFunction("Light_Bindings::SetRenderMode", HasExplicitThis = true, ThrowsException = true)]
			set
			{
			}
		}

		[SpecialName]
		private void get_color_Injected(out Color ret)
		{
			ret = default(Color);
		}

		[SpecialName]
		private void set_color_Injected(ref Color value)
		{
		}

		[SpecialName]
		private void get_bakingOutput_Injected(out LightBakingOutput ret)
		{
			ret = default(LightBakingOutput);
		}
	}
}
