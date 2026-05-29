using System.Collections.Generic;
using UnityEngine.Bindings;

namespace UnityEngine
{
	[NativeHeader("Runtime/Camera/LightProbeProxyVolume.h")]
	[NativeHeader("Runtime/Misc/PlayerSettings.h")]
	[NativeHeader("Runtime/Shaders/ComputeShader.h")]
	[NativeHeader("Runtime/Graphics/CopyTexture.h")]
	[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
	[NativeHeader("Runtime/Graphics/ColorGamut.h")]
	public class Graphics
	{
		internal static readonly int kMaxDrawMeshInstanceCount;

		internal static Dictionary<int, RenderInstancedDataLayout> s_RenderInstancedDataLayouts;

		[FreeFunction("GraphicsScripting::GetMaxDrawMeshInstanceCount", IsThreadSafe = true)]
		private static int Internal_GetMaxDrawMeshInstanceCount()
		{
			return 0;
		}

		[VisibleToOtherModules(new string[] { "UnityEngine.IMGUIModule" })]
		[FreeFunction("GraphicsScripting::DrawTexture")]
		internal static void Internal_DrawTexture(ref Internal_DrawTextureArguments args)
		{
		}
	}
}
