using System;
using UnityEngine;

public class MenuFreeFlightEx : MenuBaseMain
{
	[Serializable]
	public class BaseItem
	{
		public enum AdditionStatus
		{
			Added = 0,
			New = 1,
			Updated = 2,
			FutureUpdate = 3
		}

		public string Name;

		public string UnlockId;

		public ButtonLocked Button;

		public AdditionStatus AddedStat;

		public string ReliablePrefabName => null;

		public bool IsForFutureUpdate => false;

		public virtual bool IsUsed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public virtual bool IsUnlocked => false;

		public virtual void LockUnlock(bool unlock)
		{
		}

		public int GetUnlockCost(MissionsManager missionsMng)
		{
			return 0;
		}

		public string GetUnlockCostString(MissionsManager missionsMng)
		{
			return null;
		}

		public void RefreshStatusText(string statusText)
		{
		}

		public void SetNewUpdatedLabel(MenuFreeFlightEx menu, bool checkIfExists = false)
		{
		}
	}

	[Serializable]
	public sealed class CustomItem : BaseItem
	{
		public enum ButtonKind
		{
			GenericButton = 0,
			CategoryButton = 5,
			SpecificButton = 10,
			NumSlider = 20,
			BarSlider = 21,
			DirSlider = 22
		}

		public enum Categ
		{
			Default = 0,
			FuelRelated = 1,
			CargoRelated = 2,
			PaxRelated = 3,
			Liveries = 4,
			Accessories = 5,
			Equipment = 6,
			Sensors = 7,
			Defense = 8,
			Offense = 9,
			Num = 10
		}

		public FFParamType ItemType;

		public Categ Category;

		public ButtonKind Kind;

		[HideInInspector]
		public DependencyKind DepKind;

		[TextArea(1, 3)]
		public string Title;

		[TextArea(2, 5)]
		public string Description;

		private int used;

		public bool IsGeneric => false;

		public bool IsSlider => false;

		public override bool IsUsed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public override bool IsUnlocked => false;

		public void Show(bool show, MenuFreeFlightEx menu, ButtonLockedEx genericBttn = null)
		{
		}

		public void ClearGenericButton()
		{
		}

		public override void LockUnlock(bool unlock)
		{
		}

		public void SetDescription(string text = null)
		{
		}

		public static void SetDescription(ButtonLocked bttn, string text = "")
		{
		}

		public void UseAndRefreshBasedOnParamValue(FFParam param, bool checkId = true)
		{
		}

		public void EnableDisableSliderGraphics(bool enable)
		{
		}
	}

	[Serializable]
	public class ConfigurableItem : BaseItem
	{
		public FFParam[] Params;

		public void OneTimeInit()
		{
		}

		public void Load(LocationItem[] locationItems = null, string itemLoadName = null)
		{
		}

		protected virtual bool LoadFirstElement(string[] vals, LocationItem[] locationItems)
		{
			return false;
		}

		public void Save()
		{
		}

		protected virtual bool SaveFirstElement(string[] vals)
		{
			return false;
		}

		public FFParam FindParamOfType(FFParamType prmType)
		{
			return null;
		}

		public FFParam FindParamByValue(string prmValue, FFParamType excludePrmType = FFParamType.ClearCargoBay)
		{
			return null;
		}

		public int FindIdxParamOfType(FFParamType prmType)
		{
			return 0;
		}
	}

	[Serializable]
	public class ControllableItem : ConfigurableItem
	{
		[TextArea(2, 6)]
		public string Description;

		[HideInInspector]
		public PhysTypeSystem PhysType;

		public override bool IsUsed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public FFParamType LocationType
		{
			get
			{
				return default(FFParamType);
			}
			set
			{
			}
		}

		public string LocationValue
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string LocationOptions
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool IsAircraft => false;

		public bool IsGroundVehicle => false;

		public bool IsFlying => false;

		public bool IsOnGround => false;

		public bool IsTransported => false;

		public bool IsNearOther => false;

		public FFParamType IsNearThis(ControllableItem otherVehicleItem)
		{
			return default(FFParamType);
		}

		protected override bool LoadFirstElement(string[] vals, LocationItem[] locationItems)
		{
			return false;
		}

		protected override bool SaveFirstElement(string[] vals)
		{
			return false;
		}

		public string GetLocationDescription(MenuFreeFlightEx menu, bool oneLine = true)
		{
			return null;
		}

		private string GetLocationDescription(BaseItem locOrOther, string[] subStrings = null, bool oneLine = true)
		{
			return null;
		}

		public void RefreshLocationStatusText(MenuFreeFlightEx menu)
		{
		}

		private void RefreshLocationStatusText(BaseItem locOrOther)
		{
		}

		public void SetMarkAirportSubLocation(LocationItem locationItem, FFParamType locType, int idxParent, int idxChild)
		{
		}

		public void MarkUnmarkAirportSubLocation(MenuFreeFlightEx menu, int mark1Unmark2)
		{
		}

		public void UnmarkAirportSubLocation(MenuFreeFlightEx menu)
		{
		}

		public void EncodeLocation(BaseItem locOrOther, FFParamType locType, params int[] values)
		{
		}

		public void EncodeLocationLegacy(LocationItem legacyStartLoc, string legacySubLocation)
		{
		}

		public string DecodeLocationOrOtherUnlockId()
		{
			return null;
		}

		public string DecodeFlightHeading(out int heading)
		{
			heading = default(int);
			return null;
		}

		public void DecodeFlightParams(out int speed, out int altitude, out int distance)
		{
			speed = default(int);
			altitude = default(int);
			distance = default(int);
		}

