using System.Threading.Tasks;
using UnityEngine;

namespace Unity.Services.Core.Internal
{
	internal class TaskAsyncOperation : AsyncOperationBase
	{
		internal static TaskScheduler Scheduler;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		internal static void SetScheduler()
		{
		}
	}
}
