using UnityEngine.Advertisements.Utilities;

namespace UnityEngine.Advertisements
{
	internal class UnityAdsShowListenerMainDispatch : IUnityAdsShowListener
	{
		private IUnityAdsShowListener m_ShowListener;

		private IUnityLifecycleManager m_LifecycleManager;

		public UnityAdsShowListenerMainDispatch(IUnityAdsShowListener showListener, IUnityLifecycleManager lifecycleManager)
		{
		}

		public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
		{
		}

		public void OnUnityAdsShowStart(string placementId)
		{
		}

		public void OnUnityAdsShowClick(string placementId)
		{
		}

		public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
		{
		}
	}
}