		public string DecodeFlightParams(out int heading, out int speed, out int altitude, out int distance)
		{
			heading = default(int);
			speed = default(int);
			altitude = default(int);
			distance = default(int);
			return null;
		}

		public string DecodeParkedParams(out int idxParkingCateg, out int idxParkingIdxInCateg)
		{
			idxParkingCateg = default(int);
			idxParkingIdxInCateg = default(int);
			return null;
		}

		public string DecodeRunwayRelatedParams(out int idxRunway, out int main0Back1)
		{
			idxRunway = default(int);
			main0Back1 = default(int);
			return null;
		}

		public string DecodeAirportRelatedParams(out int idxParent, out int idxChild, out int parked0Runway1Appr2)
		{
			idxParent = default(int);
			idxChild = default(int);
			parked0Runway1Appr2 = default(int);
			return null;
		}

		public void DecodeAirportOptionsParams(out bool autoPilot, out bool doorsOpen, out bool enginesOn, out bool cargoDoorFlat, out bool inMotion, out string special)
		{
			autoPilot = default(bool);
			doorsOpen = default(bool);
			enginesOn = default(bool);
			cargoDoorFlat = default(bool);
			inMotion = default(bool);
			special = null;
		}

		public static string EncodeFlightHeading(int heading)
		{
			return null;
		}

		public static string EncodeParkingSpot(int idxParkingCateg, int idxParkingIdxInCateg)
		{
			return null;
		}

		public static void DecodeParkingSpot(string parkedString, out int idxParkingCateg, out int idxParkingIdxInCateg)
		{
			idxParkingCateg = default(int);
			idxParkingIdxInCateg = default(int);
		}

		public static int EncodeRunwayCode(int idxRunway, int main0Back1, bool approach)
		{
			return 0;
		}

		public static bool DecodeRunwayCode(int code, out int idxRunway, out int main0Back1)
		{
			idxRunway = default(int);
			main0Back1 = default(int);
			return false;
		}

		public void EncodeLocationOptions(int speed = -1, int alt = -1, int dist = -1, int autoPilot = -1, int doorsOpen = -1, int enginesOn = -1, int cargoDoorFlat = -1, int inMotion = -1, string special = null)
		{
		}

		private void EncodeLocationOptionsLegacy(int enginesOn = -1)
		{
		}

		private string ProcessLocOptionValue(int idx, int newValue, string[] oldValues)
		{
			return null;
		}

		private string ProcessLocOptionValue(int idx, string newValue, string[] oldValues)
		{
			return null;
		}

		private string[] SplitLocationOptions()
		{
			return null;
		}
	}

	[Serializable]
	public sealed class PresetItem : ConfigurableItem
	{
		public int TimeOfDayUniqueId;

		public int WeatherUniqueId;

		public TimeWeatherManager.TimeOfDayPreset GetTimeOfDayPreset()
		{
			return null;
		}
	}

	[Serializable]
	public sealed class LocationItem : BaseItem
	{
		public enum LocKind
		{
			Airport = 0,
			Island = 1
		}

		public LocKind LocType;

		public Venue Venue;

		public string LoadLegacyStartLoc()
		{
			return null;
		}
	}

	public enum GroupParamsKind
	{
		Vehicles = 0,
		Presets = 1,
		Systems = 2,
		AirTraffic = 3,
		RoadTraffic = 4,
		SeaTraffic = 5,
		Requests = 6,
		Enemies = 7,
		Missions = 8,
		None = 127
	}

	private enum VehStatsBoxes
	{
		Description = 0,
		Length = 1,
		Width = 2,
		Height = 3,
		Weight = 4,
		MaxSpeed = 5,
		NeverExceedSpeed = 6,
		MaxDrivingAcc = 6,
		StallSpeed = 7,
		NormDrivingRange = 7,
		NormTakeoffSpeed = 8,
		NormLandingSpeed = 9,
		MinTakeoffDist = 10,
		MinLandingDist = 11,
		NormFlightRange = 12,
		GLoadLimits = 13,
		TWRatio = 14
	}

	public enum DependencyKind
	{
		None = 0,
		Dependent = 1,
		DependedUpon = 2
	}

	[Serializable]
	public sealed class DependecyCustomItem
	{
		public string UnlockId;

		[HideInInspector]
		public CustomItem Item;

		[Space(3f)]
		public string[] DepOnUnlockIds;

		private CustomItem[] depOnItems;

		public string DependencyString { get; private set; }

		public bool IsFulfilled => false;

		public void OneTimeInit(MenuFreeFlightEx menu)
		{
		}

		public bool DependsUpon(CustomItem customItem)
		{
			return false;
		}
	}

	public UICheckbox MenuCheckbox;

	[Space(10f)]
	public bool TestForceReload;

	public bool TestIgnoreSavedConfig;

	[Space(10f)]
	public ControllableItem[] TurbopropItems;

	[Space(5f)]
	public ControllableItem[] GroundVehiclesItems;

	[Space(5f)]
	public PresetItem[] PresetItems;

	[Space(5f)]
	public ConfigurableItem[] SysAndFeatsItems;

	[Space(5f)]
	public LocationItem[] LocationItems;

	[Space(5f)]
	public CustomItem[] CustomItems;

	[Space(3f)]
	public DependecyCustomItem[] DepCustomItems;

	[Space(10f)]
	public int DefaultTurbopropIdx;

	public int DefaultLocationIdx;

	public int DefaultPresetIdx;

	[Space(10f)]
	public UISprite CommonLightMainCategs;

	public UISprite CommonLightVehicles;

