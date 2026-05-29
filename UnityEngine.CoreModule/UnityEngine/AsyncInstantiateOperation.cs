using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[StructLayout((LayoutKind)0)]
	[NativeHeader("Runtime/GameCode/AsyncInstantiate/AsyncInstantiateOperation.h")]
	[RequiredByNativeCode]
	public class AsyncInstantiateOperation : AsyncOperation
	{
		internal Object[] m_Result;
	}
}
