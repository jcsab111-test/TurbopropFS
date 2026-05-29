using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace Unity.IO.Archive
{
	[NativeHeader("Runtime/VirtualFileSystem/ArchiveFileSystem/ArchiveFileHandle.h")]
	[RequiredByNativeCode]
	[StaticAccessor("GetManagedArchiveSystem()", StaticAccessorType.Dot)]
	public static class ArchiveFileInterface
	{
	}
}
