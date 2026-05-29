using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	[NativeHeader("Modules/Physics/CharacterJoint.h")]
	[NativeClass("Unity::CharacterJoint")]
	public class CharacterJoint : Joint
	{
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("TargetRotation not in use for Unity 5 and assumed disabled.", true)]
		public Quaternion targetRotation;

		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("TargetAngularVelocity not in use for Unity 5 and assumed disabled.", true)]
		public Vector3 targetAngularVelocity;

		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("RotationDrive not in use for Unity 5 and assumed disabled.", true)]
		public JointDrive rotationDrive;

		public Vector3 swingAxis
		{
			set
			{
			}
		}

		public SoftJointLimit lowTwistLimit
		{
			set
			{
			}
		}

		public SoftJointLimit highTwistLimit
		{
			set
			{
			}
		}

		public SoftJointLimit swing1Limit
		{
			set
			{
			}
		}

		public SoftJointLimit swing2Limit
		{
			set
			{
			}
		}

		[SpecialName]
		private void set_swingAxis_Injected(ref Vector3 value)
		{
		}

		[SpecialName]
		private void set_lowTwistLimit_Injected(ref SoftJointLimit value)
		{
		}

		[SpecialName]
		private void set_highTwistLimit_Injected(ref SoftJointLimit value)
		{
		}

		[SpecialName]
		private void set_swing1Limit_Injected(ref SoftJointLimit value)
		{
		}

		[SpecialName]
		private void set_swing2Limit_Injected(ref SoftJointLimit value)
		{
		}
	}
}
