using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
	[NativeHeader("Runtime/Graphics/Renderer.h")]
	[RequireComponent(typeof(Transform))]
	[UsedByNativeCode]
	public class Renderer : Component
	{
		public Bounds bounds
		{
			[FreeFunction(Name = "RendererScripting::GetWorldBounds", HasExplicitThis = true)]
			get
			{
				return default(Bounds);
			}
		}

		public bool enabled
		{
			set
			{
			}
		}

		public ShadowCastingMode shadowCastingMode
		{
			get
			{
				return default(ShadowCastingMode);
			}
			set
			{
			}
		}

		public bool receiveShadows
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public LightProbeUsage lightProbeUsage
		{
			get
			{
				return default(LightProbeUsage);
			}
			set
			{
			}
		}

		public ReflectionProbeUsage reflectionProbeUsage
		{
			get
			{
				return default(ReflectionProbeUsage);
			}
			set
			{
			}
		}

		public Material material => null;

		public Material sharedMaterial
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Material[] sharedMaterials
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[FreeFunction(Name = "RendererScripting::GetMaterial", HasExplicitThis = true)]
		private Material GetMaterial()
		{
			return null;
		}

		[FreeFunction(Name = "RendererScripting::GetSharedMaterial", HasExplicitThis = true)]
		private Material GetSharedMaterial()
		{
			return null;
		}

		[FreeFunction(Name = "RendererScripting::SetMaterial", HasExplicitThis = true)]
		private void SetMaterial(Material m)
		{
		}

		[FreeFunction(Name = "RendererScripting::SetMaterialArray", HasExplicitThis = true)]
		private void SetMaterialArray([NotNull("ArgumentNullException")] Material[] m, int length)
		{
		}

		private void SetMaterialArray(Material[] m)
		{
		}

		[NativeName("GetMaterialArray")]
		private Material[] GetSharedMaterialArray()
		{
			return null;
		}

		[SpecialName]
		private void get_bounds_Injected(out Bounds ret)
		{
			ret = default(Bounds);
		}
	}
}
