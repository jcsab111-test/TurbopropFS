using System;
using UnityEngine;

public class ModuleAircraftCtrlsUI : ModuleGameUI
{
	public enum ContextualKind
	{
		ManualBrakes = 10,
		FireWeapon = 20,
		JATOLBoost = 30,
		FlaresChaffs = 40,
		GunshipMode = 50,
		WeaponMode = 55,
		CargoHook = 65,
		CargoDrop = 70,
		CargoFlat = 85,
		CargoRamp = 90,
		MainDoor = 95,
		StartAllEngines = 110,
		StopAllEngines = 115,
		MainLight = 125,
		ToggleHUDs = 126,
		MissileCam = 129,
		ScreenDTC = 130,
		ScreenMAP = 135,
		ScreenNAV = 140
	}

	[Serializable]
	public sealed class ContextualParams
	{
		public string Title;

		public string Symbol;

		public ContextualKind Kind;

		public int Priority;

		public int ReducedPriority;

		public int ReservedBttnIdx;

		public string FunctionName;

		public bool FunctionHoldPressed;

		[HideInInspector]
		public bool IsAssignedToButtonNow;

		private byte staticConditionsMet;

		private const byte StaticConditionsAlwaysMet = 2;

		public bool IsMeetingStaticConditions
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void OneTimeInit()
		{
		}

		public void ResetChangeableData()
		{
		}

		public string GetPrefixedTitleAndSymbol(string prefix, out string symbol)
		{
			symbol = null;
			return null;
		}

		public void EditorCopyDataFrom(ContextualParams source)
		{
		}
	}

	[Serializable]
	public sealed class ContextualButton
	{
		public ButtonGeneric Bttn;

		[HideInInspector]
		public int IdxFirstReservedContextParam;

		[HideInInspector]
		public int IdxLastReservedContextParam;

		public int CrtUsedPriority;

		public float CrtUsedTimeAllowChange;

		private ContextualParams crtUsedContextParam;

		public ContextualParams CrtUsedContextParam
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public void Reset(int depth)
		{
		}

		public bool PrepareForUpdate(float timeNow)
		{
			return false;
		}

		public void UpdateBttnParams(string title, string symbol)
		{
		}

		public void SetPressedStatus(bool holdPressed, float durationExclusive)
		{
		}
	}

	[Space(5f)]
	public AxJoystick RollPitchJoystick;

	public UIWidget RollPitchStick;

	public UIWidget RollPitchYoke;

	public UILabel RollPitchLabel;

	public GameObject HideShowRollPitchObj;

	public UILabel HideShowRollPitchLabel;

	public GameObject HiddenJoystick;

	public GameObject NonPaningAreaRollPitch;

	public GameObject NonPaningAreaSmaller;

	[Space(5f)]
	public AxJoystick YawJoystick;

	[Space(5f)]
	public AxJoystick[] ThrottleJoysticks;

	public AxJoystick[] ThrustJoysticks;

	public UILabel ThrottleLabel;

	public Transform[] EngineBars;

	public float EngineBarsScaleAtIdle;

	public float EngineBarsScaleFullThrust;

	[Space(5f)]
	public UIButtonMessage GearButton;

	public TweenPosition GearLever;

	public UISprite GearDownSprite;

	public UISprite GearUnlockSprite;

	[Space(5f)]
	public UIButtonMessage BrakesButton;

	public UIButtonMessage AutoBrakesButton;

	public UILabel AutoBrakesLight;

	[Space(5f)]
	public UIButtonMessage ReversersButton;

	public UISprite ReversersLight;

	[Space(5f)]
	public GameObject FlapsContainer;

	public UIButtonMessage FlapsDecreaseButton;

	public UIButtonMessage FlapsIncreaseButton;

	public UIButton FlapsDecreaseProps;

	public UIButton FlapsIncreaseProps;

	public UILabel FlapsDecreaseLabel;

	public UILabel FlapsIncreaseLabel;

	public UILabel FlapsLabel;

	[Space(5f)]
	public UIButtonMessage VTOLThrustButton;

	public UILabel VTOLThrustLight;

	[Space(5f)]
	public AxJoystick ThrustAngleJoystick;

