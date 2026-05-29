using System.Collections.Generic;
using UnityEngine;

public class AdsSystem : MonoBehaviour
{
	public enum AdType
	{
		None = 0,
		Static = 1,
		Video = 2,
		Rewarded = 3
	}

	public enum AdState
	{
		Busy = 0,
		CanLoad = 1,
		CanShow = 2
	}

	public enum AdsNetwork
	{
		UnityAds = 0,
		AdMob = 1,
		Undefined = 255
	}

	private enum InitStatus
	{
		NotInit = 0,
		PendingInit = 1,
		Initiated = 2
	}

	private sealed class AdCacheAttempt
	{
		public AdType TypeAd;

		public AdsNetwork AdsNetwork;

		public float Timer;

		public int TimeIndex;

		public AdCacheAttempt(AdType typeAd, AdsNetwork network, float initialTime)
		{
		}

		public void SetToTryAgain(float resetTime = -1f)
		{
		}

		public bool CanTryNow(float dt)
		{
			return false;
		}
	}

	public AdsFromAdMob FromAdMob;

	public AdsFromUnityAds FromUnityAds;

	[Space(8f)]
	public AdsNetwork StartingAdsNetwork;

	public bool RefreshCacheAds;

	public float RetryCacheTime;

	public float CooloffVideosTime;

	[Space(4f)]
	public AdsConsent ConsentFrom;

	[Space(8f)]
	public bool TestMode;

	private UIManager manager;

	private MissionsManager missionMng;

	private InitStatus initStatus;

	private bool usesStandaloneATT;

	private string errorText;

	private int selPackNumWings;

	private int selPackCrtNumAds;

	private int selPackTotalNumAds;

	private bool showRegularAds;

	private int crtAdsNetwork;

	private AdCacheAttempt[] cacheAttempts;

	private AdType toShowAd;

	private AdType toRewardAd;

	private float cooloffVideosTimer;

	private float pauseBetweenAdRequestsTimer;

	public const int StaticAdsNumWings = 50;

	public const int RewardedAdsNumWings = 250;

	public const int PackSmallNumWings = 500;

	public const int PackMediumNumWings = 1000;

	public const int PackLargeNumWings = 1500;

	public const int RegularNumWings = 150;

	private static readonly string ErrorSystemNotReady;

	private const float DisabledTime = 1000000f;

	private static readonly string ValCurentaKey;

	private static readonly string ValTotalaKey;

	private static readonly string ValCumparataKey;

	private static readonly string ValImprumutKey;

	private static readonly string NumRamaseKey;

	private static readonly string NumTotalKey;

	private static readonly string RegularAdsKey;

	public static readonly string SampleAdsKey;

	public static List<string> TestDeviceIds;

	public AdType ToRewardAd
	{
		get
		{
			return default(AdType);
		}
		set
		{
		}
	}

	public string ErrorText => null;

	public int SelPackNumWings => 0;

	public int SelPackCrtNumAds => 0;

	public int SelPackTotalNumAds => 0;

	public bool MustShowPackAds => false;

	public bool CanShowRegularAds
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public void OneTimeInit(UIManager manager, string prevVersion, int osVersion)
	{
	}

	public void OnDestroy()
	{
	}

	private void ProcessConsentForm()
	{
	}

	public bool ShowConsentFormOnDemand()
	{
		return false;
	}

	private void ShowATTConsent()
	{
	}

	private int ProcessATTConsent()
	{
		return 0;
	}

	private void InitAdNetworks()
	{
	}

	private void Update()
	{
	}

	private void ReceiveRewardAfter(AdType adType)
	{
	}

	public bool ShowAd(AdType adType)
	{
		return false;
	}

	private void TryCacheAds(float dt)
	{
	}

	private AdState FindAdState(AdType adType, AdsNetwork network)
	{
		return default(AdState);
	}

	private AdCacheAttempt FindCacheAttempt(AdType adType, AdsNetwork network)
	{
		return null;
	}

	private void SetCacheAttemptToTryAgain(AdType adType, AdsNetwork network, float resetTime = -1f)
	{
	}

	public void TestForceFinishAdsPack()
	{
	}

	public float CheckVideoCachingProgress()
	{
		return 0f;
	}

	public bool PrepareAdsPack(int numWings, int numAds)
	{
		return false;
	}

	public void PrepareForRegularAds(bool showRegularAds)
	{
	}

	private void PrepareVideoAds()
	{
	}

	public void LogAdsNetworkEvent(string eventText)
	{
	}

	private void SetAdsNetworkError(string errorText)
	{
	}

	public void SaveCrtVal(int val)
	{
	}

	public void SaveTotVal(int val)
	{
	}

	public void SavePurVal(int val)
	{
	}

	private int SaveVal(int val, string key, bool atStart = false)
	{
		return 0;
	}

	private void SaveLoadPackAds(bool load = false)
	{
	}

	private void OnWatchStaticAd()
	{
	}

	private void OnWatchRewardedAd()
	{
	}

	private void OnWatchVideoAd()
	{
	}

	private void OnToggleRefreshCache(int val)
	{
	}
}
