using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Internal;

namespace Unity.Collections
{
	[DebuggerDisplay("Length = {m_Length}")]
	[NativeContainerSupportsDeallocateOnJobCompletion]
	[DebuggerTypeProxy(typeof(NativeArrayDebugView<>))]
	[NativeContainerSupportsDeferredConvertListToArray]
	[NativeContainerSupportsMinMaxWriteRestriction]
	[NativeContainer]
	public struct NativeArray<T> : IDisposable, IEnumerable<T>, IEnumerable, IEquatable<NativeArray<T>> where T : struct
	{
		[ExcludeFromDocs]
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			private NativeArray<T> m_Array;

			private int m_Index;

			private T value;

			public T Current
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return default(T);
				}
			}

			object IEnumerator.Current
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return null;
				}
			}

			public Enumerator(ref NativeArray<T> array)
			{
				m_Array = default(NativeArray<T>);
				m_Index = 0;
				value = default(T);
			}

			public void Dispose()
			{
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}
		}

		[NativeContainerIsReadOnly]
		[NativeContainer]
		[DebuggerTypeProxy(typeof(NativeArrayReadOnlyDebugView<>))]
		[DebuggerDisplay("Length = {Length}")]
		public struct ReadOnly : IEnumerable<T>, IEnumerable
		{
			[ExcludeFromDocs]
			public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
			{
				private ReadOnly m_Array;

				private int m_Index;

				private T value;

				public T Current
				{
					[MethodImpl(MethodImplOptions.AggressiveInlining)]
					get
					{
						return default(T);
					}
				}

				object IEnumerator.Current => null;

				public Enumerator(in ReadOnly array)
				{
					m_Array = default(ReadOnly);
					m_Index = 0;
					value = default(T);
				}

				public void Dispose()
				{
				}

				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public bool MoveNext()
				{
					return false;
				}

				public void Reset()
				{
				}
			}

			[NativeDisableUnsafePtrRestriction]
			internal unsafe void* m_Buffer;

			internal int m_Length;

			public int Length
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return 0;
				}
			}

			public T this[int index]
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return default(T);
				}
			}

			internal unsafe ReadOnly(void* buffer, int length)
			{
				m_Buffer = null;
				m_Length = 0;
			}

			public Enumerator GetEnumerator()
			{
				return default(Enumerator);
			}

			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[NativeDisableUnsafePtrRestriction]
		internal unsafe void* m_Buffer;

		internal int m_Length;

		internal Allocator m_AllocatorLabel;

		public int Length
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public int this[int index]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[WriteAccessRequired]
			set
			{
			}
		}

		public bool IsCreated
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return false;
			}
		}

		public unsafe NativeArray(T[] array, Allocator allocator)
		{
			m_Buffer = null;
			m_Length = 0;
			m_AllocatorLabel = default(Allocator);
		}

		private static void Allocate(int length, Allocator allocator, out NativeArray<T> array)
		{
			array = default(NativeArray<T>);
		}

		[WriteAccessRequired]
		public void Dispose()
		{
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public bool Equals(NativeArray<T> other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static void Copy(T[] src, NativeArray<T> dst)
		{
		}

		private static void CopySafe(T[] src, int srcIndex, NativeArray<T> dst, int dstIndex, int length)
		{
		}

		public ReadOnly AsReadOnly()
		{
			return default(ReadOnly);
		}
	}
}
