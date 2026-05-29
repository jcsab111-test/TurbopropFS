using UnityEngine;

public class ModuleAimUI : ModuleAutoPilotUI
{
	[Space(5f)]
	public AxJoystick ZoomCamJoystick;

	[Space(5f)]
	public UILabel AimModeLabel;

	protected AimController aimCtrl;

	protected AimController.AimType aimMode;

	public override void LinkTo(MonoBehaviour mechanism, bool missionOver)
	{
	}

	protected override void LinkOpStep1Prep()
	{
	}

	protected override void LinkOpStep2Vtol()
	{
	}

	protected override void LinkOpStep3RefreshStatus()
	{
	}

	public override void UpdateUI()
	{
	}

	protected override void SwitchUsableInFlight(bool usable)
	{
	}

	protected override void ShowActiveStatus(bool speed, bool alt, bool heading, bool loiter = false, bool hover = false, bool route = false, bool land = false, bool vland = false)
	{
	}

	protected override void ShowActiveStatusGnd(bool taxi, bool takeoff)
	{
	}

	private void OnAPHeadingToAimDir()
	{
	}

	private void OnChangeAimMode(GameObject sender)
	{
	}

	protected override void OnAPChangedNotification()
	{
	}

	private void OnViewDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
