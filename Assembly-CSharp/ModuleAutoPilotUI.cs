using UnityEngine;

public class ModuleAutoPilotUI : ModuleGameUI
{
	[Space(5f)]
	public GameObject ContModulesAirborne;

	public GameObject ContModulesGround;

	[Space(5f)]
	public Transform SpeedModule;

	public Transform SpeedModulePivot;

	public UILabel SpeedValLabel;

	public UILabel SpeedUnitLabel;

	public UISprite SpeedLightOn;

	public float SpeedIncrementKMH;

	public float SpeedIncrementOther;

	public float SpeedDragDelta;

	[Space(5f)]
	public Transform AltModule;

	public Transform AltModulePivot;

	public UILabel AltValLabel;

	public UILabel AltUnitLabel;

	public UISprite AltLightOn;

	public float AltIncrementM;

	public float AltIncrementFT;

	public float AltDragDelta;

	public float MinAltitudeAllowed;

	[Space(5f)]
	public UILabel HeadingNumericLabel;

	public UILabel HeadingCardinalLabel;

	public UISprite HeadingLightOn;

	public float HeadingIncrement;

	public float HeadingDragDelta;

	[Space(5f)]
	public Transform StabilizeButton;

	public Transform StabilizeButtonPivot;

	[Space(5f)]
	public Transform LoiterButton;

	public Transform LoiterButtonPivot;

	public UISprite LoiterLightOn;

	[Space(5f)]
	public Transform HoverButton;

	public UISprite HoverLightOn;

	public Transform VertLandButton;

	public UISprite VertLandLightOn;

	public Transform VertTakeoffButton;

	[Space(5f)]
	public GameObject ContainerAirborne;

	public UISprite FollowRouteLightOn;

	public UISprite AutoReturnLightOn;

	public UILabel LandAirportLabel;

	[Space(2f)]
	public GameObject ContainerGround;

	public UILabel TaxiDestLabel;

	public UILabel TakeoffPosLabel;

	[Space(5f)]
	public Color ActiveColor;

	public Color InactiveColor;

	protected AircraftAIInput aircraftAI;

	protected AircraftPhysics aircraftPhys;

	protected VTOLAIInput vtolAI;

	protected bool apUsableInFlight;

	private int idxTargetAirport;

	private int idxTargetRunwayDir;

	private int idxTargetDestType;

	private int idxTargetDestSpot;

	private float speedCrtDragDelta;

	private float altCrtDragDelta;

	private float headingCrtDragDelta;

	private float speedFloating;

	private float altFloating;

	protected float refreshParametricPathTimer;

	protected int refreshImportance;

	protected bool refreshDestroyTransitData;

	protected const float RefreshParametricPathTime = 0.8f;

	protected bool IsInactive => false;

	private Airport[] Airports => null;

	public override void EnableDisableInput(bool enable, bool inMainMenu)
	{
	}

	public override void LinkTo(MonoBehaviour mechanism, bool missionOver)
	{
	}

	protected void LinkOperations()
	{
	}

	protected virtual void LinkOpStep1Prep()
	{
	}

	protected virtual void LinkOpStep2Vtol()
	{
	}

	protected virtual void LinkOpStep3RefreshStatus()
	{
	}

	protected void UnlinkOperations()
	{
	}

	public override void UpdateUI()
	{
	}

	protected virtual void SwitchUsableInFlight(bool usable)
	{
	}

	protected virtual void ShowActiveStatus(bool speed, bool alt, bool heading, bool loiter = false, bool hover = false, bool route = false, bool land = false, bool vland = false)
	{
	}

	protected virtual void ShowActiveStatusGnd(bool taxi, bool takeoff)
	{
	}

	protected void ShowSpeedActiveStatus(bool active)
	{
	}

	protected void ShowAltitudeActiveStatus(bool active)
	{
	}

	protected void ShowHeadingActiveStatus(bool active)
	{
	}

	protected void ShowLoiterActiveStatus(bool active)
	{
	}

	protected void ShowHoverActiveStatus(bool active)
	{
	}

	private void ShowFollowRouteActiveStatus(bool active)
	{
	}

	private void ShowLandActiveStatus(bool active)
	{
	}

	private void ShowVLandActiveStatus(bool active)
	{
	}

	private void ShowTaxiActiveStatus(bool active)
	{
	}

	private void ShowTakeoffActiveStatus(bool active)
	{
	}

	protected void RefreshSpeed(int numIncrements, float resetToSpeed = -1f)
	{
	}

	protected void RefreshAltitude(int numIncrements, float resetToAlt = -1f, bool changeAIParam = true)
	{
	}

	protected void RefreshHeading(float newHeading)
	{
	}

	protected void RefreshMultipleInfoNoChange(bool inFlight, bool afterFlightSwitch, bool speedAltHead = true)
	{
	}

	private void OnAPSpeed(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnAPAltitude(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnAPHeading(AxSimpleDrag.DragData dragData)
	{
	}

	private int Drag(AxSimpleDrag.DragData dragData, float dragDelta, ref float crtDelta, bool vertical = true)
	{
		return 0;
	}

	private void OnAPStabilize(GameObject sender)
	{
	}

	private void OnAPToggleLoiter()
	{
	}

	private void OnAPToggleHover()
	{
	}

	private void OnAPToggleLandVert()
	{
	}

	private void OnAPSetRoute()
	{
	}

	private void OnAPFollowRoute()
	{
	}

	private void OnAPToggleAutoReturn()
	{
	}

	private void OnAPLandNear()
	{
	}

	private void OnAPToggleLanding()
	{
	}

	private void OnAPChangeAirport()
	{
	}

	private void OnAPChangeLndgRunway()
	{
	}

	private void OnAPTaxi()
	{
	}

	private void OnAPChangeTaxiDest()
	{
	}

	private void OnAPChangeTaxiSpot()
	{
	}

	private void OnAPTakeoff()
	{
	}

	private void OnAPChangeTakeoffRunway()
	{
	}

	private void OnAPHaltResumeTaxiing()
	{
	}

	private void OnAPToggleVertTakeoff()
	{
	}

	private void RefreshLandingInfo()
	{
	}

	private void RefreshTargetAirport(Airport targetAirport, bool refreshTakeoffPosLabel = false)
	{
	}

	private Useful.DualDataInt RefreshTargetRunway(Airport targetAirport = null, bool refreshTakeoffPosLabel = true)
	{
		return default(Useful.DualDataInt);
	}

	private Airport.SpecialLocType RefreshTargetDestType(Airport targetAirport = null)
	{
		return default(Airport.SpecialLocType);
	}

	private bool IdentifyAndShowActiveStatusGnd(bool forTaxi, bool forTakeoff)
	{
		return false;
	}

	protected virtual void OnAPChangedNotification()
	{
	}

	protected void WarnNotUsable(WarningsDisplay.WarnType warning = WarningsDisplay.WarnType.AutoPilotNotOnGround)
	{
	}
}
