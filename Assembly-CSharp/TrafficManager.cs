using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class TrafficManager : MonoBehaviour
{
	public abstract class NPCBase
	{
		public enum StatusUpdate
		{
			Waiting = 0,
			NeedsCommands = 1,
			ExecutingCommands = 2,
			FinishedCommands = 3,
			MostlyDestroyed = 10,
			ToBeFullyDestroyed = 20
		}

		public ParamsMovableItem ParamsRef;

		public int MissionObjUniqueId;

		public PrefabTypeMovableItem CrtPrefabType;

		public MovableBaseTrafficItem CrtTrafficItem;

		protected Path crtPath;

		protected SegProj crtSegProj;

		protected MoveActivity movement;

		protected ArrayR<CommandMovableItem> commands;

		protected bool usableByManager;

		public bool IsMostlyDestroyed => false;

		public bool IsUsableByManager => false;

		public bool HasWaitIdleCommand => false;

		public PhysTypeSystem PhysTypeSys => default(PhysTypeSystem);

		public NPCBase(ParamsMovableItem paramsRef, Vector3 pos, Vector3 eulers, int stop0Move1Fly2FlyFast3)
		{
		}

		public virtual void Clear()
		{
		}

		public void Despawn()
		{
		}

		protected void Spawn(PrefabTypeMovableItem prefabType, Vector3 pos, Vector3 eulers, float speedMS, bool inFlight)
		{
		}

		protected virtual void PostSpawn(GameObject msGameObj)
		{
		}

		protected void Respawn(PrefabTypeMovableItem newPrefabType)
		{
		}

		public void AddCommand(CommandMovableItem newCommand)
		{
		}

		public virtual void RemCrtCommand()
		{
		}

		public void SetWaitIdleCommandLocation(object locContainer)
		{
		}

		public object GetWaitIdleCommandLocation()
		{
			return null;
		}

		public StatusUpdate Update(float dt)
		{
			return default(StatusUpdate);
		}

		protected abstract void UpdateFar(float dt);

		protected abstract void RefineFar(float dt = -1f);

		protected abstract bool UpdateFull(float dt);

		protected abstract bool MustUseFullWhileStopped(bool isPrefabStaticNow);
	}

	public sealed class NPCAircraft : NPCBase
	{
		private AircraftAIInput aiInput;

		private PathSegment prevSegment;

		private float timeCheckMustUseFull;

		private const float LookAheadDist = 200f;

		private const float HugeTurnRadius = 6000f;

		private const float SideVecLength = 0.4f;

		private const float TimeRecheckSwitchFull = 2f;

		private const float TimeRecheckSwitchFullSq = 4f;

		public NPCAircraft(ParamsMovableItem paramsRef, Vector3 pos, Vector3 eulers, int stop0Move1Fly2FlyFast3)
			: base(null, default(Vector3), default(Vector3), 0)
		{
		}

		public override void Clear()
		{
		}

		protected override void PostSpawn(GameObject msGameObj)
		{
		}

		public override void RemCrtCommand()
		{
		}

		protected override void UpdateFar(float dt)
		{
		}

		protected override void RefineFar(float dt = -1f)
		{
		}

		protected override bool UpdateFull(float dt)
		{
			return false;
		}

		private void UpdateFullReachedStop()
		{
		}

		protected override bool MustUseFullWhileStopped(bool isPrefabStaticNow)
		{
			return false;
		}

		private void TurnOnOffSignalLights(bool turnOn)
		{
		}
	}

	public enum StatusCommand
	{
		Set = 0,
		Issued = 1,
		Executed = 2
	}

	public sealed class CommandMovableItem
	{
		public StatusCommand Status;

		public object LocContainer;

		private int param;

		private const int RelLocMultiplier = 1000000;

		private const float RelLocDivider = 1E-06f;

		private const int ApproachParamOffset = 10;

		private const int WaitIdleMarker = -9999;

		private const int DespawnMarker = -9999999;

		public bool IsWaitIdle => false;

		public bool IsDespawn => false;

		public bool IsTakeoff => false;

		public bool IsLanding => false;

		public bool IsCruise => false;

		public Airport.SpecialLocType DirTakeoff => default(Airport.SpecialLocType);

		public int IdxApproach => 0;

		public float RelLocation => 0f;

		public CommandMovableItem(Airport airport)
		{
		}

		public CommandMovableItem(Airport airport, Airport.SpecialLocType locType)
		{
		}

		public CommandMovableItem(Runway runway, bool mainDir, int takeoff0Land1)
		{
		}

		public CommandMovableItem(Runway landingRunway, int preferredApproachIdx)
		{
		}

		public CommandMovableItem(PathSegment segment, Vector3 location, float cruiseSpeed, float cruiseAltitude)
		{
		}

		public CommandMovableItem(PathSegment segment, float relLocation)
		{
		}

		public CommandMovableItem(int timeToDespawn)
		{
		}

		public bool ShouldDespawnNow(float dt)
		{
			return false;
		}

		public void RemScheduleAtAirport(NPCBase npc, bool remPairAlso)
		{
		}
	}

	public enum MoveActivity
	{
		NoMovement = 0,
		UniformMove = 1,
		ComplexMove = 2,
		NewMoveCommand = 3,
		MostlyDestroyed = 10
	}

	public enum PrefabTypeMovableItem
	{
		None = 0,
		Far = 1,
		Full = 2,
		Static = 3
	}

	[Serializable]
	public sealed class ParamsMovableItem
	{
		public string NamePrefabFull;

		public string NamePrefabFar;

		public string NamePrefabStatic;

		[Space(5f)]
		public string NamePrepPrms;

		[Space(5f)]
		public float SpeedGnd;

		public float SpeedAir;

		public float Acceleration;

		[Space(5f)]
		public float AltOffsetShortFlight;

		public float AltOffsetLongFlight;

		[Space(5f)]
		public int LODIdxSwitchFarFull;

		[HideInInspector]
		public int Idx;

		public const float MinAltitudeAfterTakeoff = 600f;

		public string GetPrefabName(PrefabTypeMovableItem prefabType)
		{
			return null;
		}

		public float GetCruiseAltitudeOffset(float dist)
		{
			return 0f;
		}

		public float GetCruiseAltitudeOffset(Vector3 startPos, Vector3 destPos)
		{
			return 0f;
		}
	}

	[Serializable]
	public sealed class RouteMovableItem
	{
		public string Description;

		public Runway StartRunway;

		public Runway DestRunway;

		public bool StartMainDir;

		public bool DestMainDir;

		public float CruiseAltitude;

		public float ObstAvoidAltitude;

		public float RoughDistance;

		public int TrafficAtStart => 0;

		public int TrafficAtDest => 0;

		public bool IsLongFlight => false;

		public float SafeAltitude => 0f;

		public bool IsSuitableForMission(Mission mission)
		{
			return false;
		}

		public CommandMovableItem CreateTakeOffCommand()
		{
			return null;
		}

		public CommandMovableItem CreateCruiseCommand(NPCBase npc, bool useSafeCruiseAlt = false)
		{
			return null;
		}

		public CommandMovableItem CreateLandingCommand(int preferredApproachIdx = -1)
		{
			return null;
		}
	}

	[Serializable]
	public sealed class SignalEmitter
	{
		public string Name;

		public bool Permanent;

		public int LocationIndex;

		public Transform Source;

		public int Number { get; set; }

		public bool Found { get; private set; }

		public Vector3 Position => default(Vector3);

		public string GetNumString()
		{
			return null;
		}

		public string GetNameString()
		{
			return null;
		}

		public string GetTypeString()
		{
			return null;
		}

		public string GetLocationString()
		{
			return null;
		}

		public void SetFound(bool found, TrafficManager trafficMng)
		{
		}
	}

	public WorldContainer World;

	[Space(5f)]
	public float CoordsScaleInc;

	public float MaxItemRadius;

	public float DistLimitProcessLOD;

	public float DistLimitProcessAllLODs;

	public float TimeRefreshAll;

	public float TimeRefreshMapVis;

	[Space(5f)]
	public int MovableItemsCapInc;

	[Space(8f)]
	public int DebugNumItems;

	public int DebugNumMovableItems;

	[Space(8f)]
	public BaseTrafficItem[] FixedMarkers;

	[Space(8f)]
	public List<SignalEmitter> SignalEmitters;

	[Space(8f)]
	public ParamsMovableItem[] ParamsMovableItems;

	[Space(2f)]
	public int IdxParamsGenericAircraft;

	[Space(4f)]
	public RouteMovableItem[] RoutesMovableItems;

	[Space(2f)]
	public RouteMovableItem RouteRetreat;

	[Space(2f)]
	public int LimitScheduleCount;

	public float MinSlopeCoefRoutes;

	public float MaxPrepTurn;

	[Space(4f)]
	public GameObject PrefabReservedSpotItem;

	[Space(4f)]
	public bool ReleaseVersion;

	private float coordsScale;

	private float maxItemCoarseRadius;

	private bool useXSorted;

	private LinkedList<BaseTrafficItem> itemsXSorted;

	private LinkedList<BaseTrafficItem> itemsZSorted;

	private ArrayR<BaseTrafficItem> movableItems;

	private ArrayR<BaseTrafficItem> bufferSearchResults;

	private BaseTrafficItem camsItem;

	private Vector3 prevCamPosCont;

	private float prevDistCoefLOD;

	private int branchXPerf;

	private int branchZPerf;

	private float timeNextRefreshAll;

	private float timeNextRefreshMapVis;

	private Mission crtMission;

	private ArrayR<NPCBase> npcs;

	private float timeWaitBetweenFlights;

	private float timeSafeGapBetweenFlights;

	private float timeWaitMinusSafeGap;

	private float minTimeWindow;

	private float timeProcessScheduleSoonest;

	private int numPermanentSignalEmitters;

	private const float MaxShortFlightDist = 40000f;

	private const float MaxShortFlightDistSq = 1.6E+09f;

	private const float OffsetAlongRunway = 300f;

	private const float TMaxForFlight = 5f;

	private const float TMaxForFinalAppr = 30f;

	private const float TMinForCruise = 50f;

	private const float TRollOrArrive = 30f;

	private const float TTaxi = 100f;

	private const float TCruiseAdd = 20f;

	private const float TApproach = 30f;

	private const float TAirportTotal = 130f;

	private const float TAirportTotalApprox = 117f;

	private static readonly string EmittersFoundStatesKey;

	[HideInInspector]
	public bool InGame;

	public float CoordsScale => 0f;

	private float TimeNow => 0f;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	public void Clear()
	{
	}

	public void PostMissionSanityCheck()
	{
	}

	public void PrepBeforeMission(Mission crtMission)
	{
	}

	private void Update()
	{
	}

	private void UpdateOnCamMoved(FollowCams followCams)
	{
	}

	private void RefreshSchedules()
	{
	}

	private ArrayR<Airport.ScheduledTraffic> PrepStepCreateSchedules(float timeNow, Mission crtMission)
	{
		return null;
	}

	private void PrepStepSpawnScheduledAircraft(float timeNow, ArrayR<Airport.ScheduledTraffic> startSchedules)
	{
	}

	private void PrepStepSpawnParkedAircraft(float timeNow, float airParkingDensity)
	{
	}

	private Airport.ScheduledTraffic PrepSubStepDecideNewScheduleFor(Airport airport, float timeNow, ref float t1, ref float t2, out Vector2 limits, out int departArriveScore, bool atUpdate = false)
	{
		limits = default(Vector2);
		departArriveScore = default(int);
		return null;
	}

	private Airport PrepSubStepSetupDepartureFrom(Airport airport, float t1, float t2, Vector2 limits, int idxAircraftType, ref Airport.ScheduledTraffic startST)
	{
		return null;
	}

	private Airport PrepSubStepSetupArrivalAt(Airport airport, float timeNow, float t3, float t4, Vector2 limits, int idxAircraftType, ref Airport.ScheduledTraffic startST, bool atUpdate = false)
	{
		return null;
	}

	private ArrayR<Airport.ScheduledTraffic> TEST_ONE_SCHEDULE(float timeNow)
	{
		return null;
	}

	private void PrepSubStepRefreshUsedAirportsList(LinkedList<Airport> usedAirports, Airport airport1, Airport airport2, float timeNow, int limitScheduleCount)
	{
	}

	private float PrepSubStepCalcTimeOffset(float tS1, float tE1, float tS2, float tE2, Vector3 limSE1, Vector3 limSE2, float timeMinusGap, float minTimeWindow, ref int limSE1Flexible)
	{
		return 0f;
	}

	private RouteMovableItem[] FindBestRoutes(Airport airport, int start0Dest1)
	{
		return null;
	}

	private NPCBase FindNPC(int npcUniqueId, bool checkUsableByMng = true)
	{
		return null;
	}

	private NPCBase FindNPC(Airport airport, int idxType, PhysTypeSystem physType = PhysTypeSystem.Aircraft, bool checkUsableByMng = true)
	{
		return null;
	}

	private int GetNPCsIdxType(int npcUniqueId)
	{
		return 0;
	}

	private int HasAnyUsableNPCAircraft(Airport airport, Airport.ScheduledTraffic adjacentST, float timeStartNextST)
	{
		return 0;
	}

	private void RemDepartureAndArrivalSchedules(Airport.ScheduledTraffic st)
	{
	}

	public void ComputeCoarsePos(Vector3 posWS, out int coarseX, out int coarseZ)
	{
		coarseX = default(int);
		coarseZ = default(int);
	}

	public void ComputeCoarsePosWS(float worldSpaceX, float worldSpaceZ, out int coarseX, out int coarseZ)
	{
		coarseX = default(int);
		coarseZ = default(int);
	}

	public void ComputeCoarsePosCont(float worldContX, float worldContZ, out int coarseX, out int coarseZ)
	{
		coarseX = default(int);
		coarseZ = default(int);
	}

	public ArrayR<BaseTrafficItem> GetSearchResultsBuffer()
	{
		return null;
	}

	public void ClearSearchResultsBuffer()
	{
	}

	public int FindTrafficItemsInAreaAndFillBuffer(Vector3 posWS, float extentX, float extentZ, MarkersDisplay.Relation relation = MarkersDisplay.Relation.Undefined, byte physTypeMask = byte.MaxValue)
	{
		return 0;
	}

	public int FindTrafficItemsInAreaAndFillBuffer(float xPosCont, float zPosCont, float extentX, float extentZ, MarkersDisplay.Relation relation = MarkersDisplay.Relation.Undefined, byte physTypeMask = byte.MaxValue)
	{
		return 0;
	}

	public int FindTrafficItemsAtAirportAndFillBuffer(Airport airport, float borderIncrease, byte physTypeMask = byte.MaxValue)
	{
		return 0;
	}

	private int FillSearchBuffer(int xMinCoarse, int zMinCoarse, int xMaxCoarse, int zMaxCoarse, byte physTypeMask)
	{
		return 0;
	}

	private int FillSearchBuffer(int xMinCoarse, int zMinCoarse, int xMaxCoarse, int zMaxCoarse, MarkersDisplay.Relation relation, byte physTypeMask)
	{
		return 0;
	}

	public BaseTrafficItem OverlapsItemAt(Vector3 posWS, float radius, byte physTypeMask = byte.MaxValue, bool ignoreImmaterials = true, GameObject ignoreOwner = null)
	{
		return null;
	}

	public bool GetFreeLocationAtAirport(Airport airport, out Vector3 standsLoc, out Vector3 eulersLoc, float sizeExtent, int counterStart = 1, byte physTypeMask = 1)
	{
		standsLoc = default(Vector3);
		eulersLoc = default(Vector3);
		return false;
	}

	public bool GetFreeLocationAtAirport(Airport airport, Airport.SpecialLocType destType, ref int idxDest, out Vector3 standsLoc, out Vector3 eulersLoc, float sizeExtent, byte physTypeMask = 1)
	{
		standsLoc = default(Vector3);
		eulersLoc = default(Vector3);
		return false;
	}

	public ReservedSpotTrafficItem SetReservedSpot(GameObject owner, Vector3 spotPos, float spotRad = -1f, PhysTypeSystem spotPhysType = PhysTypeSystem.None)
	{
		return null;
	}

	public void AddItem(BaseTrafficItem ti)
	{
	}

	public void RemItem(BaseTrafficItem ti)
	{
	}

	private void AddToX(BaseTrafficItem ti)
	{
	}

	private void AddToZ(BaseTrafficItem ti)
	{
	}

	private void SortX()
	{
	}

	private void SortZ()
	{
	}

	public void ResetLODsForLongDistJump()
	{
	}

	private void RefreshLODBranchX()
	{
	}

	private void RefreshLODBranchZ()
	{
	}

	private void RefreshAllLODs()
	{
	}

	private void LoadEmittersFoundStates()
	{
	}

	private void SaveEmittersFoundStates()
	{
	}

	public void AddTransientSignalEmitter(string name, bool permanent, WorldContainer.IslandsEnum island, Transform source)
	{
	}

	public int GetSignalIndex(SignalEmitter signal)
	{
		return 0;
	}

	public SignalEmitter GetFirstInterestingSignalEmitter()
	{
		return null;
	}

	public int FillArraySignalEmitters(SignalEmitter midArrayEmitter, SignalEmitter[] arrayEmitters, int arrayHalfLength)
	{
		return 0;
	}

	public void EditorAddModifyRoute(Airport airportFrom, Airport airportTo, int idxRunwayDirFrom, int idxRunwayDirTo, float altitude, float roughDistance)
	{
	}

	public RouteMovableItem EditorFindRoute(Airport airportFrom, Airport airportTo, out int idxRunwayFrom, out int idxRunwayTo)
	{
		idxRunwayFrom = default(int);
		idxRunwayTo = default(int);
		return null;
	}
}