	public UISprite CommonLightPresets;

	public UISprite CommonLightSysAndFeats;

	public UISprite CommonLightLocations;

	public UISprite CommonLightConfigLocation;

	public UISprite CommonLightOtherVehicles;

	public UISprite CommonLightCustomCategs;

	public UISprite CommonLightUsage;

	public UISprite CommonLightEnemies;

	public Color ColorCommonLightHighlighted;

	[Space(10f)]
	public ButtonLockedEx CtgTurbopropsBttn;

	public ButtonLockedEx CtgOtherAircraftBttn;

	public ButtonLockedEx CtgGroundVehiclesBttn;

	public ButtonLockedEx CtgWaterVehiclesBttn;

	public ButtonLockedEx CtgPresetsBttn;

	public ButtonLockedEx CtgSystemsAndFeatsBttn;

	[Space(3f)]
	public UIDraggablePanel CategoryTurboprops;

	public UIDraggablePanel CategoryOtherAircraft;

	public UIDraggablePanel CategoryGroundVehicles;

	public UIDraggablePanel CategoryWaterVehicles;

	public UIDraggablePanel CategoryPresets;

	public UIDraggablePanel CategorySystemsAndFeats;

	[Space(3f)]
	public Transform PointerSelCategory;

	public UILabel TitleSelCategoryLabel;

	[Space(10f)]
	public GameObject NotesParent;

	public GameObject NoteFlightTutorials;

	public GameObject NoteInPersonTutorial;

	public GameObject NoteException;

	public UILabel NoteExceptionLabel;

	[Space(10f)]
	public GameObject ParentGroupsParams;

	public UILabel TitleMainParamsLabel;

	public UILabel SubTitleMainParamsLabel;

	public UIButton UnlockMainBttn;

	public UILabel UnlockMainBttnSubLabel;

	public Transform LockedCoverVeh;

	public Transform LockedCoverLarge;

	public GameObject[] GroupsParams;

	[Space(10f)]
	public ButtonLocked UseAtStartBttn;

	public ButtonLocked UsedFromLocBttn;

	public ButtonLocked UsedNearOtherBttn;

	public ButtonLocked UsedNotBttn;

	public Transform MarkerStartAircraft;

	[Space(3f)]
	public UIButton[] ExpandBttns;

	public float ExpBttnMin;

	public float ExpBttnMax;

	public GameObject GroupLocationsOthers;

	public GameObject GroupInfoStatsCustom;

	[Space(3f)]
	public GameObject GroupLocations;

	public GameObject GroupOtherVehicles;

	[Space(5f)]
	public GameObject GroupInfo;

	public GameObject GroupStats;

	public GameObject GroupSelCustom;

	[Space(3f)]
	public UIDraggablePanel CustomPanel;

	public Transform CustomHiddenParent;

	public ButtonLockedEx[] CustomCategBttns;

	public float CustomCategYFirst;

	public float CustomCategStride;

	public UILabel CustomCategFuelLoadLabel;

	public UIWidget CustomCategFuelPercent;

	public UISprite CustomCategFuelBar;

	public UILabel CustomCategCargoLoadLabel;

	[Space(3f)]
	public UILabel TitleSelectedCustomCategLabel;

	public GameObject CustomSelGenericGroup;

	public GameObject CustomSelColorPickerGroup;

	[Space(3f)]
	public ButtonLockedEx[] CustomSelFeaturesBttns;

	public ButtonLocked CustomSelFuelLoadBttn;

	public ButtonLocked CustomSelCargoClearBttn;

	public GameObject[] CustomSelOrs;

	[Space(3f)]
	public UISlider[] CustomSelColorSliders;

	public UILabel[] CustomSelColorNumLabels;

	public UISprite[] CustomSelColorPreviews;

	[Space(5f)]
	public UILabel VehDescriptionLabel;

	public UILabel VehNomCodeLabel;

	public UILabel VehNomMeaningLabel;

	public UILabel VehSummaryLabel;

	[Space(5f)]
	public GameObject VehAirStats;

	public GameObject VehGndStats;

	public UILabel[] VehAirValueLabels;

	public UILabel[] VehGndValueLabels;

	[Space(5f)]
	public UILabel TitleSelectedLocationLabel;

	public GameObject GroupSelectedLocation;

	public UIButton UnlockLocBttn;

	[Space(3f)]
	public GameObject LocAircraftGroup;

	public GameObject LocGndVehicleGroup;

	[Space(3f)]
	public GameObject LocAirportGroup;

	public GameObject LocIslandGroup;

	[Space(3f)]
	public GameObject[] LocConfigSubGroups;

	public UIButton[] LocConfigBttns;

	public Transform LocConfigChosenCommonLight;

	public Transform LocConfigSelectedCommonLight;

	[Space(5f)]
	public UILabel TitleLocSubItemsLabel;

	public UIDraggablePanel LocSubItemsPanel;

	public string LocSubItemsParkedFuncName;

	public string LocSubItemsRunwayFuncName;

	public string LocSubItemsApprFuncName;

	public Transform LocSubItemsHiddenParent;

	public ButtonLocked[] LocSubUsualOptionsBttns;

	public ButtonLocked[] LocSubSpecialOptionsBttns;

	public Transform PivotAutoPilotTakeoff;

	public Transform PivotAutoPilotLand;

	public Transform PivotApproachSpeed;

	[Space(5f)]
	public ButtonLocked LocConfigAirIslandBttn;

	public GameObject LocSubItemsInFlight;

	[Space(3f)]
	public UILabel LocSubHeadingNumericLabel;

