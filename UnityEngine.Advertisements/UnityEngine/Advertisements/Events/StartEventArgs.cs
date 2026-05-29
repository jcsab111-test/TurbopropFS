using System;

namespace UnityEngine.Advertisements.Events
{
	internal class StartEventArgs : EventArgs
	{
		public string placementId { get; }

		public StartEventArgs(string placementId)
		{
		}
	}
}
