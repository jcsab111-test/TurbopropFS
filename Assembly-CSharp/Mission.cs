using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Mission : MonoBehaviour, IDamageReceiver
{
	[Serializable]
	public enum MsTypeParam : byte
	{
		None = 0,
		UserControlled = 1,
		SetInFlight = 2,
		RoutePoints = 3,
		AutoPilotInitial = 4,
		SetInMotion = 10,
		FuelQuantity = 45,
		AuxFuelTanks = 46,
		RefuelableInFlight = 48,
		EnginesInitialRPM = 50,
		DoorsInitialStates = 60,
		VTOLInitialState = 70,
		Livery = 80,
		Interior = 81,
		CustomColor = 84,
		AIParams = 130,
		FactoryRestricted = 147,
		NotUnderTempObj = 148,
		SetOcclusion = 149,
		EnableChildItem = 150,
		EnableSkyhook = 152,
		EnableCargoHook = 153,
		EnableParachute = 154,
		EnableSignalDetector = 155,
		EnableHoists = 156,
		EnableFlaresChaffs = 157,
		EnableMissileDetector = 158,
		EnableJATO = 159,
		ModMissionData = 160,
		SetAsChild = 180,
		SetInTransport = 181,
		CreateIfUnlocked = 190,
		TestGunTarget = 200,
		EnemyConfiguration = 201,
		ExistingCheckpoint = 220
	}

	[Serializable]
	public struct MsParam
	{
		public MsTypeParam TypeParam;

		public string Value;

		public MsParam(MsTypeParam type, string val)
		{
			TypeParam = default(MsTypeParam);
			Value = null;
		}

		public float ParseFloatValue()
		{
			return 0f;
		}

		public int ParseIntValue()
		{
			return 0;
		}

		public float[] ParseMultipleFloatValues(string strValue = null)
		{
			return null;
		}

		public int[] ParseMultipleIntValues(string strValue = null)
		{
			return null;
		}

		public string[] SplitValues(string strValue = null)
		{
			return null;
		}

		public List<string> SplitMultilineValues()
		{
			return null;
		}

		public static bool operator ==(MsParam mp1, MsParam mp2)
		{
			return false;
		}

		public static bool operator !=(MsParam mp1, MsParam mp2)
		{
			return false;
		}
	}

	[Serializable]
	public class MsObj
	{
		public int UniqueId;

		public string Description;

		public int PrefabIdx;

		public string LocationString;

		public List<MsParam> Params;

		[HideInInspector]
		public GameObject GameObjReference;

		public static int NextUniqueId;

		public static int NextSpawnRefreshIdx;

		public bool IsSpawned => false;

		public int SpawnRefreshIdx { get; private set; }

		public static void IncrementNextUniqueId(MsObj mo)
		{
		}

		public MsObj()
		{
		}

		public MsObj(int uniqueId, string description)
		{
		}

		public MsObj(int uniqueId, MsObj src)
		{
		}

		public MsObj(int uniqueId, string description, int prefabIdx, bool isSpawned = false)
		{
		}

		public void EncodeLocation(Vector3 position, Vector3 eulers)
		{
		}

		public static void EncodeLocation(out string locationString, Vector3 position, Vector3 eulers)
		{
			locationString = null;
		}

		public bool ParseLocation(out Vector3 position, out Vector3 eulers)
		{
			position = default(Vector3);
			eulers = default(Vector3);
			return false;
		}

		public static bool ParseLocation(string locationString, out Vector3 position, out Vector3 eulers)
		{
			position = default(Vector3);
			eulers = default(Vector3);
			return false;
		}

		public int FindParamIdx(MsTypeParam typeParam)
		{
			return 0;
		}

		public ArrayR<int> FindParamsIndices(MsTypeParam typeParam)
		{
			return null;
		}
	}

	[Serializable]
	public struct PlanSteps
	{
		public string Text;
	}

	public enum EnemyThreatDescr
	{
		None = 0,
		Low = 1,
		Moderate = 2,
		Significant = 3,
		Severe = 4
	}

	[Serializable]
	public sealed class Reward
	{
		[Flags]
		public enum TypeCondition
		{
			Complete_Mission = 1,
			Complete_In = 2,
			Reach_All_Checkpoints = 4,
			No_Infractions = 8,
			Only_Minor_Infractions = 0x10,
			No_Severe_Infractions = 0x20,
			Special1 = 0x40,
			Special2 = 0x80
		}

		public string Description;

		[EnumFlags]
		public TypeCondition Conditions;

		public string CondParams;

		public string RewardParams;

		private int wonFlag;

		public bool IsWon
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsClaimed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public string[] SplitParamsStrings(bool parseReward)
		{
			return null;
		}

		public int ParseIntParam(bool parseReward, int idx, string[] strSplit = null)
		{
			return 0;
		}

		public float ParseFloatParam(bool parseReward, int idx, string[] strSplit = null)
		{
			return 0f;
		}

		public string ParseStringParam(bool parseReward, int idx, string[] strSplit = null)
		{
			return null;
		}

		public int GetNumWings(string[] strSplit = null)
		{
			return 0;
		}

		public void EditorSetNumWings(int numWings)
		{
		}

		public string GetRewardText()
		{
			return null;
		}

		public string[] ClaimRewardAndUnlocks(out int numWings, bool onSkip = false)
		{
			numWings = default(int);
			return null;
		}

		public bool HasUnlock(string unlockId)
		{
			return false;
		}

		public string GetConditionsString()
		{
			return null;
		}
	}

	public enum TypeGameplay
	{
		Empty = 0,
		Menu = 1,
		Viewer = 2,
		Generic = 9,
		FreeFlight = 10,
		Route = 20,
		CargoDrop = 30,
		CargoHook = 32,
		EmergencyLanding = 35,
		Flags = 40,
		Follow = 50
	}

	[Space(5f)]
	public TypeGameplay TypeOfMission;

	[Space(5f)]
	public string MissionCode;

	[TextArea(1, 2)]
	public string MissionTitle;

	[TextArea(1, 5)]
	public string MissionBriefing;

	[Space(8f)]
	public PlanSteps[] MissionPlan;

	public int PlanUpdateFromIdx;

	public bool MapHideInactiveCheckpoints;

	[Space(8f)]
	public LockState LockStatus;

	public string[] UnlocksIds;

	public Reward[] Rewards;

	[Space(8f)]
	public int TimeOfDayPreset;

	public int WeatherPreset;

	public TimeWeatherManager.Season Season;

	[Space(8f)]
	public float AirTrafficDensity;

	public float AirParkingDensity;

	public bool AirLocalFlights;

	public bool AirLongerFlights;

	[SerializeField]
	[HideInInspector]
	public List<MsObj> MissionObjects;

	private MissionsManager manager;

	private FollowCams cams;

	private ArrayR<Checkpoint> checkpoints;

	private ArrayR<Checkpoint> crtCheckpoints;

	private bool prepCheckpointsOnFirstUpdate;

	private int layerMaskControllable;

	private Controllable crtControllable;

	private PhysSystem[] physControllables;

	private List<ModMission> missionMods;

	public static readonly string UniqueIdMenuMission;

	public static readonly string UniqueIdViewer;

	public static readonly string UniqueIdFreeFlight;

	public int LastSpawnRefreshIdx => 0;

	public bool IsFreeFlightMission => false;

	public MissionsManager MissionsMng => null;

	public GameObject TempMissionObj
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public int UnlockCost => 0;

	public int SkipFee => 0;

	public Checkpoint FirstCrtCheckpoint => null;

	public ArrayR<Checkpoint> AllCheckpoints => null;

	public int NumCheckpoints { get; private set; }

	public int NumCheckpointsNoLanding => 0;

	public ArrayR<Controllable> Controllables { get; private set; }

	public Controllable CrtControllable
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int IdxCrtControllable => 0;

	public PhysSystem[] PhysControllables => null;

	private event CheckpointEventHandler changedCP
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void OneTimeInit(MissionsManager manager, FollowCams cams)
	{
	}

	private void SetCrtControllable(Controllable controllable)
	{
	}

	public MissionsManager.PrefabData UserAircraftPrefab()
	{
		return default(MissionsManager.PrefabData);
	}

	public MsObj GetMissionObject(int uniqueId)
	{
		return null;
	}

	public MsObj GetMissionObject(string description)
	{
		return null;
	}

	public MsObj GetMissionObject(GameObject gameObjReference)
	{
		return null;
	}

	public MsObj GetControlledMissionObject(int userControlledParam = 0)
	{
		return null;
	}

	public MsObj GetPrevMissionObject(ref int idxInList)
	{
		return null;
	}

	public MsObj GetNextMissionObject(ref int idxInList)
	{
		return null;
	}

	public GameObject GetMissionGameObject(int uniqueId)
	{
		return null;
	}

	public T GetComponentOfMissionObject<T>(int uniqueId) where T : Component
	{
		return null;
	}

	public T[] GetComponentsOfMissionObjects<T>() where T : Component
	{
		return null;
	}

	public Controllable GetControllableOfPhysType(PhysTypeSystem physType)
	{
		return null;
	}

	public Controllable GetControllableOfPhysSystem(PhysSystem physSystem)
	{
		return null;
	}

	public Checkpoint GetCheckpoint(int uniqueId)
	{
		return null;
	}

	public Checkpoint GetCheckpointByType(Checkpoint.CheckType typeCheckpoint, bool onlyNotCollected = false)
	{
		return null;
	}

	public UnlockAcquisition GetUnlock(int idx)
	{
		return null;
	}

	public int GetUnlockCost(int idx)
	{
		return 0;
	}

	public int GetUnlockCost(UnlockAcquisition unlock)
	{
		return 0;
	}

	public Reward FindUnlockAmongRewards(string unlockId)
	{
		return null;
	}

	public void CheckRewardsWon(float timerMission, int numCheckpointsReached)
	{
	}

	public void GetNextMissions(LinkedList<Mission> nextMissionsList, MissionsManager mng = null)
	{
	}

	public byte EncodeMissionStatus()
	{
		return 0;
	}

	public void DecodeMissionStatus(byte val)
	{
	}

	public void AdjustAnchorsMissionMods()
	{
	}

	public void CleanupAfterMission()
	{
	}

	public void PrepareBeforeMission()
	{
	}

	private void PrepMissionObject(MsObj mo)
	{
	}

	public int PrepAIRoute(List<string> valLines, List<ChasePoint.RoutePoint> route)
	{
		return 0;
	}

	private bool TrySetRelativePosition(MissionsManager.PrefabData prefabData, MsObj msObj, ref Vector3 pos, ref Vector3 eulers)
	{
		return false;
	}

	public void SaveOrClearCheckpoints(bool save)
	{
	}

	public void LoadCheckpoints()
	{
	}

	private void UnloadCheckpoints()
	{
	}

	private void PrepCheckpoints()
	{
	}

	public void AddCheckpointListener(CheckpointEventHandler eventHandler)
	{
	}

	public void RemoveCheckpointListener(CheckpointEventHandler eventHandler)
	{
	}

	public void NotifyCheckpointListeners(Checkpoint cp)
	{
	}

	public void Step1FreeFlightSetupPreset(int timeOfDayUniqueId, int idxSeason, float fogDensityLerp, float windStrength, float windHeading, float lightningFreq)
	{
	}

	public void Step2aFreeFlightSetupTraffic(float trafficDensity, float parkingDensity, bool localFlights, bool longerFlights)
	{
	}

	public void Step3FreeFlightSetupArray(out int nextUniqueId, out int nextUserControlled)
	{
		nextUniqueId = default(int);
		nextUserControlled = default(int);
	}

	public bool Step4FreeFlightSetupAircraft(ref int nextUniqueId, ref int nextUserControlled, MenuFreeFlightEx.ControllableItem aircraftItem, Vector3 posWS, Vector3 eulers, bool startAircraft = false)
	{
		return false;
	}

	public bool Step5FreeFlightSetupGroundVehicles(ref int nextUniqueId, ref int nextUserControlled, MenuFreeFlightEx.ControllableItem vehicleItem, Vector3 posWS, Vector3 eulers)
	{
		return false;
	}

	public void Step6FreeFlightSetupEnemy(ref int nextUniqueId, string prefabName, Vector3 pos, Vector3 eulers, string configString = null)
	{
	}

	public MsObj StepXFreeFlightSetupOtherObjects(ref int nextUniqueId, string prefabName, Vector3 pos, Vector3 eulers, bool posInContSpace = true)
	{
		return null;
	}

	public void SetLandingInFreeFlightMission(Runway runway, bool main)
	{
	}

	public void AddCheckpointInFreeFlightMission(int idxCP, Vector3 pos)
	{
	}

	public void RemoveCheckpointInFreeFlightMission(int idxCP)
	{
	}

	public bool RemoveAllCollectedCheckpointInFreeFlightMission()
	{
		return false;
	}

	public void CustomizeFreeFlightMission(MenuFreeFlight.TimeOfDayItem preset, MenuFreeFlight.ConfigurableItem traffic, ArrayR<MenuFreeFlight.AircraftItem> usedAircraft, MenuFreeFlight.VehicleItem[] vehicles)
	{
	}

	private void AddTransportedPackages(int cargoVehicleObjUniqueId, int packagePrefabIdx, ref int nextUniqueId)
	{
	}

	private void AddTransportedItem(int cargoVehicleObjUniqueId, int itemPrefabIdx, ref int nextUniqueId)
	{
	}

	private void Update()
	{
	}

	private void UpdateCheckpoints()
	{
	}

	private void GoToNextCheckpoint(Checkpoint prevCheckpoint)
	{
	}

	private void GoToNextFlagCheckpoint(Checkpoint checkpoint)
	{
	}

	public Checkpoint DirectionOverCheckpoint(Vector3 origin, Vector3 vectorNormal, ref float minDist)
	{
		return null;
	}

	public MsObj SpawnMissionObject(string prefabName, string prepPrmsName, int useUniqueId, Vector3 posWS, Vector3 eulers, float speedMS, bool inFlight)
	{
		return null;
	}

	public MsObj SpawnMissionObjectDir(string prefabName, string prepPrmsName, int useUniqueId, Vector3 posWS, Vector3 dir, float speedMS, bool inFlight = true)
	{
		return null;
	}

	public void DestroyMissionObject(MsObj mo)
	{
	}

	public void DestroyMissionObject(int uniqueId)
	{
	}

	public void DestroyMissionObject(MonoBehaviour monoBehaviour)
	{
	}

	public void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
