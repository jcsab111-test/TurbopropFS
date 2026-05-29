using UnityEngine;

public class SubModuleSkyhookUI : SubModuleUI
{
	public UISprite PrepLightON;

	public ButtonGeneric ScanForItemsBttn;

	public UILabel ScanInfoLabel;

	public float AlphaScanInfo;

	public float TimeFadeScanInfo;

	private ModuleAircraftCommonUI moduleAircraft;

	private SkyHook skyHook;

	private SkyHook.State prevState;

	private SkyHook.ItemPhase prevItemPhase;

	private int markerUniqueId;

	private float timeShowScanInfo;

	private bool resumeScanInfo;

	private byte warningFlag;

	private const float LongTime = 1E+09f;

	private float TimeNow => 0f;

	public override void EnableDisableGameplay(bool enable)
	{
	}

	public override void SubLinkTo(ModuleGameUI module, bool enable = true)
	{
	}

	public override void UpdateUI()
	{
	}

	private void RefreshScanInfo(bool newScan, float timeNow, int scanResult = 0)
	{
	}

	private void SwitchOnOffUIElements(bool switchOn)
	{
	}

	private void SetScanInfoParams(float time, float alpha)
	{
	}

	private void MarkUnmarkSkyhookItem(SkyHookItem item)
	{
	}

	private void OnPrepareSkyhook(GameObject sender)
	{
	}

	private void OnScanForSkyhookItems(GameObject sender)
	{
	}
}
