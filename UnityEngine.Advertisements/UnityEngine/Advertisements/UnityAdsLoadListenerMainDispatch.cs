using UnityEngine.Advertisements.Utilities;

namespace UnityEngine.Advertisements
{
	internal class UnityAdsLoadListenerMainDispatch : IUnityAdsLoadListener
	{
		private IUnityAdsLoadListener m_LoadListener;

		private IUnityLifecycleManager m_LifecycleManager;

		public UnityAdsLoadListenerMainDispatch(IUnityAdsLoadListener loadListener, IUnityLifecycleManager lifecycleManager)
		{
		}

		public void OnUnityAdsAdLoaded(string placementId)
		{
		}

		public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
		{
		}
	}
}
