using System.Runtime.CompilerServices;
using UnityEngine.Events;

namespace UnityEngine.Advertisements.Utilities
{
	internal class ApplicationQuit : MonoBehaviour
	{
		public event UnityAction OnApplicationQuitEventHandler
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void OnApplicationQuit()
		{
		}
	}
}
