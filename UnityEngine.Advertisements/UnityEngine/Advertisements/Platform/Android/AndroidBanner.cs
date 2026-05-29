namespace UnityEngine.Advertisements.Platform.Android
{
	internal class AndroidBanner : AndroidJavaProxy, INativeBanner
	{
		private IBanner m_Banner;

		private AndroidJavaClass m_BannersClass;

		private AndroidJavaObject m_CurrentActivity;

		private BannerBundle m_BannerBundle;

		private BannerLoadOptions m_BannerLoadOptions;

		private BannerOptions m_BannerShowOptions;

		private bool m_ListenerIsSet;

		public bool IsLoaded => false;

		public AndroidBanner()
			: base((string)null)
		{
		}

		public void SetupBanner(IBanner banner)
		{
		}

		public void Load(string placementId, BannerLoadOptions loadOptions)
		{
		}

		public void Show(string placementId, BannerOptions showOptions)
		{
		}

		public void Hide(bool destroy = false)
		{
		}

		public void SetPosition(BannerPosition position)
		{
		}

		private void onUnityBannerShow(string placementId)
		{
		}

		private void onUnityBannerHide(string placementId)
		{
		}

		private void onUnityBannerLoaded(string placementId, AndroidJavaObject view)
		{
		}

		private void onUnityBannerUnloaded(string placementId)
		{
		}

		private void onUnityBannerClick(string placementId)
		{
		}

		private void onUnityBannerError(string message)
		{
		}
	}
}
