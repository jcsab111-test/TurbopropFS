using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	[NativeClass("Unity::ConfigurableJoint")]
	[NativeHeader("Modules/Physics/ConfigurableJoint.h")]
	public class ConfigurableJoint : Joint
	{
		public Vector3 secondaryAxis
		{
			set
			{
			}
		}

		public ConfigurableJointMotion xMotion
		{
			set
			{
			}
		}

		public ConfigurableJointMotion yMotion
		{
			set
			{
			}
		}

		public ConfigurableJointMotion zMotion
		{
			set
			{
			}
		}

		public ConfigurableJointMotion angularXMotion
		{
			set
			{
			}
		}

		public ConfigurableJointMotion angularYMotion
		{
			set
			{
			}
		}

		public ConfigurableJointMotion angularZMotion
		{
			set
			{
			}
		}

		public SoftJointLimitSpring linearLimitSpring
		{
			set
			{
			}
		}

		public SoftJointLimitSpring angularXLimitSpring
		{
			set
			{
			}
		}

		public SoftJointLimitSpring angularYZLimitSpring
		{
			set
			{
			}
		}

		public SoftJointLimit linearLimit
		{
			get
			{
				return default(SoftJointLimit);
			}
			set
			{
			}
		}

		public SoftJointLimit lowAngularXLimit
		{
			set
			{
			}
		}

		public SoftJointLimit highAngularXLimit
		{
			set
			{
			}
		}

		public SoftJointLimit angularZLimit
		{
			set
			{
			}
		}

		[SpecialName]
		private void set_secondaryAxis_Injected(ref Vector3 value)
		{
		}

		[SpecialName]
		private void set_linearLimitSpring_Injected(ref SoftJointLimitSpring value)
		{
		}

		[SpecialName]
		private void set_angularXLimitSpring_Injected(ref SoftJointLimitSpring value)
		{
		}

		[SpecialName]
		private void set_angularYZLimitSpring_Injected(ref SoftJointLimitSpring value)
		{
		}

		[SpecialName]
		private void get_linearLimit_Injected(out SoftJointLimit ret)
		{
			ret = default(SoftJointLimit);
		}

		[SpecialName]
		private void set_linearLimit_Injected(ref SoftJointLimit value)
		{
		}

		[SpecialName]
		private void set_lowAngularXLimit_Injected(ref SoftJointLimit value)
		{
		}

		[SpecialName]
		private void set_highAngularXLimit_Injected(ref SoftJointLimit value)
		{
		}

		[SpecialName]
		private void set_angularZLimit_Injected(ref SoftJointLimit value)
		{
		}
	}
}
