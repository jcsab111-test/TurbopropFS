using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[RequiredByNativeCode]
	[RequireComponent(typeof(Transform))]
	[NativeHeader("Modules/Physics/Collider.h")]
	public class Collider : Component
	{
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

		public Rigidbody attachedRigidbody
		{
			[NativeMethod("GetRigidbody")]
			get
			{
				return null;
			}
		}

		public bool isTrigger
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Bounds bounds => default(Bounds);

		[NativeMethod("Material")]
		public PhysicMaterial sharedMaterial
		{
			set
			{
			}
		}

		public Vector3 ClosestPoint(Vector3 position)
		{
			return default(Vector3);
		}

		[NativeName("ClosestPointOnBounds")]
		private void Internal_ClosestPointOnBounds(Vector3 point, ref Vector3 outPos, ref float distance)
		{
		}

		public Vector3 ClosestPointOnBounds(Vector3 position)
		{
			return default(Vector3);
		}

		private void ClosestPoint_Injected(ref Vector3 position, out Vector3 ret)
		{
			ret = default(Vector3);
		}

		[SpecialName]
		private void get_bounds_Injected(out Bounds ret)
		{
			ret = default(Bounds);
		}

		private void Internal_ClosestPointOnBounds_Injected(ref Vector3 point, ref Vector3 outPos, ref float distance)
		{
		}
	}
}
