using System;
using UnityEngine;

public class AdsConsent : MonoBehaviour
{
	public bool CanRequestAds => false;

	public string ConsentStatus => null;

	public bool IsConsentNotRequired => false;

	public void GatherConsent(Action<string> onComplete)
	{
	}

	public void GatherConsentOnDemand(Action<string> onComplete)
	{
	}

	public void DebugResetConsent()
	{
	}
}
