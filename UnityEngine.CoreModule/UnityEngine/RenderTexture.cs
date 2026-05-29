using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[NativeHeader("Runtime/Graphics/RenderTexture.h")]
	[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
	[NativeHeader("Runtime/Graphics/RenderBufferManager.h")]
	[NativeHeader("Runtime/Camera/Camera.h")]
	[UsedByNativeCode]
	public class RenderTexture : Texture
	{
		public override int width
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public override int height
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public GraphicsFormat graphicsFormat
		{
			set
			{
			}
		}

		public GraphicsFormat depthStencilFormat
		{
			set
			{
			}
		}

		public bool autoGenerateMips
		{
			set
			{
			}
		}

		public int antiAliasing
		{
			set
			{
			}
		}

		public bool isPowerOfTwo
		{
			set
			{
			}
		}

		public static RenderTexture active
		{
			set
			{
			}
		}

		public RenderTextureDescriptor descriptor => default(RenderTextureDescriptor);

		[NativeName("SetColorFormat")]
		private void SetColorFormat(GraphicsFormat format)
		{
		}

		[FreeFunction("RenderTextureScripting::SetActive")]
		private static void SetActive(RenderTexture rt)
		{
		}

		private void SetMipMapCount(int count)
		{
		}

		internal void SetSRGBReadWrite(bool srgb)
		{
		}

		[FreeFunction("RenderTextureScripting::Create")]
		private static void Internal_Create([Writable] RenderTexture rt)
		{
		}

		[NativeName("SetRenderTextureDescFromScript")]
		private void SetRenderTextureDescriptor(RenderTextureDescriptor desc)
		{
		}

		[NativeName("GetRenderTextureDesc")]
		private RenderTextureDescriptor GetDescriptor()
		{
			return default(RenderTextureDescriptor);
		}

		[RequiredByNativeCode]
		protected internal RenderTexture()
		{
		}

		public RenderTexture(RenderTextureDescriptor desc)
		{
		}

		public RenderTexture(RenderTexture textureToCopy)
		{
		}

		[ExcludeFromDocs]
		public RenderTexture(int width, int height, int depth, DefaultFormat format)
		{
		}

		[ExcludeFromDocs]
		public RenderTexture(int width, int height, int depth, GraphicsFormat format)
		{
		}

		[ExcludeFromDocs]
		public RenderTexture(int width, int height, int depth, GraphicsFormat format, int mipCount)
		{
		}

		[ExcludeFromDocs]
		public RenderTexture(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat, int mipCount)
		{
		}

		[ExcludeFromDocs]
		public RenderTexture(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat)
		{
		}

		public RenderTexture(int width, int height, int depth, [DefaultValue("RenderTextureFormat.Default")] RenderTextureFormat format, [DefaultValue("RenderTextureReadWrite.Default")] RenderTextureReadWrite readWrite)
		{
		}

		[ExcludeFromDocs]
		public RenderTexture(int width, int height, int depth, RenderTextureFormat format)
		{
		}

		[ExcludeFromDocs]
		public RenderTexture(int width, int height, int depth)
		{
		}

		[ExcludeFromDocs]
		public RenderTexture(int width, int height, int depth, RenderTextureFormat format, int mipCount)
		{
		}

		private void Initialize(int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite, int mipCount)
		{
		}

		internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, GraphicsFormat colorFormat)
		{
			return default(GraphicsFormat);
		}

		internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, RenderTextureFormat format)
		{
			return default(GraphicsFormat);
		}

		internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, DefaultFormat format)
		{
			return default(GraphicsFormat);
		}

		internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, bool requestedShadowMap)
		{
			return default(GraphicsFormat);
		}

		private static void ValidateRenderTextureDesc(RenderTextureDescriptor desc)
		{
		}

		internal static GraphicsFormat GetDefaultColorFormat(DefaultFormat format)
		{
			return default(GraphicsFormat);
		}

		internal static GraphicsFormat GetDefaultDepthStencilFormat(DefaultFormat format, int depth)
		{
			return default(GraphicsFormat);
		}

		internal static GraphicsFormat GetCompatibleFormat(RenderTextureFormat renderTextureFormat, RenderTextureReadWrite readWrite)
		{
			return default(GraphicsFormat);
		}

		private void SetRenderTextureDescriptor_Injected(ref RenderTextureDescriptor desc)
		{
		}

		private void GetDescriptor_Injected(out RenderTextureDescriptor ret)
		{
			ret = default(RenderTextureDescriptor);
		}
	}
}
