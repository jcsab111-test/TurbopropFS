using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

[Serializable]
public sealed class ArrayR<T> : IEnumerable<T>, IEnumerable
{
	public enum Occurence
	{
		All = 0,
		FirstOnly = 1,
		LastOnly = 2
	}

	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__49 : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private T _003C_003E2__current;

		public ArrayR<T> _003C_003E4__this;

		private int _003Ci_003E5__2;

		T IEnumerator<T>.Current
		{
			[DebuggerHidden]
			get
			{
				return default(T);
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetEnumerator_003Ed__49(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	private T[] data;

	private int count;

	private int increment;

	private int decrement;

	public const int DefaultIncrement = 2;

	public int Count => 0;

	public int Increment
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int Capacity => 0;

	public T LastElement
	{
		get
		{
			return default(T);
		}
		set
		{
		}
	}

	public T this[int i]
	{
		get
		{
			return default(T);
		}
		set
		{
		}
	}

	public ArrayR(int initialCount)
	{
	}

	public ArrayR(int initialCount, int increment)
	{
	}

	public ArrayR(ArrayR<T> src)
	{
	}

	public ArrayR(T[] src, int increment)
	{
	}

	public void Add(T newElement)
	{
	}

	public void Insert(T newElement, int index)
	{
	}

	public void RemAt(int index)
	{
	}

	public void RemUntil(int index)
	{
	}

	public void RemLast(int numElements)
	{
	}

	public void ReplaceWithLast(int index, bool decreaseCapacity = true)
	{
	}

	public bool ReplaceWithLastByValue(T element)
	{
		return false;
	}

	public int RemByValue(T element, Occurence occ)
	{
		return 0;
	}

	public int FindByValue(T element)
	{
		return 0;
	}

	public int FindByPredicate(Predicate<T> match)
	{
		return 0;
	}

	public int GetPrevIndex(int index)
	{
		return 0;
	}

	public int GetNextIndex(int index)
	{
		return 0;
	}

	public void ClearCount()
	{
	}

	public void Clear(bool resize = true, bool zeroAll = true)
	{
	}

	public void Clear(int resizeIfCountBiggerThan, bool zeroAll = true)
	{
	}

	public void ZeroAll(bool onlyUpToCount = false)
	{
	}

	public void TrimCapacity()
	{
	}

	public void ResetCount(int newCount)
	{
	}

	public void Resize(int newCount)
	{
	}

	public T[] GetData(bool trim)
	{
		return null;
	}

	public T[] GetDataCopy()
	{
		return null;
	}

	public void SetData(T[] src, bool asCopy = true)
	{
	}

	public void MoveChunkToBegining(int size)
	{
	}

	public void MoveChunkToEnd(int size)
	{
	}

	private void IncreaseCapacity()
	{
	}

	private void DecreaseCapacity()
	{
	}

	[IteratorStateMachine(typeof(ArrayR<>._003CGetEnumerator_003Ed__49))]
	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
