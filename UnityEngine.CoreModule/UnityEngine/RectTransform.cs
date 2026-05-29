using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[NativeClass("UI::RectTransform")]
	[NativeHeader("Runtime/Transform/RectTransform.h")]
	public sealed class RectTransform : Transform
	{
		public delegate void ReapplyDrivenProperties(RectTransform driven);

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static ReapplyDrivenProperties reapplyDrivenProperties;

		[RequiredByNativeCode]
		internal static void SendReapplyDrivenProperties(RectTransform driven)
		{
		}
	}
}
