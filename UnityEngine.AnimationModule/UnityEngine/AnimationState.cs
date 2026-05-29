using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[UsedByNativeCode]
	[NativeHeader("Modules/Animation/AnimationState.h")]
	public sealed class AnimationState : TrackedReference
	{
		public bool enabled => false;

		public float time
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float normalizedTime
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float speed
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float length => 0f;

		public int layer
		{
			set
			{
			}
		}

		public AnimationClip clip => null;

		public string name => null;
	}
}
