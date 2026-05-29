using UnityEngine;

public class ModuleAircraftCommonUI : ModuleGameUI
{
	[Space(5f)]
	public SubModuleUI[] SubModules;

	[Space(5f)]
	public ModeParams[] ModesParams;

	[Space(5f)]
	public HeadsUpDisplay HUD;

	[Space(5f)]
	public ButtonGeneric PilotModeButton;

	public ButtonGeneric AutoPilotModeButton;

	public ButtonGeneric SearchCamModeButton;

	public ButtonGeneric SignalDetectorButton;

	[Space(5f)]
	public Transform VectorIcon;

	public UISprite VectorIconSprite;

	public Transform ElevationIcon;

	public UISprite ElevationIconSprite;

	[Space(5f)]
	public MultiDrawerShelves MultipurposeDrawer;

	[Space(5f)]
	public GameObject AIFlyingMessage;

	[Space(8f)]
	public UILabel DistLabel;

	protected AircraftPhysics aircraft;

	protected AircraftUserInput userInput;

	protected AircraftAIInput aiInput;

	protected AircraftCockpit cockpit;

	protected CargoBay cargoBay;

	protected float lastCheckDist;

	protected Checkpoint lastCheckpoint;

	protected bool refreshAfterLink;

	public static readonly string NameSwitchToPersonCallback;

	public AircraftPhysics AircraftPhys => null;

	public CargoBay AircraftCargoBay => null;

	public MarkersDisplay MarkDisplay => null;

	public override void EnableDisableInput(bool enable, bool inMainMenu)
	{
	}

	public override void LinkTo(MonoBehaviour mechanism, bool missionOver = false)
	{
	}

	public override void UpdateUI()
	{
	}

	private void UpdateDistInfo()
	{
	}

	private void UpdateMiscInfo()
	{
	}

	public override void ResetOnLinkOrCamChanged()
	{
	}

	private void ConfigureMultipurposeDrawer(bool populate, ModeParams modePrms = null, bool extendModesDrawer = false)
	{
	}

	private void OnSwitchAircraftToInPerson()
	{
	}

	private void OnSwitchToPilotMode()
	{
	}

	private void OnSwitchToAutoPilotMode()
	{
	}

	private void OnSwitchToSearchCamMode()
	{
	}

	private void SwitchMode(int idxMode)
	{
	}
}
