namespace UnityEngine.Advertisements
{
	internal class AndroidLoadListener : AndroidJavaProxy
	{
		private const string CLASS_REFERENCE = "com.unity3d.ads.IUnityAdsLoadListener";

		private IUnityAdsLoadListener m_ManagedListener;

		public AndroidLoadListener(IUnityAdsLoadListener loadListener)
			: base((string)null)
		{
		}

		public void onUnityAdsAdLoaded(string placementId)
		{
		}

		public void onUnityAdsFailedToLoad(string placementId, AndroidJavaObject error, string message)
		{
		}
	}
}
