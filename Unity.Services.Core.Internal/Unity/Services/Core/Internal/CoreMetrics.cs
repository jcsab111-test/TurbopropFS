using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Services.Core.Telemetry.Internal;

namespace Unity.Services.Core.Internal
{
	internal class CoreMetrics
	{
		[CompilerGenerated]
		private readonly IDictionary<Type, IMetrics> _003CAllPackageMetrics_003Ek__BackingField;

		public static CoreMetrics Instance { get; internal set; }
	}
}
