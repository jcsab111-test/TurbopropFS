using UnityEngine;

public class AircraftCockpit : Cockpit
{
	public enum RollPitchHandle
	{
		Stick = 0,
		Yoke = 1
	}

	public enum EngineSequence
	{
		SimpleOnOff = 0,
		ConditionLever = 1,
		C130Sequence = 2
	}

	public int IdxPrefabScreenDTC;

	public int IdxSlotScreenDTCCaptain;

	public int IdxSlotScreenDTCCopilot;

	[Space(8f)]
	public HeadsUpDisplayBase HUD;

	public SlotHUD[] SlotsHUDs;

	public float HUDsAngSpeed;

	public float OutsideHUDMaxMoveIntervals;

	public int OutsideHUDValPerInterval;

	public int OutsideHUDTextMidLineIdx;

	[Space(8f)]
	public RollPitchHandle RollPitchHandleType;

	public Transform[] Sticks;

	public float StickMaxAngleX;

	public float StickMaxAngleZ;

	public float StickAngSpeedX;

	public float StickAngSpeedZ;

	[Space(5f)]
	public Transform[] Pedals;

	public float PedalsMaxDistZ;

	public float PedalsSpeed;

	public float PedalsFullBrakeAngleX;

	[Space(5f)]
	public Transform[] Tillers;

	public Useful.ElemName TillerAngleType;

	public float TillerAngleMultiplicationFactor;

	[Space(5f)]
	public Transform[] ThrustLevers;

	public LeverMotion ThrustLeversMotion;

	public float ThrustIdleAngleX;

	public float ThrustFullAngleX;

	public float ThrustReverseAngleX;

	[Space(5f)]
	public Transform[] EngineButtonLevers;

	public float EngineOffAngle;

	public float EngineOnAngle;

	public EngineSequence EnginesSequence;

	[Space(5f)]
	public Transform GearLever;

	public float GearDownAngleX;

	public float GearUpAngleX;

	public UISprite GearDownLight;

	public UISprite GearUnlockLight;

	public GameObject GearDefaultLever;

	public GameObject GearUnlockLitLever;

	[Space(5f)]
	public Transform BrakesLever;

	public Useful.ElemName BrakesAngleType;

	public float BrakesOffAngle;

	public float BrakesOnAngle;

	public float BrakesAngSpeed;

	[Space(5f)]
	public Transform FlapsLever;

	public float FlapsNoneAngleX;

	public float FlapsFullAngleX;

	public bool UseFlapsLeverThurstVectoring;

	[Space(5f)]
	public Transform[] TandemGearBrakesFlapsLevers;

	public UISprite[] TandemGearDownUnlockLights;

	[Space(5f)]
	public float LeversAngSpeed;

	public float LeversLinearSpeed;

	protected AircraftPhysics aircraft;

	protected VTOLPhysics vtol;

	private Animation ownAnimation;

	private Transform hudContainer;

	private float insideHUDMaxMoveIntervals;

	private int insideHUDValPerInterval;

	private int insideHUDTextMidLineIdx;

	private float defaultPedalsZPos;

	private bool hasLinearPitch;

	private bool hasTandemControls;

	private bool singleThrustLever;

	public override bool HasHUD => false;

	public override int HUDCrtState => 0;

	public override void ExplicitInit()
	{
	}

	protected override void Update()
	{
	}

	public override void SwitchHUDAndScreens(HUDPivot pivotType)
	{
	}

	public override void PrepareForInsideView(bool inside)
	{
	}

	private bool IsGearLeverDown(int gearState)
	{
		return false;
	}

	protected override void OnToggleHUD()
	{
	}

	public void TogglePilotHUDs(bool playSound = false)
	{
	}

	public void SetResetScreenDTC(bool setScreenDTC)
	{
	}
}