	public UILabel LocSubHeadingCardinalLabel;

	public int LocSubHeadingIncrement;

	[Space(3f)]
	public UILabel LocSubSpeedValueLabel;

	public UILabel LocSubSpeedUnitLabel;

	public int LocSubSpeedIncrementKMH;

	public int LocSubSpeedIncrementOther;

	public Transform PivotInFlightSpeed;

	[Space(3f)]
	public UILabel LocSubAltValueLabel;

	public UILabel LocSubAltUnitLabel;

	public int LocSubAltIncrementM;

	public int LocSubAltIncrementFT;

	[Space(3f)]
	public UILabel LocSubDistValueLabel;

	public UILabel LocSubDistUnitLabel;

	public int LocSubDistIncrementM;

	public int LocSubDistIncrementFT;

	[Space(5f)]
	public UILabel LocSubNoteLabel;

	public GameObject LocSubNoteArrow;

	public GameObject LocSubNoteDenied;

	[Space(5f)]
	public ButtonLockedEx LocConfigGndVehBttn;

	public GameObject LocSubItemsGndVeh;

	public ButtonLocked LocSubParkedOnApronBttn;

	public ButtonLocked LocSubInParkingLotBttn;

	[Space(5f)]
	public UIDraggablePanel OtherVehPanel;

	public string OtherVehGenericFuncName;

	public Transform OtherVehHiddenParent;

	public Transform MarkerOtherStartAircraft;

	[Space(3f)]
	public UILabel TitleSelectedOtherLabel;

	public GameObject GroupSelectedOther;

	[Space(3f)]
	public ButtonLocked OtherParkedBttn;

	public ButtonLocked OtherInsideBttn;

	public ButtonLocked OtherFlyingBttn;

	public UILabel OtherParkedLabel;

	public UILabel OtherInsideLabel;

	public UILabel OtherFlyingLabel;

	[Space(10f)]
	public ButtonLocked[] PresetBttns;

	public int IdxFirstPresetSliderBttn;

	public Transform PresetWindDirGraphicsParent;

	public UISprite PresetWindVectors;

	public float PresetWindVectorsBaseY;

	public float PresetWindVectorsRegularLenInv;

	public float PresetWindVectorsMaxLen;

	[Space(3f)]
	public GameObject PresetNoteLightningEpilepsy;

	public GameObject PresetNoteLightningUnavailable;

	[Space(10f)]
	public ButtonLocked SystemsItemBttn;

	[Space(10f)]
	public ButtonLocked AirTrafficItemBttn;

	public ButtonLocked[] AirTrafficBttns;

	public int IdxFirstAirTrafficRegularBttn;

	[Space(10f)]
	public ButtonLocked EnemiesItemBttn;

	public ButtonLocked[] EnemiesToAddBttns;

	public string[] EnemiesTypesFullNames;

	[Space(3f)]
	public UIDraggablePanel EnemiesAddedPanel;

	public string EnemiesAddedGenericFuncName;

	public Transform EnemiesAddedHiddenParent;

	[Space(3f)]
	public GameObject GroupSelectedEnemy;

	public UILabel TitleSelectedEnemyLabel;

	public GameObject EnemyConfigSelectedCommonLight;

	[Space(3f)]
	public GameObject EnemyCfgMainRoller;

	public UILabel EnemyCfgMainTitleLabel;

	public UILabel EnemyCfgMainOptionLabel;

	public UILabel EnemyCfgMainValueLabel;

	[Space(3f)]
	public GameObject EnemyCfgAuxRoller;

	public UILabel EnemyCfgAuxTitleLabel;

	public UILabel EnemyCfgAuxOptionLabel;

	public UILabel EnemyCfgAuxNumValueLabel;

	public UILabel EnemyCfgAuxLocValueLabel;

	public GameObject EnemyCfgAuxLocOccupied;

	[Space(3f)]
	public GameObject EnemyInfoEvadeMissiles;

	[Space(3f)]
	public GameObject SubGroupEnemyCfgInfo;

	public UILabel[] EnemyCfgInfoLabels;

	public string[] EnemyCfgTitles;

	[Space(10f)]
	public GameObject PrefabGenericListBttn;

	public int GenericListBttnIdxLight;

	public float GenericListStride;

	[Space(10f)]
	public string NameNewUpdatedLabel;

	public GameObject TemplateNewUpdatedLabel;

	public Vector3 LocalPosNewUpdatedLabel;

	public Vector3 LocalScaleNewUpdatedLabel;

	[Space(10f)]
	public UISprite[] CloseBttnsSprites;

	private UIManagerTG uiManager;

	private MissionsManager missionsMng;

	private ControllableItem startVehicleItem;

	private PresetItem startPresetItem;

	private ConfigurableItem crtSelectedItem;

	private ControllableItem crtSelectedOtherVehItem;

	private LocationItem crtSelectedLocationItem;

	private BaseItem crtToUnlockItem;

	private ArrayR<CustomItem> crtCustomItems;

	private readonly int[] crtCustomCategsEnabled;

	private ArrayR<int> cachedCrtCustomItemSiblingsIndices;

	private bool dataFilled;

	private int currentFFConfig;

	private int currentFFPrepConfig;

	private int lastSavedFFConfig;

	private string liveriesCategName;

	private string colorCategName;

	private string offenseCategName;

	private string specialCategName;

	private bool customCategButtonsNamesChanged;

	private Vector3 pointerLocalPos;

	private Vector3 pointerLocalScale;

	private Vector3 markerLocalPos;

	private Vector3 markerLocalScale;

	private Vector3 markerOtherLocalPos;

