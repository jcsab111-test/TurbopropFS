using System;

namespace UnityEngine.Advertisements.Events
{
	internal class FinishEventArgs : EventArgs
	{
		public string placementId { get; }

		public ShowResult showResult { get; }

		public FinishEventArgs(string placementId, ShowResult showResult)
		{
		}
	}
}
