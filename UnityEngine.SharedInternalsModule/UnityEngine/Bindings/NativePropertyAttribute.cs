using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.Bindings
{
	[VisibleToOtherModules]
	[AttributeUsage(AttributeTargets.Property)]
	internal class NativePropertyAttribute : NativeMethodAttribute
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private TargetType _003CTargetType_003Ek__BackingField;

		public TargetType TargetType
		{
			[CompilerGenerated]
			set
			{
				_003CTargetType_003Ek__BackingField = value;
			}
		}

		public NativePropertyAttribute()
		{
		}

		public NativePropertyAttribute(string name)
		{
		}

		public NativePropertyAttribute(string name, bool isFree, TargetType targetType)
		{
		}

		public NativePropertyAttribute(string name, bool isFree, TargetType targetType, bool isThreadSafe)
		{
		}
	}
}
