using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace Unity.Collections.LowLevel.Unsafe
{
	[StaticAccessor("UnsafeUtility", StaticAccessorType.DoubleColon)]
	[NativeHeader("Runtime/Export/Unsafe/UnsafeUtility.bindings.h")]
	public static class UnsafeUtility
	{
		private struct AlignOfHelper<T> where T : struct
		{
			public byte dummy;

			public T data;
		}

		[ThreadSafe(ThrowsException = true)]
		public unsafe static void* MallocTracked(long size, int alignment, Allocator allocator, int callstacksToSkip)
		{
			return null;
		}

		[ThreadSafe(ThrowsException = true)]
		public unsafe static void FreeTracked(void* memory, Allocator allocator)
		{
		}

		[ThreadSafe(ThrowsException = true)]
		public unsafe static void MemCpy(void* destination, void* source, long size)
		{
		}

		public static int AlignOf<T>() where T : struct
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static T ReadArrayElement<T>(void* source, int index)
		{
			return default(T);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteArrayElement<T>(void* destination, int index, T value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int SizeOf<T>() where T : struct
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static ref T AsRef<T>(void* ptr) where T : struct
		{
			throw null;
		}
	}
}
