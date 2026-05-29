using UnityEngine.Advertisements.Platform;

namespace UnityEngine.Advertisements
{
	internal class AndroidShowListener : AndroidJavaProxy
	{
		private const string OBJECT_ID = "com.unity3d.ads.IUnityAdsShowListener";

		private IPlatform m_Platform;

		private IUnityAdsShowListener m_ManagedListener;

		public AndroidShowListener(IPlatform platform, IUnityAdsShowListener showListener)
			: base((string)null)
		{
		}

		public void onUnityAdsShowFailure(string placementId, AndroidJavaObject error, string message)
		{
		}

		public void onUnityAdsShowStart(string placementId)
		{
		}

		public void onUnityAdsShowClick(string placementId)
		{
		}

		public void onUnityAdsShowComplete(string placementId, AndroidJavaObject state)
		{
		}
	}
}
