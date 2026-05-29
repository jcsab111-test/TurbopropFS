using System;
using UnityEngine;

public class MenuFreeFlight : MenuBaseMain
{
	[Serializable]
	public class BaseItem
	{
		public string Name;

		public string UnlockId;

		public UIButtonMessage Button;

		public GameObject Lock;

		public string ReliablePrefabName => null;

		public virtual string FamilyName => null;

		public virtual void RemoveLock()
		{
		}
	}

	[Serializable]
	public class ConfigurableItem : BaseItem
	{
		public FFParam[] Params;

		public virtual void Load(bool firstPrmIsLoc = false)
		{
		}

		public virtual void Save(bool firstPrmIsLoc = false)
		{
		}
	}

	[Serializable]
	public class ControllableItem : ConfigurableItem
	{
		[Space(5f)]
		public string NameFamily;

		[Space(5f)]
		public GameObject Highlight;

		[Space(5f)]
		public int ParkedLocationIndex;

		[TextArea(2, 7)]
		public string Stats;

		public bool IsUsed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public FFParamType Location
		{
			get
			{
				return default(FFParamType);
			}
			set
			{
			}
		}

		public override string FamilyName => null;

		public override void Load(bool firstPrmIsLoc = false)
		{
		}

		public override void Save(bool firstPrmIsLoc = false)
		{
		}
	}

	[Serializable]
	public struct RelocateCustomItemButton
	{
		public string UnlockId;

		public float LocalPosX;

		public float LocalPosY;

		public static void PerformRelocation(CustomItem customItem, RelocateCustomItemButton[] relocateButtons)
		{
		}
	}

	[Serializable]
	public sealed class AircraftItem : ControllableItem
	{
		[Space(5f)]
		public RelocateCustomItemButton[] RelocateButtons;
	}

	[Serializable]
	public sealed class VehicleItem : ControllableItem
	{
	}

	public enum StartLocType
	{
		Airport = 0,
		Island = 1
	}

	[Serializable]
	public sealed class StartLocItem : ConfigurableItem
	{
		public StartLocType LocType;

		[HideInInspector]
		public Airport Airport;
	}

	[Serializable]
	public sealed class TimeOfDayItem : ConfigurableItem
	{
		public int TimeOfDayUniqueId;

		public int WeatherUniqueId;

		public TimeWeatherManager.TimeOfDayPreset GetTimeOfDayPreset()
		{
			return null;
		}
	}

	[Serializable]
	public sealed class CustomColorItem : ConfigurableItem
	{
		[HideInInspector]
		public ControllableItem ControllableParentItem;
	}

	[Serializable]
	public sealed class CustomItem : BaseItem
	{
		public GameObject Highlight;

		public FFParamType ItemType;

		public bool PreventUncheck;

		public bool ValueSlider;

		public bool ToUseByDefault;

		public int LeadItemUniqueId;

		public bool DistinguishByFamilyName;

		public bool IsLeadItem => false;

		public bool DisableAfterUnlock => false;

		public int IsUsed
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public override void RemoveLock()
		{
		}

		public void Show(bool show)
		{
		}

		public void DisplayParametricValue(FFParam param, bool checkId = false)
		{
		}
	}

	[Serializable]
	public sealed class ParamsContainer
	{
		public GameObject Container;

		public UILabel StatsValues;

		public void Show(bool show, string stats)
		{
		}
	}

	public UICheckbox MenuCheckbox;

	[Space(5f)]
	public bool TestIgnoreSavedConfig;

	[Space(5f)]
	public UILabel ParamsCrtName;

	public ParamsContainer[] ParamsContainers;

	[Space(5f)]
	public AircraftItem[] AircraftItems;

	[Space(3f)]
	public UIButton AircraftStartWith;

	public UIButton AircraftParked;

	public UILabel AircraftParkedLabel;

	public UIButton AircraftNotUsed;

	public Transform HighlightAircraftUsage;

	public Transform MarkerStartAircraft;

	[Space(5f)]
	public VehicleItem[] VehicleItems;

	[Space(3f)]
	public UIButton VehicleInsideAircraft;

	public UIButton VehicleParked;

	public UILabel VehicleParkedLabel;

	public UIButton VehicleNotUsed;

	public Transform HighlightVehicleUsage;

	[Space(5f)]
	public StartLocItem[] StartLocItems;

	[Space(3f)]
	public Transform HighlightStartLoc;

	public Transform FirstRunwayBttnsContainer;

	public float HighAboveDistGnd;

	[Space(5f)]
	public TimeOfDayItem[] TimeOfDayItems;

	[Space(3f)]
	public Transform HighlightTimeOfDay;

	public UISprite WindVectors;

	public float WindVectorsBaseY;

	public float WindVectorsRegularLenInv;

	public float WindVectorsMaxLen;

	[Space(5f)]
	public ConfigurableItem[] SystemItems;

	[Space(3f)]
	public Transform HighlightSystemItems;

	public int TrafficSystemIdx;

	[Space(5f)]
	public CustomItem[] CustomItems;

	[Space(5f)]
	public CustomColorItem ColorItem;

	public UISlider ColorHueSlider;

	public UISlider ColorSatSlider;

	public UISlider ColorBrightSlider;

	public UISlider ColorGlossSlider;

	public UILabel ColorHueNumeric;

