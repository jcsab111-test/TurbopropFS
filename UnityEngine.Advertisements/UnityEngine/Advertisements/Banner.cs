using UnityEngine.Advertisements.Utilities;

namespace UnityEngine.Advertisements
{
	internal class Banner : IBanner
	{
		private INativeBanner m_NativeBanner;

		public IUnityLifecycleManager UnityLifecycleManager { get; }

		public bool IsLoaded => false;

		public bool ShowAfterLoad { get; set; }

		public Banner(INativeBanner nativeBanner, IUnityLifecycleManager unityLifecycleManager)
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

		public void UnityAdsBannerDidShow(string placementId, BannerOptions bannerOptions)
		{
		}

		public void UnityAdsBannerDidHide(string placementId, BannerOptions bannerOptions)
		{
		}

		public void UnityAdsBannerClick(string placementId, BannerOptions bannerOptions)
		{
		}

		public void UnityAdsBannerDidLoad(string placementId, BannerLoadOptions bannerOptions)
		{
		}

		public void UnityAdsBannerDidError(string message, BannerLoadOptions bannerOptions)
		{
		}
	}
}
