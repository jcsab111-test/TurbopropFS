using UnityEngine;

public class ModuleAircraftCtrlsUIGG : ModuleAircraftCtrlsUI
{
	[Space(10f)]
	public UISprite FlightModeLight;

	public UISprite GunshipModeLight;

	[Space(5f)]
	public UISprite MainCtrlsLight;

	public UISprite FwdGunLight;

	public UIButtonMessage FwdGunFireButton;

	public UILabel FwdGunAmmoLabel;

	private GunshipFireCtrl forwardGunCtrl;

	private bool IsFwdGunEnabled => false;

	public override void LinkTo(MonoBehaviour mechanism, bool missionOver)
	{
	}

	public override void AfterLinkToMission()
	{
	}

	public override void UpdateUI()
	{
	}

	private void OnSwitchModes()
	{
	}

	private void OnSwitchFwdGun()
	{
	}

	private void SwitchFwdGunContainer(bool switchToGun)
	{
	}
}