	public float ThrustAngleTransNormalPosX;

	public float ThrustAngleTransSidePosX;

	[Space(5f)]
	public ContextualButton[] ContextButtons;

	[Space(3f)]
	public ContextualParams[] ContextParams;

	[Space(3f)]
	public int ManualBrakeContextParamMinPriority;

	[Space(3f)]
	public string DoorOpenContextString;

	public string DoorCloseContextString;

	public string HookAttachContextString;

	public string HookReleaseContextString;

	protected AircraftPhysics aircraft;

	protected AircraftUserInput userInput;

	protected VTOLPhysics vtol;

	protected AxJoystick crtThrottleJoystick;

	protected bool joystickHiddenTiltOnly;

	protected int numContextButtons;

	protected bool fullContextFunctionality;

	protected int idxFirstNonReservedContextParam;

	protected float timePopulateContextButtons;

	protected CargoBay contextCargoBay;

	protected CargoHook contextCargoHook;

	protected JATOLSystem contextJATOL;

	protected FlaresChaffs contextFlaresChaffs;

	protected MissileDetector contextMsslDetector;

	protected Interior contextInterior;

	protected ObjectLights contextLights;

	protected AircraftCockpit contextCockpit;

	protected HUDScreensDisplay contextScreensDisplay;

	protected ScreenCockpit contextCrtScreenUI;

	protected bool contextIsGrounded;

	protected bool contextIsStopped;

	protected bool contextIsInside;

	private static readonly string FlapsAutoString;

	private static readonly string FlapsManualString;

	private static readonly string FlapsFullString;

	private static readonly string[] FlapsStrings;

	protected ScreenCockpit ContextCrtScreenUI => null;

	protected bool ContextMissileLockedOn => false;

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

	public void ResetThrottleThumbPos()
	{
	}

	public void ResetThrustAngThumbPos()
	{
	}

	private void OnHideShowJoystick()
	{
	}

	private void HideShowJoystick(bool mustShow = false)
	{
	}

	private void OnGear()
	{
	}

	private void PrepareContextualButtonsOnLink()
	{
	}

	private void UpdateContextualButtons()
	{
	}

	private void EvaluateStaticContextConditions(ContextualParams contextParam)
	{
	}

	private int EvaluateDynamicContextConditions(ContextualParams contextParam)
	{
		return 0;
	}

	private bool CanShowScreenUI<T>()
	{
		return false;
	}

	private bool CanBoost()
	{
		return false;
	}

	private void GetContextVaraibleTexts(ContextualParams contextParam, out string title, out string symbol)
	{
		title = null;
		symbol = null;
	}

	private void OnContextualBrakes(GameObject sender)
	{
	}

	private void OnContextualStartEngines(GameObject sender)
	{
	}

	private void OnContextualStopEngines(GameObject sender)
	{
	}

	private void OnContextualEngines(GameObject sender, bool start)
	{
	}

	private void OnContextualJATOL(GameObject sender)
	{
	}

	private void OnContextualAirdrop(GameObject sender)
	{
	}

	private void OnContextualHook(GameObject sender)
	{
	}

	private void OnContextualDecoys(GameObject sender)
	{
	}

	private void OnContextualLight(GameObject sender)
	{
	}

	private void OnContextualScreenDTC(GameObject sender)
	{
	}

	private void OnContextualMissileCam(GameObject sender)
	{
	}

	private void OnContextualFlat(GameObject sender)
	{
	}

	private void OnContextualRamp(GameObject sender)
	{
	}

	private void OnContextualCargoDoor(GameObject sender, bool flat)
	{
	}

	private void OnContextualDoor(GameObject sender)
	{
	}

	private void OnContextualScreenMAP(GameObject sender)
	{
	}

	private void OnContextualScreenNAV(GameObject sender)
	{
	}

	private void OnDisplayScreen(GameObject sender, ContextualKind screenKind)
	{
	}

	private void OnContextualHUDs(GameObject sender)
	{
	}

	private void SetPressedStatusContextualButton(GameObject senderButton, bool holdPressed, float durationExclusive = 1f)
	{
	}

	private void ResetPressAndReleaseOperations()
	{
	}
}
