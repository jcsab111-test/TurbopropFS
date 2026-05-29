namespace UnityEngine.Advertisements
{
	internal class AndroidInitializationListener : AndroidJavaProxy
	{
		private const string CLASS_REFERENCE = "com.unity3d.ads.IUnityAdsInitializationListener";

		private IUnityAdsInitializationListener m_ManagedListener;

		public AndroidInitializationListener(IUnityAdsInitializationListener initializationListener)
			: base((string)null)
		{
		}

		public void onInitializationComplete()
		{
		}

		public void onInitializationFailed(AndroidJavaObject error, string message)
		{
		}
	}
}
