using UnityEngine;
using UnityEngine.Advertisements;

public class AdsFromUnityAds : MonoBehaviour, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
	public string UnityAdsAndroidId;

	public string UnityAdsIOSId;

	[Space(5f)]
	public string IdUnityVideoAd;

	public string IdUnityRewardedAd;

	private AdsSystem parent;

	public bool IsUsable { get; private set; }

	public AdsSystem.AdState VideoAdState { get; private set; }

	public AdsSystem.AdState RewardedAdState { get; private set; }

	public void OneTimeInit(AdsSystem adsSystem)
	{
	}

	public void Init()
	{
	}

	public void OnInitializationComplete()
	{
	}

	public void OnInitializationFailed(UnityAdsInitializationError error, string message)
	{
	}

	public int LoadAd(AdsSystem.AdType adType)
	{
		return 0;
	}

	public void OnUnityAdsAdLoaded(string placementId)
	{
	}

	public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
	{
	}

	public int ShowAd(AdsSystem.AdType adType)
	{
		return 0;
	}

	public void OnUnityAdsShowStart(string placementId)
	{
	}

	public void OnUnityAdsShowClick(string placementId)
	{
	}

	public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
	{
	}

	public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
	{
	}

	private void ChangeAdState(string placementId, AdsSystem.AdState newAdState)
	{
	}
}
