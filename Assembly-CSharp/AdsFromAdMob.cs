using GoogleMobileAds.Api;
using UnityEngine;

public class AdsFromAdMob : MonoBehaviour
{
	[Space(3f)]
	public string AndroidStaticId;

	public string AndroidVideoId;

	public string AndroidRewardedId;

	[Space(3f)]
	public string IOSStaticId;

	public string IOSVideoId;

	public string IOSRewardedId;

	private AdsSystem parent;

	private InterstitialAd staticAd;

	private InterstitialAd videoAd;

	private RewardedAd rewardedAd;

	public bool IsUsable { get; private set; }

	public AdsSystem.AdState StaticAdState { get; private set; }

	public AdsSystem.AdState VideoAdState { get; private set; }

	public AdsSystem.AdState RewardedAdState { get; private set; }

	public void OneTimeInit(AdsSystem adsSystem)
	{
	}

	private void Start()
	{
	}

	public void Init()
	{
	}

	public void Cleanup()
	{
	}

	public int LoadAd(AdsSystem.AdType adType)
	{
		return 0;
	}

	private void LoadStaticAd()
	{
	}

	private void LoadVideoAd()
	{
	}

	private void LoadRewardedAd()
	{
	}

	public int ShowAd(AdsSystem.AdType adType)
	{
		return 0;
	}

	private void DestroyStaticAd()
	{
	}

	private void DestroyVideoAd()
	{
	}

	private void DestroyRewardedAd()
	{
	}

	private void RefreshAdsVolume()
	{
	}

	private AdRequest IssueAdMobRequest(AdsSystem.AdType infoAdType)
	{
		return null;
	}
}
