using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace GoogleMobileAds.Api
{
	public class AdapterStatus
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private AdapterState _003CInitializationState_003Ek__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string _003CDescription_003Ek__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int _003CLatency_003Ek__BackingField;

		private AdapterState InitializationState
		{
			[CompilerGenerated]
			set
			{
				_003CInitializationState_003Ek__BackingField = value;
			}
		}

		private string Description
		{
			[CompilerGenerated]
			set
			{
				_003CDescription_003Ek__BackingField = value;
			}
		}

		private int Latency
		{
			[CompilerGenerated]
			set
			{
				_003CLatency_003Ek__BackingField = value;
			}
		}

		internal AdapterStatus(AdapterState state, string description, int latency)
		{
		}
	}
}
