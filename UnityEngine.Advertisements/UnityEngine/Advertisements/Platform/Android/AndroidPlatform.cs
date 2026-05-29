namespace UnityEngine.Advertisements.Platform.Android
{
	internal class AndroidPlatform : INativePlatform
	{
		private const string ADS_BASE_CLASS = "com.unity3d.ads.UnityAds";

		private const string ADS_METADATA_CLASS = "com.unity3d.ads.metadata.MetaData";

		private const string UNITY_PLAYER_CLASS = "com.unity3d.player.UnityPlayer";

		private const string LOAD_OPTIONS_CLASS = "com.unity3d.ads.UnityAdsLoadOptions";

		private const string SHOW_OPTIONS_CLASS = "com.unity3d.ads.UnityAdsShowOptions";

		private IPlatform m_Platform;

		private AndroidJavaObject m_CurrentActivity;

		private AndroidJavaClass m_UnityAds;

		public void SetupPlatform(IPlatform platform)
		{
		}

		public void Initialize(string gameId, bool testMode, IUnityAdsInitializationListener initializationListener)
		{
		}

		public void Load(string placementId, LoadOptions loadOptions, IUnityAdsLoadListener loadListener)
		{
		}

		public void Show(string placementId, string objectId, IUnityAdsShowListener showListener)
		{
		}

		public void SetMetaData(MetaData metaData)
		{
		}

		public bool GetDebugMode()
		{
			return false;
		}

		public void SetDebugMode(bool debugMode)
		{
		}

		public string GetVersion()
		{
			return null;
		}

		public bool IsInitialized()
		{
			return false;
		}

		public static AndroidJavaObject GetCurrentAndroidActivity()
		{
			return null;
		}
	}
}
