using UnityEngine;

public class MenuCoins : MenuBase
{
	[Space(5f)]
	public UICheckbox MenuCheckbox;

	public UILabel FundsLabel;

	public UILabel FundsLabelOnBttn;

	public UILabel RegularAdsLabel;

	public UILabel RegularRewardLabel;

	public UISprite RegularWingsSprite;

	[Space(5f)]
	public GameObject ContainerAdsPacks;

	public GameObject ContainerRegulars;

	[Space(5f)]
	public GameObject NotEnoughFunds;

	public GameObject DevContainer;

	public UISprite DevSampleAds;

	protected UIManager manager;

	protected AdsSystem adsSystem;

	private float disabledRegularAdsAlpha;

	public bool EnableNotEnoughFunds { get; set; }

	public virtual void OneTimeInit(UIManager manager)
	{
	}

	public override void SetActive(bool value)
	{
	}

	public void EnableDisableAdsPacksAndRegulars()
	{
	}

	private void OnShowRegularAds(GameObject sender)
	{
	}

	private void OnDevUseSampleAdsNextTime()
	{
	}

	private void OnDevGiveCurrency()
	{
	}

	private void OnDevFinishPack()
	{
	}

	private void OnDevUnlockEssentials()
	{
	}

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}
}
