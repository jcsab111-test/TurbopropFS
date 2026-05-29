using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace GoogleMobileAds.Ump.Api
{
	public class FormError
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int _003CErrorCode_003Ek__BackingField;

		private int ErrorCode
		{
			[CompilerGenerated]
			set
			{
				_003CErrorCode_003Ek__BackingField = value;
			}
		}

		public string Message { get; private set; }

		internal FormError(int errorCode, string message)
		{
		}
	}
}
