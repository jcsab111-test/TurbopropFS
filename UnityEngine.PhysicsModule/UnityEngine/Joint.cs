using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	[RequireComponent(typeof(Rigidbody))]
	[NativeHeader("Modules/Physics/Joint.h")]
	[NativeClass("Unity::Joint")]
	public class Joint : Component
	{
		public Rigidbody connectedBody
		{
			set
			{
			}
		}

		public Vector3 axis
		{
			set
			{
			}
		}

		public Vector3 anchor
		{
			set
			{
			}
		}

		public Vector3 connectedAnchor
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		public bool autoConfigureConnectedAnchor
		{
			set
			{
			}
		}

		public bool enableCollision
		{
			set
			{
			}
		}

		public bool enablePreprocessing
		{
			set
			{
			}
		}

		[SpecialName]
		private void set_axis_Injected(ref Vector3 value)
		{
		}

		[SpecialName]
		private void set_anchor_Injected(ref Vector3 value)
		{
		}

		[SpecialName]
		private void get_connectedAnchor_Injected(out Vector3 ret)
		{
			ret = default(Vector3);
		}

		[SpecialName]
		private void set_connectedAnchor_Injected(ref Vector3 value)
		{
		}
	}
}