	private Color colorInUse;

	private Color colorLocked;

	private Vector3 otherVehiclesBttnLightScale;

	private CustomItem lightningCustomItem;

	private FFParamType enemyLocConflict;

	private float timeLastRollerSound;

	private float tempCrtDragDelta;

	private float tempOffsetAirportLoc;

	private Useful.TripleDataInt exceptionNumber;

	private const float DiscreteDragDelta = 0.01f;

	public const int DefaultLocRunwayCode = 1;

	public const int DefaultLocApproachCode = 10;

	public const int DefaultLocHeading = 360;

	public const int DefaultLocSpeed = 500;

	public const int DefaultLocAltitude = 2500;

	public const int DefaultLocMaxAltitude = 6000;

	public const int DefaultLocDistance = 1000;

	public const int DefaultLocMaxDistance = 20000;

	public const float HeightSuppliesAirdrop = 1.26f;

	public static readonly string[] FlagsConst;

	public static readonly string FlagLocAutoPilotOn;

	public static readonly string FlagLocDoorsOpened;

	public static readonly string FlagLocEnginesOn;

	public static readonly string FlagLocCargoDoorFlat;

	public static readonly string FlagLocInMotionTakeOff;

	public static readonly string FlagLocJATODeployed;

	public static readonly string FlagLocVTOLMode;

	public static readonly string FlagNone;

	private static readonly string CustomizationTitle;

	private static readonly string LegacyStartLocation;

	private static readonly string LegacyLocStands;

	private static readonly string LegacyLocStandsEngON;

	private static readonly string LegacyLocHighAbove;

	private const int ParkedLocationIndexNotUsed = -2;

	private static readonly string FFSavedKey;

	private static readonly string SelPresetKey;

	private static readonly string SelStartLocKey;

	private static readonly string SelStartVehKey;

	private static readonly string ReimbursedAPARKey;

	private ControllableItem CrtControllableItem => null;

	private PresetItem CrtPresetItem => null;

	private WarManager WarManager => null;

	private EnemiesConfig EnemiesConfig => null;

	public void OneTimeInit(UIManager manager)
	{
	}

	public override void SetActive(bool value)
	{
	}

	private void OnEnable()
	{
	}

	private bool SaveConfiguration()
	{
		return false;
	}

	private void LoadConfiguration()
	{
	}

	private void MarkAirportsUsedSpecialLocations(bool resetOnly = false, bool setExceptionNumbers = true)
	{
	}

	private void CompleteConfiguration()
	{
	}

	private void EnsureProperAircraftLocation(ControllableItem aircraftItem)
	{
	}

	private void SetBasicConfiguration()
	{
	}

	private void SetExceptionNumber1(int data1)
	{
	}

	private void SetExceptionNumber2()
	{
	}

	private void SetExceptionNumber2(int data2)
	{
	}

	private void SetExceptionNumber3(int data3)
	{
	}

	public void PrepareFreeFlightMission(Mission freeFlight)
	{
	}

	private void FreeFlightSetupPreset(Mission freeFlight)
	{
	}

	private void FreeFlightSetupTraffic(Mission freeFlight)
	{
	}

	private bool FreeFlightProcessWorldSpacePosition(ControllableItem vehicleItem, ref Vector3 posWS, ref Vector3 eulers, Mission freeFlight = null, ArrayR<Vector3> posOthersInFlight = null)
	{
		return false;
	}

	private void FreeFlightProcessVehiclesForCargoBay(ControllableItem cargoVehicle, int msObjIdCargoVehicle, ArrayR<ControllableItem> addedVehiclesItems)
	{
	}

	private void FreeFlightSetupGlobalCargo(Mission freeFlight, ref int nextUniqueId)
	{
	}

