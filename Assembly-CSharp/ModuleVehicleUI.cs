using UnityEngine;

public class ModuleVehicleUI : ModuleGameUI
{
	[Space(5f)]
	public SubModuleUI[] SubModules;

	[Space(5f)]
	public AxJoystick SteerJoystick;

	public UILabel SteerLabel;

	public Transform Steering;

	public AxJoystick ThrottleJoystick;

	[Space(5f)]
	public UIButtonMessage BrakesButton;

	public UIButtonMessage AutoBrakesButton;

	public UISprite AutoBrakesLight;

	[Space(5f)]
	public UIButtonMessage ReverseButton;

	public UISprite ReverseLight;

	[Space(5f)]
	public UIButtonMessage CargoTransferButton;

	public TweenColor CargoTransferTween;

	public UIButtonMessage TrailerCouplingButton;

	public TweenColor TrailerCouplingTween;

	private VehiclePhysics vehicle;

	private VehicleUserInput userInput;

	private TrailerCoupling coupling;

	public static readonly string NameSwitchToPersonCallback;

	public VehiclePhysics VehiclePhys => null;

	public override void OneTimeInit(PanelGame gamePanel)
	{
	}

	public override void EnableDisableInput(bool enable, bool inMainMenu)
	{
	}

	public override void LinkTo(MonoBehaviour mechanism, bool missionOver = false)
	{
	}

	public override void UpdateUI()
	{
	}

	public override void ResetOnLinkOrCamChanged()
	{
	}

	private void ResetPressAndReleaseOperations()
	{
	}

	public void RefreshCargoTransferButton(bool activateForCargoDirector = false)
	{
	}

	public void EnableDisableTrailerCouplingBlinking(bool enableForCargoDirector)
	{
	}

	private void OnReceiveCouplingOrder()
	{
	}

	private void OnSwitchVehicleToInPerson()
	{
	}
}
