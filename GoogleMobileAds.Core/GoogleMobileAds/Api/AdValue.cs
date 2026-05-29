using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace GoogleMobileAds.Api
{
	public class AdValue
	{
		public enum PrecisionType
		{
			Unknown = 0,
			Estimated = 1,
			PublisherProvided = 2,
			Precise = 3
		}

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private PrecisionType _003CPrecision_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private long _003CValue_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string _003CCurrencyCode_003Ek__BackingField;

		public PrecisionType Precision
		{
			[CompilerGenerated]
			set
			{
				_003CPrecision_003Ek__BackingField = value;
			}
		}

		public long Value
		{
			[CompilerGenerated]
			set
			{
				_003CValue_003Ek__BackingField = value;
			}
		}

		public string CurrencyCode
		{
			[CompilerGenerated]
			set
			{
				_003CCurrencyCode_003Ek__BackingField = value;
			}
		}
	}
}
