using UnityEngine;

public class ModuleMechanicalCommonUI : ModuleGameUI
{
	[Space(5f)]
	public TweenPosition MiscDrawer;

	public Transform[] MiscArrows;

	public UIDraggablePanel MiscItemsPanel;

	public ButtonGeneric[] MiscButtons;

	public UIButtonMessage[] EnginesButtons;

	public UISprite[] EnginesLightsON;

	public UISprite[] EnginesLightsOFF;

	public Transform HiddenMiscButtonsParent;

	public float FirstMiscBttnXPos;

	public float MiscBttnsXDist;

	[Space(5f)]
	public UIButtonMessage ToggleHUDButton;

	public UISprite ToggleHUDLight;

	public UIButtonMessage CycleScreensButton;

	public UILabel CycleScreensLabel;

	protected PhysSystem mechanicalPhys;

	protected AircraftPhysics aircraftPhys;

	protected Cockpit cockpit;

	public override void OneTimeInit(PanelGame gamePanel)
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

	private void OnCycleCockpitScreens()
	{
	}

	private void RefreshCycleScreensLabel()
	{
	}

	private void OnExtendRetractMisc()
	{
	}
}
