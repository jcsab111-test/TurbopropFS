using System;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
	public class InterstitialAd
	{
		protected internal IInterstitialClient _client;

		protected internal bool _canShowAd;

		public event Action<AdValue> OnAdPaid
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action OnAdClicked
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action OnAdImpressionRecorded
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action OnAdFullScreenContentOpened
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action OnAdFullScreenContentClosed
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action<AdError> OnAdFullScreenContentFailed
		{
			add
			{
			}
			remove
			{
			}
		}

		protected internal InterstitialAd()
		{
		}

		internal InterstitialAd(IInterstitialClient client)
		{
		}

		public static void Load(string adUnitId, AdRequest request, Action<InterstitialAd, LoadAdError> adLoadCallback)
		{
		}

		public bool CanShowAd()
		{
			return false;
		}

		public void Show()
		{
		}

		public void Destroy()
		{
		}

		protected internal virtual void RegisterAdEvents()
		{
		}
	}
}
