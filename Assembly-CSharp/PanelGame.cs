using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public abstract class PanelGame : MenuBase
{
	public enum UIMode
	{
		Play = 0,
		EndSuccess = 1,
		EndFailure = 2,
		CutScene = 3
	}

	public enum UIMechanism
	{
		None = 0,
		AircraftPilot = 1,
		AircraftAutoPilot = 2,
		AircraftSearchCam = 3,
		AircraftAimWeapons = 4,
		VehicleDrive = 11,
		PersonControl = 21
	}

	public enum UIBlock
	{
		RollPitch = 0,
		Yaw = 1,
		Throttle = 2,
		Brakes = 3,
		AutoBrakes = 4,
		Reverse = 5,
		LandingGear = 6,
		FlapsOrVTOL = 7,
		Cams = 8,
		Info = 9,
		MiscItems = 10,
		PaningArea = 11,
		AuxCtrls = 12,
		MultiDrawer = 13,
		FuelBlock = 14,
		Move = 15,
		Rotate = 16,
		InteractItems = 17,
		ThrustAngle = 18,
		Reserved6 = 19,
		Reserved7 = 20,
		Reserved8 = 21,
		VehicleThrottle = 22,
		TransferCargo = 23,
		MultiDrawerLeft = 24,
		CamsBlock = 25,
		_Switch_ = 255
	}

	public enum UIBlocksConfig
	{
		Full = 0,
		AircraftExclusiveAI = 1,
		AircraftCargo = 2
	}

	[CompilerGenerated]
	private sealed class _003CChangeModeByPhysSystem_003Ed__98 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CamPivot.Flavour camFlavour;

		public PhysSystem physSystem;

		public PanelGame _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CChangeModeByPhysSystem_003Ed__98(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public bool ShowMobileControls;

	public bool TestingWithKeysInput;

	[Space(5f)]
	public UIPanel OwnUIPanel;

	[Space(5f)]
	public ModuleGameUI[] Modules;

	[Space(5f)]
	public WarningsDisplay WarnDisplay;

	public MarkersDisplay MarkDisplay;

	public MessageDisplay MsgDisplay;

	public AxSimpleDrag PaningArea;

	[Space(5f)]
	public GameObject SubPanel;

	public GameObject EndContainer;

	public UILabel FinishLabel;

	[Space(5f)]
	public Transform AnchorLeft;

	public Transform AnchorRight;

	public Transform[] AnchoredBottomItems;

	[Space(5f)]
	public Color ColorNormal;

	public Color ColorSelected;

	public Color ColorWarning;

	public Color ColorBad;

	[Space(5f)]
	public UILabel CamLabel;

	public DrawerShelf CamInfoDrawer;

	public UILabel CamNameLabel;

	public Transform CamSetDefaultBttn;

	public ButtonGeneric CamSetZoomModeBttn;

	public ButtonGeneric CamSetLookAtPointBttn;

	public float CamBttnOffsetX;

	public float CamBttnTopY;

	public float CamBttnBottomY;

	[Space(5f)]
	public UILabel FPSLabel;

	[Space(5f)]
	public GameObject[] UIBlocks;

	[Space(5f)]
	public UILabel DebugLabel;

	protected Mission mission;

	protected ControlStatus inputPrevState;

	protected FollowCams cams;

	protected CamPivot.Flavour storedCamFlavourAircraft;

	protected CamPivot.Flavour storedCamFlavourVehicle;

	protected ModuleCommonUI moduleCommon;

	protected ModuleAircraftCommonUI moduleAircraftCommon;

	protected ModuleAircraftCtrlsUI moduleAircraftCtrls;

	protected ModuleAimCtrlsUI moduleAimCtrls;

	protected ModuleVehicleUI moduleVehicle;

	protected ModulePersonUI modulePerson;

	protected int frameCount;

	protected float timePile;

	protected float fps;

	protected float updateRateInv;

	private float uiAlpha;

	private bool uiAlphaDirty;

	public static float DisabledAlpha;

	public Mission Mission => null;

	public bool HasBeenLinkedToMission => false;

	public FollowCams Cams => null;

	public float UIAlpha
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public UIMechanism CrtUIMechanism { get; protected set; }

	public bool CrtUIMechanismUsesSpecialCams { get; protected set; }

	public bool IsRemoteInUse => false;

	public PhysSystem GetDirectCtrlPhys => null;

	public ModuleCommonUI ModuleCommon => null;

	public ModuleAircraftCommonUI ModuleAircraftCommon => null;

	public ModuleVehicleUI ModuleVehicle => null;

	public AimController InAimMode => null;

	public virtual void OneTimeInit()
	{
	}

	private void OneTimeAdjustAnchors()
	{
	}

	public void AdjustAnchors(float newSidesOffset)
	{
	}

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}

	public void EnableDisableGameUI(UIMode mode)
	{
	}

	public void EnableDisableAircraftUI(ControlStatusUI stateUI)
	{
	}

	public void EnableDisableGameplay(bool enable, bool inMainMenu = false, bool adjustCamera = true)
	{
	}

	public void RefreshUIPanelsOpacity(Transform parent = null)
	{
	}

	public void LinkToMission(Mission mission)
	{
	}

	protected virtual void InitiateModesOnLinkToMission()
	{
	}

	public bool LinkToControllable(int idxControllable, Type mechanismType = null)
	{
		return false;
	}

	public void SetCurrentUIMechanism(UIMechanism uiMechanism, bool useSpecialCamViews)
	{
	}

	public T GetModule<T>() where T : ModuleGameUI
	{
		return null;
	}

	public void SetInteraction(PersonInteraction interaction, float sliderVal, params string[] labelsAndFunctions)
	{
	}

	public int GetCrtInteractionItemId(out float dist)
	{
		dist = default(float);
		return 0;
	}

	public T FindControllablePhysSystem<T>() where T : MonoBehaviour
	{
		return null;
	}

	public void StartChangeModeByPhysSystem(PhysSystem physSystem, CamPivot.Flavour camFlavour = CamPivot.Flavour.Invalid)
	{
	}

	[IteratorStateMachine(typeof(_003CChangeModeByPhysSystem_003Ed__98))]
	private IEnumerator ChangeModeByPhysSystem(PhysSystem physSystem, CamPivot.Flavour camFlavour)
	{
		return null;
	}

	protected virtual void ExecuteChangeModeByPhysSystem(int controllableIdx, Type mechanismType)
	{
	}

	public void SwitchToInPerson(PersonPhysics personPhys = null)
	{
	}

	protected virtual void Update()
	{
	}

	protected void UpdateFPS()
	{
	}

	public void ResetCamViews(Controllable crtControllable = null, CamPivot.Flavour flavour = CamPivot.Flavour.Invalid, CamPivot.Grouping group = CamPivot.Grouping.Any)
	{
	}

	public void ResetCamViewsAfterSpecialCameraSet(GameObject paningAreaReceiver = null)
	{
	}

	public void ChangeCamera(CamPivot.Flavour camFlavour = CamPivot.Flavour.Invalid)
	{
	}

	public void OnNextCamera()
	{
	}

	public void ResetOnLinkOrCamChanged()
	{
	}

	public void SetStoredCamFlavour(CamPivot.Flavour camFlavour, PhysTypeSystem physType = PhysTypeSystem.None)
	{
	}

	public CamPivot.Flavour GetStoredCamFlavour(PhysTypeSystem physType = PhysTypeSystem.None)
	{
		return default(CamPivot.Flavour);
	}

	protected void RefreshCamInfo()
	{
	}

	protected void RefreshCamZoomModeLabel()
	{
	}

	protected void RefreshCamLookAtPointLabel()
	{
	}

	public void ToggleDrawer(UITweener drawer)
	{
	}

	private void OnDrawerTweenComplete(UITweener drawer)
	{
	}

	private void OnCamPivotReset()
	{
	}

	private void OnCamPivotZoomMode()
	{
	}

	private void OnCamPivotLookAtPoint()
	{
	}

	private void OnTestAI()
	{
	}
}
