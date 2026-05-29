using UnityEngine;

public class ModuleAimCtrlsUI : ModuleGameUI
{
	[Space(8f)]
	public UISprite AimCtrlsLight;

	public UISprite APCtrlsLight;

	public GameObject AimCtrlsContainer;

	public GameObject APCtrlsContainer;

	public AxJoystick ZoomCamJoystick;

	public UIButtonMessage[] FireButtons;

	public UILabel[] AmmoLabels;

	public UIButtonMessage SetLinearButton;

	public UIButtonMessage SetOrbitButton;

	public UISprite InLineLight;

	public UISprite InOrbitLight;

	protected AimController aimCtrl;

	public AimController AimCtrl => null;

	public override void OneTimeInit(PanelGame gamePanel)
	{
	}

	public override void AfterLinkToMission()
	{
	}

	public override void LinkTo(MonoBehaviour mechanism, bool missionOver = false)
	{
	}

	public override void UpdateUI()
	{
	}

	private void OnSwitchAimCtrls()
	{
	}

	protected void SwitchAimCtrls(bool switchToAP)
	{
	}
}
