using System;
using UnityEngine.Advertisements.Platform;

namespace UnityEngine.Advertisements
{
	public static class Advertisement
	{
		public static class Banner
		{
			public static bool isLoaded => false;

			public static void Load()
			{
			}

			public static void Load(BannerLoadOptions options)
			{
			}

			public static void Load(string placementId)
			{
			}

			public static void Load(string placementId, BannerLoadOptions options)
			{
			}

			public static void Show(string placementId)
			{
			}

			public static void Show(string placementId, BannerOptions options)
			{
			}

			public static void Hide(bool destroy = false)
			{
			}

			public static void SetPosition(BannerPosition position)
			{
			}
		}

		private static IPlatform s_Platform;

		public static bool isInitialized => false;

		public static bool isSupported => false;

		public static bool debugMode
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static string version => null;

		public static bool isShowing => false;

		static Advertisement()
		{
		}

		public static void Initialize(string gameId)
		{
		}

		public static void Initialize(string gameId, bool testMode)
		{
		}

		public static void Initialize(string gameId, bool testMode, IUnityAdsInitializationListener initializationListener)
		{
		}

		public static void Load(string placementId)
		{
		}

		public static void Load(string placementId, IUnityAdsLoadListener loadListener)
		{
		}

		[Obsolete("ShowOptions has been deprecated and no longer has callbacks. It's only function currently is to pass gamerSid")]
		public static void Show(ShowOptions showOptions)
		{
		}

		public static void Show(string placementId)
		{
		}

		public static void Show(string placementId, ShowOptions showOptions)
		{
		}

		public static void Show(string placementId, IUnityAdsShowListener showListener)
		{
		}

		public static void Show(string placementId, ShowOptions showOptions, IUnityAdsShowListener showListener)
		{
		}

		public static void SetMetaData(MetaData metaData)
		{
		}

		private static IPlatform CreatePlatform()
		{
			return null;
		}

		private static bool IsSupported()
		{
			return false;
		}
	}
}
