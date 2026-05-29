using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[NativeHeader("Modules/TextRendering/Public/Font.h")]
	[NativeHeader("Modules/TextRendering/Public/FontImpl.h")]
	[StaticAccessor("TextRenderingPrivate", StaticAccessorType.DoubleColon)]
	[NativeClass("TextRendering::Font")]
	public sealed class Font : Object
	{
		public delegate void FontTextureRebuildCallback();

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private FontTextureRebuildCallback m_FontTextureRebuildCallback;

		public Material material => null;

		public string[] fontNames => null;

		public static event Action<Font> textureRebuilt
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[RequiredByNativeCode]
		internal static void InvokeTextureRebuilt_Internal(Font font)
		{
		}

		private static void Internal_CreateFont([Writable] Font self, string name)
		{
		}

		[FreeFunction("TextRenderingPrivate::GetCharacterInfo", HasExplicitThis = true)]
		public bool GetCharacterInfo(char ch, out CharacterInfo info, [DefaultValue("0")] int size, [DefaultValue("FontStyle.Normal")] FontStyle style)
		{
			info = default(CharacterInfo);
			return false;
		}

		public void RequestCharactersInTexture(string characters, [DefaultValue("0")] int size, [DefaultValue("FontStyle.Normal")] FontStyle style)
		{
		}

		[ExcludeFromDocs]
		public void RequestCharactersInTexture(string characters, int size)
		{
		}
	}
}
