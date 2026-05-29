using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[UsedByNativeCode]
	[NativeHeader("Runtime/Graphics/Texture.h")]
	[NativeHeader("Runtime/Streaming/TextureStreamingManager.h")]
	public class Texture : Object
	{
		public static readonly int GenerateAllMips;

		public virtual int width
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public virtual int height
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public virtual bool isReadable => false;

		public TextureWrapMode wrapMode
		{
			set
			{
			}
		}

		public FilterMode filterMode
		{
			set
			{
			}
		}

		public int anisoLevel
		{
			set
			{
			}
		}

		protected Texture()
		{
		}

		private int GetDataWidth()
		{
			return 0;
		}

		private int GetDataHeight()
		{
			return 0;
		}

		internal TextureColorSpace GetTextureColorSpace(bool linear)
		{
			return default(TextureColorSpace);
		}

		internal TextureColorSpace GetTextureColorSpace(GraphicsFormat format)
		{
			return default(TextureColorSpace);
		}

		internal bool ValidateFormat(TextureFormat format)
		{
			return false;
		}

		internal bool ValidateFormat(GraphicsFormat format, FormatUsage usage)
		{
			return false;
		}

		internal UnityException CreateNonReadableException(Texture t)
		{
			return null;
		}
	}
}