	private void FreeFlightSetupEnemySAM(Mission freeFlight, ref int nextUniqueId, EnemiesConfig enemiesConfig, int idxLocation, string configString)
	{
	}

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}

	public bool IsCustomItemInUse(FFParamType itemType, string controllableUnlockId)
	{
		return false;
	}

	public void DisplayUnlockDialog(BaseItem toUnlockItem, string itemCategoryName)
	{
	}

	public void DisplayCantUnlockDialog(string dependencyName, string itemCategoryName)
	{
	}

	public bool UnlockCurrentItem()
	{
		return false;
	}

	public void DisplayUseDependencyDialog(DependecyCustomItem dependecy)
	{
	}

	private void BeginReimbursement()
	{
	}

	public void EndReimbursement()
	{
	}

	private void OnSelectTurbopropAircraft(GameObject sender)
	{
	}

	private void OnSelectOtherAirVehicles(GameObject sender)
	{
	}

	private void OnSelectGroundVehicles(GameObject sender)
	{
	}

	private void OnSelectWaterVehicles(GameObject sender)
	{
	}

	private void OnSelectToDAndWeather(GameObject sender)
	{
	}

	private void OnSelectSystemsAndFeats(GameObject sender)
	{
	}

	private void SelectCategory(UIDraggablePanel category, GameObject sender, bool clickSound = true)
	{
	}

	private void RefreshVehicleCategoryBttnState(ButtonLockedEx categoryBttn, ControllableItem[] vehicleItems)
	{
	}

	private void RefreshVehicleCategoryBttnState(ControllableItem vehicleItem)
	{
	}

	private void RefreshPresetCategoryBttnState()
	{
	}

	private void RefreshSystemsAndFeatsCategoryBttnState()
	{
	}

	private void RefreshAllCategoryBttnsStates()
	{
	}

	private void OnSelectAircraft(GameObject sender)
	{
	}

	private void OnSelectGroundVehicle(GameObject sender)
	{
	}

	private void OnSelectPreset(GameObject sender)
	{
	}

	private void OnSelectSystems(GameObject sender)
	{
	}

	private void OnSelectAirTraffic(GameObject sender)
	{
	}

	private void OnSelectEnemies(GameObject sender)
	{
	}

	private void ShowMainParams(GroupParamsKind kind, GameObject sender, ButtonLockedEx categBttn)
	{
	}

	private void OnUnlockMainItem()
	{
	}

	private void OnCloseMainParams()
	{
	}

	private void HideMainParams()
	{
	}

	private void RefreshMainParamsLightsColor(bool refreshCustomCategLights = false)
	{
	}

	private void RefreshSliderLightsColor(Transform graphicsParent, Color color)
	{
	}

	private void RefreshLockVisualState(BaseItem item, UIButton unlockBttn, string unlockSubLabel = null)
	{
	}

	private string ShowVehicleMainParams(string subTitle)
	{
		return null;
	}

	private void FillStats(ControllableItem vehicleItem)
	{
	}

	private string GetStatsDistString(float distM, bool closeDist = true, bool decimalPoint = true, bool isVTOL = false)
	{
		return null;
	}

	private string GetStatsSpeedString(float speedKMH, bool isVTOL = false)
	{
		return null;
	}

	private void OnUseAtStart()
	{
	}

	private bool SetAsStartVehicle(ControllableItem vehicleItem, bool ensureAbsoluteLocation = false)
	{
		return false;
	}

	private void OnUsage(GameObject sender)
	{
	}

	private void OnUseNot()
	{
	}

	private void RefreshUsageButtons(ControllableItem vehicleItem, ButtonLocked highlightUseBttn = null, bool highlightActiveBttn = false)
	{
	}

	private void OnExpandVehParamsGroups(GameObject sender)
	{
	}

	private void SelectExpandPattern(int idxExpandPattern = 5)
	{
	}

	private void ExpandBttnChangeState(int idxExpandBttn, bool expand)
	{
	}

	private void ShowLocationsGroup(bool show)
	{
	}

	private void OnSelectLocation(GameObject sender)
	{
	}

	private void SelectLocation(LocationItem locItem)
	{
	}

	private void OnUnlockLocation()
	{
	}

	private void OnConfigLocation(GameObject sender)
	{
	}

	private void ShowConfigLocation(int idxLocConfig)
	{
	}

	private void OnSelectParkedSubLoc(GameObject sender)
	{
	}

	private void OnSelectRunwaySubLoc(GameObject sender)
	{
	}

	private void OnSelectApprSubLoc(GameObject sender)
	{
	}

	private void SetAirportSubLocation(GameObject sender, FFParamType locType)
	{
	}

	private void OnSelectOptionSubLoc(GameObject sender)
	{
	}

	private void SetSubLocOption(GameObject sender)
	{
	}

	private void RefreshSubLocOptions(ControllableItem vehicleItem)
	{
	}

	private void OnSelectHeadingSubLoc(AxSimpleDrag.DragData dragData)
	{
	}

	private void SetOrRefreshSubLocHeading(int notches, int show0Check1Set2 = 0)
	{
	}

	private void ResetSubLocHeadingLabels()
	{
	}

	private void OnSelectSpeedSubLoc(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnSelectAltitudeSubLoc(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnSelectDistanceSubLoc(AxSimpleDrag.DragData dragData)
	{
	}

	private void SetOrRefreshSubLocFlightParam(int notches, int speed0Alt1Dist2All3, bool forceRefreshUnit = false)
	{
	}

	private bool RefreshSubLocSpeed(ref int valMetric, int notches = 0, MissionsManager.VehiclePrepPrms prepPrms = null)
	{
		return false;
	}

	private bool RefreshSubLocAltitude(ref int valMetric, int notches = 0)
	{
		return false;
	}

	private bool RefreshSubLocDistance(ref int valMetric, int notches = 0)
	{
		return false;
	}

	private bool ProcessSubLocFlightParam(ref int valMetric, int notches, int inc, float conv, UILabel valueLabel, float valMin, float valMax)
	{
		return false;
	}

	private void ShowConfigLocationCommonLight(int idxLocConfig, bool isUsingThisConfig = false, bool isAirport = true)
	{
	}

	private void ShowConfigSubLocItems(bool parkedRunwayAppr, bool inFlight)
	{
	}

	private void ShowConfigSubLocSpeedRoller(bool approach)
	{
	}

	private void ShowConfigSubLocParamsOrNote(int idxLocConfig, bool isUsingThisConfig = false, bool canUseThisConfig = true)
	{
	}

	private void OnSelectParkedGndVeh(GameObject sender)
	{
	}

	private void SetOrRefreshGndVehParking(int refresh0Apron1Lot2)
	{
	}

	private void ResetGndVehParkingBttnsState()
	{
	}

	private void ShowConfigGndLocationCommonLight(bool available, bool isUsingThisConfig = false)
	{
	}

	private void ShowConfigGndSubLocItems(bool show)
	{
	}

	private void RefreshLocationLightsColor(LocationItem locItem)
	{
	}

	private void ShowOtherVehiclesGroup(bool show)
	{
	}

	private void OnSelectOtherVehicle(GameObject sender)
	{
	}

	private void ShowConfigOtherVehicle(ControllableItem otherVehicleItem, ButtonGeneric bttnOtherVehicle)
	{
	}

	private void OnSelectConfigOtherVehicle(GameObject sender)
	{
	}

	private void ShowOtherVehiclesCommonLight(ButtonGeneric bttnOtherVehicle, bool isNearThisOther = false)
	{
	}

	private void RefreshOthersLightsColor()
	{
	}

	private void StepPrepareUseVehicleFromNewLocation(ControllableItem vehicleItem)
	{
	}

	private void StepPrepareUseVehicleFromNewLocation(ControllableItem vehicleItem, LocationItem locItem, string prevLocUnlockId)
	{
	}

	private void StepPrepareUseVehicleNearOther(ControllableItem vehicleItem, ControllableItem otherVehicleItem, string prevOtherUnlockId)
	{
	}

	private void StepVisualsUseVehicleFromNewLocation(ControllableItem vehicleItem)
	{
	}

	private void StepVisualsUseVehicleFromNewLocation(ControllableItem vehicleItem, int idxLocConfig, bool isAirport = true)
	{
	}

	private void StepVisualsUseVehicleNearOther(ControllableItem vehicleItem)
	{
	}

	private void SetDefaultVehicleLocation(ControllableItem vehicleItem, ControllableItem otherVehicleItem = null, bool runVisualsStep = false)
	{
	}

	private bool EnsureVehicleAbsoluteLocation(ControllableItem vehicleItem, ControllableItem otherVehicleItem = null, bool runVisualsStep = false)
	{
		return false;
	}

	private bool UpdateRelationsWithOtherVehicles(ControllableItem vehicleItem, bool unlinkOthersFromIt = true, bool remFromOtherCargoBay = true, bool clearOthersFromCargoBay = true)
	{
		return false;
	}

	private void OnCloseLocationAndOthers()
	{
	}

	private void OnSelectCustomCateg(GameObject sender)
	{
	}

	private void OnSelectVehCustomItem(GameObject sender)
	{
	}

	private void SelectVehCustomItem(CustomItem customItem)
	{
	}

	private CustomItem UseVehCustomItem(CustomItem customItem, FFParam prm, bool use)
	{
		return null;
	}

	private void RefreshCustomCategLight(CustomItem.Categ categ, bool highlight = false)
	{
	}

	private void RefreshHighlightedCustomCategLight()
	{
	}

	private void ChangeCustomCategBttnName(int idxCustomCateg, string nameCateg)
	{
	}

	private void OnFuelLoad(AxSimpleDrag.DragData dragData)
	{
	}

	private void RefreshFuelLoadTextAndVisuals(bool categ, bool descr, ControllableItem vehicleItem = null)
	{
	}

	private void OnClearCargoBay()
	{
	}

	private int CheckStoreInsideCargoBay(bool store, BaseItem toStoreItem, ControllableItem cargoVehicleItem, MissionsManager.VehiclePrepPrms cargoVehiclePrepPrms = null)
	{
		return 0;
	}

	private bool RemoveAllFromCargoBay(ControllableItem cargoVehicleItem, FFParam cargoParam = null, string[] storedCargoUnlockIds = null, bool keepOwnCargo = false)
	{
		return false;
	}

	private void EnsureProperCargoBayState(ControllableItem cargoVehicleItem)
	{
	}

	private bool IsTransportableCargoItemSlim(CustomItem customItem)
	{
		return false;
	}

	private bool IsTransportableCargoItemFull(CustomItem customItem)
	{
		return false;
	}

	private void RefreshClearCargoBayItem(FFParam cargoParam = null)
	{
	}

	private void RefreshCargoBayStateTexts(bool categ, bool descr, ControllableItem cargoVehicleItem = null)
	{
	}

	private void OnColorHueChange(float sliderVal)
	{
	}

	private void OnColorSatChange(float sliderVal)
	{
	}

	private void OnColorBrightChange(float sliderVal)
	{
	}

	private void OnColorGlossChange(float sliderVal)
	{
	}

	private void RefreshColor(int idxChannel = -1, float sliderVal = 0f)
	{
	}

	private void OnCloseSelectedCustomCateg()
	{
	}

	private void ShowPresetMainParams()
	{
	}

	private void OnSelectPresetCustomItem(GameObject sender)
	{
	}

	private void OnFogDensity(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnWindStrength(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnWindDirection(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnLightningFreq(AxSimpleDrag.DragData dragData)
	{
	}

	private FFParam OnWeatherSlider(FFParamType prmType, float delta, bool circular = false)
	{
		return null;
	}

	private void RefreshWindVectors(string windStrengthParamVal = null)
	{
	}

	private void RefreshLightningNotes(FFParam lightningParam = null)
	{
	}

	private void ShowSystemsAndFeatsMainParams()
	{
	}

	private void OnSelectBasicCustomItem(GameObject sender)
	{
	}

	private void OnAirTrafficDensity(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnAirParkingDensity(AxSimpleDrag.DragData dragData)
	{
	}

	private void UseTrafficSlider(FFParamType prmType, float delta)
	{
	}

	private void ShowEnemiesMainParams()
	{
	}

	private void OnAddEnemy(GameObject sender)
	{
	}

	private void OnRemSelEnemy()
	{
	}

	private void OnSelectEnemy(GameObject sender)
	{
	}

	private void OnCloseEnemyConfig(GameObject sender)
	{
	}

	private void RefreshEnemyTypesNumAdded()
	{
	}

	private void RefreshAddedEnemiesList()
	{
	}

	private void RefreshAddedEnemyActivationLabel(ButtonGeneric bttnEnemy, FFParam prmEnemyAdded, int activationOption = -1)
	{
	}

	private void ShowConfigEnemy(ButtonGeneric bttnEnemy, bool open)
	{
	}

	private void RefreshEnemyType(FFParamType enemyType, bool modifyUse, CustomItem customItem = null, FFParam prmEnemyType = null)
	{
	}

	private int GetIdxFirstUnusedEnemyOfType(FFParamType enemyType, out int numTotal, out int numAdded)
	{
		numTotal = default(int);
		numAdded = default(int);
		return 0;
	}

	private void ShowAddedEnemiesCommonLight(ButtonGeneric bttnAddedEnemy, bool isSelected)
	{
	}

	private ButtonGeneric GetCrtSelectedEnemyButton()
	{
		return null;
	}

	private FFParam GetCrtSelectedEnemyParams()
	{
		return null;
	}

	private FFParamType GetEnemyTypeFromEnemyAdded(FFParamType enemyAdded, out int idEnemyAdded)
	{
		idEnemyAdded = default(int);
		return default(FFParamType);
	}

	private string GetEnemyAddedFullName(FFParamType enemyAdded)
	{
		return null;
	}

	private void OnConfigEnemyLoc(GameObject sender)
	{
	}

	private void OnConfigEnemyTgt(GameObject sender)
	{
	}

	private void OnConfigEnemyAct(GameObject sender)
	{
	}

	private void OnConfigEnemyDeact(GameObject sender)
	{
	}

	private void OnConfigEnemyMssl(GameObject sender)
	{
	}

	private void ShowSubConfigEnemy(GameObject sender, int idxMainConfig = 0, int idxAuxConfig = 0)
	{
	}

	private void ShowHideEnemyConfigInfo(bool show)
	{
	}

	private void OnSelectEnemyOptionsMain(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnSelectEnemyOptionsAux(AxSimpleDrag.DragData dragData)
	{
	}

	private void UseEnemyOptionsRoller(AxSimpleDrag.DragData dragData, int main0Aux1)
	{
	}

	private void ResolveEnemyLocationConflict()
	{
	}

	private bool RefreshSubConfigEnemy(int idxMainConfig, FFParam prmEnemyAdded = null)
	{
		return false;
	}

	private void RefreshSysAndFeatsUseAndHighlights(bool refreshUse = true)
	{
	}

	private void RefreshSysAndFeatsItemBttnText(ConfigurableItem item, bool useCrtCustomItems)
	{
	}

	private bool IsCrtSelectedItem(ConfigurableItem item)
	{
		return false;
	}

	private BaseItem FindItem(BaseItem[] items, string unlockId)
	{
		return null;
	}

	private CustomItem FindCustomItem(string unlockId)
	{
		return null;
	}

	private CustomItem FindCustomItem(FFParamType prmType)
	{
		return null;
	}

	private CustomItem FindCrtCustomItem(string unlockId)
	{
		return null;
	}

	private CustomItem FindCrtCustomItem(FFParamType prmType)
	{
		return null;
	}

	private LocationItem FindLocationItem(string unlockId)
	{
		return null;
	}

	private ConfigurableItem FindConfigurableItem(ConfigurableItem[] items, ButtonLocked itemBttn)
	{
		return null;
	}

	private ControllableItem FindControllableItem(string unlockId, int searchPattern = 2)
	{
		return null;
	}

	private ButtonGeneric FindOtherVehicleBttn(string vehicleUnlockId)
	{
		return null;
	}

	private CustomItem AddCrtCustomItem(FFParam param, string unlockId = null, bool checkId = true, bool warnNotFound = true)
	{
		return null;
	}

	private CustomItem AddCrtCustomItemVeh(FFParam param, string unlockId = null)
	{
		return null;
	}

	private void AddShowAllCrtCustomItems(bool checkId = true, bool warnNotFound = true)
	{
	}

	private bool SelectBasicCustomItem(GameObject sender)
	{
		return false;
	}

	private bool SelectBasicCustomItem(CustomItem customItem)
	{
		return false;
	}

	private void FindCustomItemSiblings(CustomItem customItem, CustomItem[] otherCustomItems)
	{
	}

	private bool RefreshUseBasicConfigurableItem(ConfigurableItem item = null, bool syncCustomItems = false)
	{
		return false;
	}

	private void DraggablePanelStartSetup(UIDraggablePanel panel, Transform hiddenParent)
	{
	}

	private void DraggablePanelAddElement(UIDraggablePanel panel, Transform button, float stride, ref float y)
	{
	}

	private ButtonGeneric DraggablePanelAddGenericButton(UIDraggablePanel panel, Transform hiddenParent, float stride, ref float y, string funcName, string label, string data)
	{
		return null;
	}

	private void DraggablePanelFinishSetup(UIDraggablePanel panel)
	{
	}

	private void EncodeDataIntoGenericButton(ButtonGeneric bttn, string data)
	{
	}

	private string ExtractDataFromGenericButton(ButtonGeneric bttn)
	{
		return null;
	}

	private FFParam UseSlider(ConfigurableItem item, FFParamType prmType, float delta, bool circular = false, float linearLim = 1f, CustomItem customItem = null)
	{
		return null;
	}

	private int DragDiscreteNotches(AxSimpleDrag.DragData dragData, bool vertical = true, float dragDeltaMultiplier = 1f)
	{
		return 0;
	}

	private void SetNewUpdatedLabel(ButtonLocked bttn, BaseItem.AdditionStatus addedStat, bool checkIfExists)
	{
	}

	private void HighlightItem(BaseItem item, UISprite commonLight)
	{
	}

	private void HighlightBttn(ButtonLocked bttn, UISprite commonLight)
	{
	}

	private void HighlightNone()
	{
	}
}
