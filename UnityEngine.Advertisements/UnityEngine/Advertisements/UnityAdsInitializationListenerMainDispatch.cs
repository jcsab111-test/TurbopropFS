using UnityEngine.Advertisements.Utilities;

namespace UnityEngine.Advertisements
{
	internal class UnityAdsInitializationListenerMainDispatch : IUnityAdsInitializationListener
	{
		private IUnityAdsInitializationListener m_InitializationListener;

		private IUnityLifecycleManager m_LifecycleManager;

		public UnityAdsInitializationListenerMainDispatch(IUnityAdsInitializationListener initializationListener, IUnityLifecycleManager lifecycleManager)
		{
		}

		public void OnInitializationComplete()
		{
		}

		public void OnInitializationFailed(UnityAdsInitializationError error, string message)
		{
		}
	}
}
