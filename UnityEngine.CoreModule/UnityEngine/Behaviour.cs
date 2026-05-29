using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[UsedByNativeCode]
	[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
	public class Behaviour : Component
	{
		[RequiredByNativeCode]
		[NativeProperty]
		public bool enabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}
