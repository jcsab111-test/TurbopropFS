using System.Collections.Generic;

namespace System
{
	public static class AppContext
	{
		[Flags]
		private enum SwitchValueState
		{
			HasFalseValue = 1,
			HasTrueValue = 2,
			HasLookedForOverride = 4,
			UnknownValue = 8
		}

		private static readonly Dictionary<string, SwitchValueState> s_switchMap;

		private static bool s_defaultsInitialized;

		private static void InitializeDefaultSwitchValues()
		{
		}

		public static bool TryGetSwitch(string switchName, out bool isEnabled)
		{
			isEnabled = default(bool);
			return false;
		}
	}
}
