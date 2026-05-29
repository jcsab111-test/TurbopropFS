namespace UnityEngine.Advertisements
{
	public interface IUnityAdsLoadListener
	{
		void OnUnityAdsAdLoaded(string placementId);

		void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message);
	}
}
