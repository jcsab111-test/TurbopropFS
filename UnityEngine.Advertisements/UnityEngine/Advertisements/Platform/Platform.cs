using System.Collections.Generic;
using UnityEngine.Advertisements.Utilities;

namespace UnityEngine.Advertisements.Platform
{
	internal class Platform : IPlatform
	{
		private readonly Dictionary<string, string> placementToObjectId;

		public IBanner Banner { get; }

		public IUnityLifecycleManager UnityLifecycleManager { get; }

		public INativePlatform NativePlatform { get; }

		public bool IsInitialized => false;

		public bool IsShowing { get; private set; }

		public string Version => null;

		public bool DebugMode
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Platform(INativePlatform nativePlatform, IBanner banner, IUnityLifecycleManager unityLifecycleManager)
		{
		}

		public void Initialize(string gameId, bool testMode, IUnityAdsInitializationListener initializationListener)
		{
		}

		public void Load(string placementId, IUnityAdsLoadListener loadListener)
		{
		}

		public void Show(string placementId, ShowOptions showOptions, IUnityAdsShowListener showListener)
		{
		}

		public void SetMetaData(MetaData metaData)
		{
		}

		public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
		{
		}

		public void OnUnityAdsShowStart(string placementId)
		{
		}

		public void OnUnityAdsShowClick(string placementId)
		{
		}

		public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState completionState)
		{
		}
	}
}