	public UILabel ColorSatNumeric;

	public UILabel ColorBrightNumeric;

	public UILabel ColorGlossNumeric;

	public UISprite ColorPreview;

	public UISprite ColorGlossPreview;

	public UISprite ColorSprite;

	public UISprite ColorGlossSprite;

	[Space(5f)]
	public GameObject InPersonNote;

	public GameObject EpilepsyNote;

	private bool dataFilled;

	private bool wasSavedBefore;

	private int currentFFConfig;

	private int lastSavedFFConfig;

	private MissionsManager missionsMng;

	private UIManager uiManager;

	private AircraftItem selectedAircraft;

	private ArrayR<AircraftItem> usedAircraft;

	private VehicleItem selectedVehicle;

	private StartLocItem selectedStartLocation;

	private TimeOfDayItem selectedTimeOfDay;

	private ConfigurableItem selectedConfigurable;

	private object crtItemForUnlock;

	private string vehicleInCargo;

	private string prevPrmIslandStartLoc;

	private string prevPrmAirportStartLoc;

	private Vector3 highlightAircraftUsageLocalScale;

	private Vector3 highlightVehicleUsageLocalScale;

	private Vector3 highlightStartLocLocalScale;

	private Vector3 highlightTimeOfDayLocalScale;

	private Vector3 highlightSystemItemsLocalScale;

	private Vector3 markerStartAircraftLocalPos;

	private Vector3 markerStartAircraftLocalScale;

	private Vector4 colorHSBG;

	private bool colorToSave;

	private bool programmaticUsageCallback;

	private float firstRnwBttnsContXOffset;

	private const int Idx4x4 = 0;

	private const int IdxFlatbed = 1;

	private const int IdxAPC = 2;

	private const int Idx8x8 = 3;

	private const int IdxFuelTruck = 4;

	private const int TotalNumVehicles = 5;

	private const float HeightSuppliesAirdrop = 1.26f;

	private static readonly string StartLocStandsEngON;

	private static readonly string StartLocHighAbove;

	private static readonly string FFSavedKey;

	private static readonly string SelStartLocKey;

	private static readonly string SelTimeOfDayKey;

	private static readonly string PVColorKey;

	private static readonly string ReimbursedAPARKey;

	public void OneTimeInit(UIManager manager)
	{
	}

	public override void SetActive(bool value)
	{
	}

	private void SaveFreeFlightConfiguration()
	{
	}

	private void OnEnable()
	{
	}

	private void BeginReimbursement()
	{
	}

	public void EndReimbursement()
	{
	}

	public void PrepareFreeFlightMission(Mission freeFlight)
	{
	}

	public bool IsCustomItemInUse(FFParamType itemType, string controllableName)
	{
		return false;
	}

	public bool UnlockCurrentItem()
	{
		return false;
	}

	private void OnSelectAircraft(GameObject sender)
	{
	}

	private void OnAircraftUsage(GameObject sender)
	{
	}

	private bool UseAircraft(FFParamType usage)
	{
		return false;
	}

	private void PrepAircraftForUse(bool afterLoad)
	{
	}

	private void OnSelectVehicle(GameObject sender)
	{
	}

	private void OnVehicleUsage(GameObject sender)
	{
	}

	private void ProcessLocationIndex(ref int locIdx, UILabel label, bool cycleThrough)
	{
	}

	private void OnFuelLoadAircraft(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnFuelLoadVehicle(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnSelectStartLoc(GameObject sender)
	{
	}

	private int ExtractRunwayIndex(string prmValue, out bool isBackDir, out bool isApproach)
	{
		isBackDir = default(bool);
		isApproach = default(bool);
		return 0;
	}

	private string EncodeRunway(int indexRunway, bool isBackDir, bool isApproach)
	{
		return null;
	}

	private void OnSelectTimeOfDay(GameObject sender)
	{
	}

	private void OnSelectSystem(GameObject sender)
	{
	}

	private void OnSelectCustomItem(GameObject sender)
	{
	}

	private void LoadColor()
	{
	}

	private void SaveColor()
	{
	}

	private void OnModifyColor()
	{
	}

	private void OnBackFromModifyColor()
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

	private void RefreshColor(bool spritesPreviewOnly = false)
	{
	}

	private void SetHighlight(Transform itemTransform, Transform highlight, Vector3 highlightLocalScale = default(Vector3))
	{
	}

	private void ShowConfigurableParams(ConfigurableItem item)
	{
	}

	private void ClearCargoForItem(BaseItem item)
	{
	}

	private void RemoveAllVehiclesFromBay()
	{
	}

	private bool HasCargoInItsBay(ControllableItem controllable)
	{
		return false;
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

	private void RefreshWindVectors(string windStrengthParam = null)
	{
	}

	private void RefreshEpilepsyNote(FFParam lightningParam = null)
	{
	}

	private void OnAirTrafficDensity(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnAirParkingDensity(AxSimpleDrag.DragData dragData)
	{
	}

	private FFParam OnTrafficSlider(FFParamType prmType, float delta)
	{
		return null;
	}

	private FFParam UseSlider(ConfigurableItem item, FFParamType prmType, float delta, bool circular = false, float linearLim = 1f)
	{
		return null;
	}

	private void OnCloseConfigurableParams()
	{
	}

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}
}
