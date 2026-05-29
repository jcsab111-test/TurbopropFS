namespace UnityEngine.Advertisements
{
	public interface IUnityAdsShowListener
	{
		void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message);

		void OnUnityAdsShowStart(string placementId);

		void OnUnityAdsShowClick(string placementId);

		void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState);
	}
}
