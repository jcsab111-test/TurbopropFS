using System.Collections;
using UnityEngine.Bindings;
using UnityEngine.Internal;

namespace UnityEngine
{
	[NativeHeader("Modules/Animation/Animation.h")]
	public sealed class Animation : Behaviour, IEnumerable
	{
		private sealed class Enumerator : IEnumerator
		{
			private Animation m_Outer;

			private int m_CurrentIndex;

			public object Current => null;

			internal Enumerator(Animation outer)
			{
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}
		}

		public AnimationClip clip => null;

		public bool isPlaying
		{
			[NativeName("IsPlaying")]
			get
			{
				return false;
			}
		}

		public AnimationState this[string name] => null;

		public void Stop(string name)
		{
		}

		[NativeName("Stop")]
		private void StopNamed(string name)
		{
		}

		public void Sample()
		{
		}

		public bool IsPlaying(string name)
		{
			return false;
		}

		[ExcludeFromDocs]
		public bool Play()
		{
			return false;
		}

		public bool Play([DefaultValue("PlayMode.StopSameLayer")] PlayMode mode)
		{
			return false;
		}

		[NativeName("Play")]
		private bool PlayDefaultAnimation(PlayMode mode)
		{
			return false;
		}

		[ExcludeFromDocs]
		public bool Play(string animation)
		{
			return false;
		}

		public bool Play(string animation, [DefaultValue("PlayMode.StopSameLayer")] PlayMode mode)
		{
			return false;
		}

		public IEnumerator GetEnumerator()
		{
			return null;
		}

		[FreeFunction("AnimationBindings::GetState", HasExplicitThis = true)]
		internal AnimationState GetState(string name)
		{
			return null;
		}

		[FreeFunction("AnimationBindings::GetStateAtIndex", HasExplicitThis = true, ThrowsException = true)]
		internal AnimationState GetStateAtIndex(int index)
		{
			return null;
		}

		[NativeName("GetAnimationStateCount")]
		internal int GetStateCount()
		{
			return 0;
		}
	}
}
