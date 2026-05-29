using UnityEngine;

public class ModulePersonUI : ModuleGameUI
{
	[Space(8f)]
	public AxFloatingJoystick MoveJoystick;

	public AxFloatingJoystick RotateJoystick;

	public AxJoystick ZoomJoystick;

	public UIButtonMessage JumpButton;

	public UIButtonMessage ParachuteButton;

	[Space(5f)]
	public Transform InteractBack;

	public UILabel InteractTitle;

	public ButtonGeneric[] InteractButtons;

	public UISlider InteractSlider;

	public UILabel InteractSliderLabel;

	public GameObject InteractLines;

	public Transform InteractMainLine;

	public float InteractBackMinSize;

	public float InteractBackBorder;

	public float InteractSpacing;

	private PersonPhysics person;

	private PersonUserInput userInput;

	public int CrtInteractItemUniqueId { get; private set; }

	public float CrtInteractItemDist { get; private set; }

	public override void OneTimeInit(PanelGame gamePanel)
	{
	}

	public override void LinkTo(MonoBehaviour mechanism, bool missionOver = false)
	{
	}

	public void SetInteraction(PersonInteraction interaction, float sliderVal, params string[] labelsAndFunctions)
	{
	}

	public override void UpdateUI()
	{
	}

	private void ReceiveZoomInput(Vector2 input)
	{
	}

	private void EnableDisableParachuteMode(bool parachute)
	{
	}
}
