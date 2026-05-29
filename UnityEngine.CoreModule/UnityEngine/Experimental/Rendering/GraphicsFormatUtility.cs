using UnityEngine.Bindings;

namespace UnityEngine.Experimental.Rendering
{
	[NativeHeader("Runtime/Graphics/Format.h")]
	[NativeHeader("Runtime/Graphics/GraphicsFormatUtility.bindings.h")]
	[NativeHeader("Runtime/Graphics/TextureFormat.h")]
	public class GraphicsFormatUtility
	{
		private static readonly GraphicsFormat[] tableNoStencil;

		private static readonly GraphicsFormat[] tableStencil;

		public static GraphicsFormat GetGraphicsFormat(TextureFormat format, bool isSRGB)
		{
			return default(GraphicsFormat);
		}

		[FreeFunction(IsThreadSafe = true)]
		private static GraphicsFormat GetGraphicsFormat_Native_TextureFormat(TextureFormat format, bool isSRGB)
		{
			return default(GraphicsFormat);
		}

		public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, bool isSRGB)
		{
			return default(GraphicsFormat);
		}

		[FreeFunction(IsThreadSafe = false)]
		private static GraphicsFormat GetGraphicsFormat_Native_RenderTextureFormat(RenderTextureFormat format, bool isSRGB)
		{
			return default(GraphicsFormat);
		}

		public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, RenderTextureReadWrite readWrite)
		{
			return default(GraphicsFormat);
		}

		[FreeFunction(IsThreadSafe = true)]
		private static GraphicsFormat GetDepthStencilFormatFromBitsLegacy_Native(int minimumDepthBits)
		{
			return default(GraphicsFormat);
		}

		internal static GraphicsFormat GetDepthStencilFormat(int minimumDepthBits)
		{
			return default(GraphicsFormat);
		}

		public static GraphicsFormat GetDepthStencilFormat(int minimumDepthBits, int minimumStencilBits)
		{
			return default(GraphicsFormat);
		}

		[FreeFunction(IsThreadSafe = true)]
		public static bool IsSRGBFormat(GraphicsFormat format)
		{
			return false;
		}

		[FreeFunction(IsThreadSafe = true)]
		private static bool IsCompressedFormat_Native_TextureFormat(TextureFormat format)
		{
			return false;
		}

		public static bool IsCompressedFormat(TextureFormat format)
		{
			return false;
		}

		[FreeFunction(IsThreadSafe = true)]
		private static bool CanDecompressFormat(GraphicsFormat format, bool wholeImage)
		{
			return false;
		}

		internal static bool CanDecompressFormat(GraphicsFormat format)
		{
			return false;
		}

		[FreeFunction(IsThreadSafe = true)]
		public static bool IsDepthStencilFormat(GraphicsFormat format)
		{
			return false;
		}

		[FreeFunction(IsThreadSafe = true)]
		public static bool IsPVRTCFormat(GraphicsFormat format)
		{
			return false;
		}

		[FreeFunction("IsCompressedCrunchTextureFormat", IsThreadSafe = true)]
		public static bool IsCrunchFormat(TextureFormat format)
		{
			return false;
		}
	}
}
