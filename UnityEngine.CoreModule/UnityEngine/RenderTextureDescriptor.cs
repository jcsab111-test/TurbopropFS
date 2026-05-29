using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace UnityEngine
{
	public struct RenderTextureDescriptor
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int _003CmipCount_003Ek__BackingField;

		private GraphicsFormat _graphicsFormat;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private GraphicsFormat _003CstencilFormat_003Ek__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private ShadowSamplingMode _003CshadowSamplingMode_003Ek__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private VRTextureUsage _003CvrUsage_003Ek__BackingField;

		private RenderTextureCreationFlags _flags;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private RenderTextureMemoryless _003Cmemoryless_003Ek__BackingField;

		public int width { get; }

		public int height { get; }

		public int msaaSamples { get; }

		public int volumeDepth { get; }

		public GraphicsFormat graphicsFormat => default(GraphicsFormat);

		public GraphicsFormat depthStencilFormat { get; }

		public TextureDimension dimension { get; }
	}
}
