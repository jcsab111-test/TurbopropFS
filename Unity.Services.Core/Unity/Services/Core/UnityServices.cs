using System.Collections.Generic;
using System.Threading.Tasks;

namespace Unity.Services.Core
{
	public static class UnityServices
	{
		internal static ExternalUserIdProperty ExternalUserIdProperty;

		public static IUnityServices Instance { get; set; }

		internal static TaskCompletionSource<object> InstantiationCompletion { get; }

		private static Dictionary<string, IUnityServices> s_Services { get; }

		public static string ExternalUserId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal static void ClearServices()
		{
		}
	}
}
