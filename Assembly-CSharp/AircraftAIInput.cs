using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AircraftPhysics))]
public class AircraftAIInput : BaseAIInput
{
	protected enum Intention
	{
		Landing = 0,
		TakeOff = 1,
		Flying = 2,
		Undefined = 255
	}

	public enum FlightEvent
	{
		None = 0,
		StartTakeOff = 1,
		JustTookOff = 2,
		StartLanding = 10,
		ReachingLanding = 11,
		JustLandedAndSlow = 12,
		ReachedFullStop = 20
	}

	public int MissionObjectUniqueId;

	[Range(0.4f, 1f)]
	public float InReverseDistIncrease;

	[Range(0.4f, 1f)]
	public float TaxiingThrottlePercent;

	public float SpeedGroundCentrifugalAccLimit;

	public float SpeedFlightCentrifugalAccLimit;

	[Space(5f)]
	public float DeviationClose;

	public float DeviationFar;

	public float DeviationFactorMin;

	public float DeviationFactorMax;

	[Range(0f, 1f)]
	public float DeviationAllowNegative;

	public float DeviationWindFactor;

	public float AimDistAheadMin;

	public float AimDistAheadMed;

	public float AimDistAheadMax;

	public float UpOffsetHighGManeuver;

	[Space(5f)]
	public float FlatRollMinAngle;

	public float FlatRollMaxAngle;

	public float FlatDotLimit;

	public float FlatYawFactor;

	[Space(5f)]
	public float RollThresholdMaxAngle;

	public float RollAngleHighGManeuver;

	[Range(0f, 1f)]
	public float Aggressivity;

	public float FlightCentrifugalGLimit;

	[Space(5f)]
	public float ForceRollAngle;

	[Space(4f)]
	public float ObstGiveWayTurnTime;

	public float ObstGiveWayTurnInput;

	[Space(5f)]
	[Range(-1f, 1f)]
	public int DebugShowChasePoint;

	public float APSlopeCoef;

	public float APSafeSlopeCoef;

	public float APTurnRadius;

	public float APExtensionLen;

	[HideInInspector]
	public float APTurnMaxRadius;

	[HideInInspector]
	public float APTempTurnRadius;

	public float APSpeed;

	public float APTempSpeed;

	[HideInInspector]
	public float APAltitude;

	[HideInInspector]
	public float APTempAltitude;

	[HideInInspector]
	public float APHeading;

	[HideInInspector]
	public float APTempHeading;

	protected bool active;

	protected AircraftPhysics aircraftPhys;

	protected Airport crtTargetAirport;

	protected Intention crtIntention;

	protected FlightEvent latestFlightEvent;

	protected bool extManageTakeoffLandEvent;

	protected bool canOverrideOnlyWhenStopped;

	protected bool isGrounded;

	protected bool wasFlying;

	private int actionFromStart;

	private int canAutoReturn;

	private float dtPileAutoReturn;

	private float minTurnRadius;

	private Vector3 pathDirAhead;

	private Vector3 aimDirClose;

	private Vector3 aimDirFar;

	private bool highGManeuver;

	private float safeDecelGndFwdFactor;

	private float safeDecelGndRevFactor;

	private SegProj destTransitPath;

	private float distCheckedForCollisions;

	private float incHeightAfterCollision;

	private bool toRemovePath;

	private StopAndReverseMode toStopAndReverse;

	private ReservedSpotTrafficItem reservedParkingSpot;

	private PhysSystem obstPhys;

	private float obstState;

	private Transform debugChasePoint;

	private Transform debugChasePointFar;

	private Transform debugLinesParent;

	protected const float FlagLanding = 1f;

	protected const float FlagCPLanding = 2f;

	protected const float FlagCheckpoint = 3f;

	protected const float FlagLoiter = 4f;

	protected const float FlagCruise = 5f;

	protected const float FlagTaxi = 6f;

	protected const float DistApproxStopTaxiing = 40f;

	protected const float DistExtendPathIndefinite = 5000f;

	protected const float DistMinForCruise = 6000f;

	private const float FlatDotLimitLanding = 0.34f;

	protected const float MedDistToIntersSq = 14400f;

	protected const float MaxDistToIntersSq = 62500f;

	protected const float SpeedThresholdStopAndReverse = 1f;

	public const float AltitudeAfterTakeoff = 200f;

	public const float AltitudeAfterTakeoffFromStart = 500f;

	private const float DistMinGndObst = 10f;

	private const float DistMedGndObst = 40f;

	private const float DistMaxGndObst = 222.22223f;

	private const float DistMaxGndObst2Sq = 197530.88f;

	public Vector2[] TestSpeedDecel;

	private Useful.Averager[] averageDecels;

	public float APOffsetAltitude { get; private set; }

	public virtual bool Active
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool AutoPilotMode { get; set; }

	public bool AutoPilotModeInUse => false;

	public MonoBehaviour ExtModuleUI { get; set; }

	public AircraftPhysics Aircraft => null;

	public Controllable Ctrl => null;

	public bool ReachedFullStop => false;

	public bool IsFullyStopped => false;

	public FlightEvent LastProcessedFlightEvent { get; protected set; }

	public bool ExtManageTakeoffLandEvent
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool ShouldFollowScriptedRoute { get; set; }

	public bool ShouldFollowScriptedRouteUntilStop
	{
		set
		{
		}
	}

	public bool CanOverrideNow => false;

	public bool CanAutoReturn
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool ForceTakeoff { get; set; }

	public float ForceTakeOffFromStart { get; set; }

	public bool IsIntentionToTakeOff => false;

	public bool IsIntentionToLand => false;

	public bool IsDeviationPath { get; protected set; }

	public bool IsCheckpointPath => false;

	public bool IsTowardLandingPath => false;

	public bool IsLoiterPath => false;

	public bool IsCruisePath => false;

	public bool IsTaxiPath => false;

	public bool IsTowardTakeOffPath => false;

	public virtual bool IsLanding => false;

	public virtual bool IsCruisingOrLanding => false;

	public WorldContainer UseWorldMng => null;

	public PathsManager UsePathsMng => null;

	public TrafficManager UseTrafficMng => null;

	public Airport CrtTargetAirport => null;

	protected Airport[] Airports => null;

	public virtual bool APSpeedActiveInUI => false;

	protected Vector3 PathPivotPos => default(Vector3);

	protected float FlatPitchRadians => 0f;

	protected virtual Vector3 VeloNorm => default(Vector3);

	protected int IdTransitPath => 0;

	public bool KeepTransitPathOnDestroy { get; set; }

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	public void AwakeAndSetPath(Path.AgentType agentType, Path newPath, Airport destAirport, Runway.Approach approach)
	{
	}

	public void AwakeAndSetPath(Path.AgentType agentType, Path newPath, SegProj cruiseData)
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnStartTakeOff()
	{
	}

	private void OnHasJustTookOff()
	{
	}

	private void OnStartLanding()
	{
	}

	private void OnReachingLanding()
	{
	}

	private void OnHasJustLandedAndSlow()
	{
	}

	public override void OnAskToContinue(PathSegment.ParamKind paramKind)
	{
	}

	public override void OnForwardReverse(int val)
	{
	}

	public void OnRemovePath()
	{
	}

	private void OnExtendPath()
	{
	}

	protected void OnResumePath()
	{
	}

	private void OnStartApproach()
	{
	}

	protected override void OnChangedPath(Path oldPath)
	{
	}

	private void OnReachedCheckpoint()
	{
	}

	private void OnTransitToPark(float val)
	{
	}

	private void StoreGndTransitData(float flagType, int idxRunway, int idxDestLoc, Vector3 location, PathSegment segment)
	{
	}

	private bool HasGndTransitData(float flagType)
	{
		return false;
	}

	private int GetIdxRunwayFromGndTransitData()
	{
		return 0;
	}

	public void GetIdxRunwayAndDestLocFromGndTransitData(out int idxRunway, out int idxDestLoc)
	{
		idxRunway = default(int);
		idxDestLoc = default(int);
	}

	private void StoreDestTransitData(float flagType, Vector3 location, PathSegment segment, bool isCheckpoint = false, float safeAltitude = -1f, float sideLoiter = -1f)
	{
	}

	private bool IsDestTransitDataOfType(float flagType)
	{
		return false;
	}

	private bool HasDestTransitDataOfType(float flagType)
	{
		return false;
	}

	private bool IsDestTransitDataCheckpoint()
	{
		return false;
	}

	private bool HasDestTransitDataCheckpoint()
	{
		return false;
	}

	private bool HasDestTransitDataCruiseOrLanding()
	{
		return false;
	}

	public void GetIdxRunwayAndDirFromDestTransitData(out int idxRunway, out int dir)
	{
		idxRunway = default(int);
		dir = default(int);
	}

	protected void DestroyDestTransitData(bool forceDestroyTaxiData = false, bool forceDestroyLandingData = false)
	{
	}

	private void DestroyReservedParkingSpot()
	{
	}

	private void SetTransitPath(Path transitPath, bool forFlight = true)
	{
	}

	public void DestroyTransitPath(bool toReplaceWithDeviationPath = false, Path possibleTransitPath = null)
	{
	}

	public virtual void RefreshPathSpeed()
	{
	}

	public virtual void RefreshPathAltitude()
	{
	}

	private void RefreshCheckpointPath(bool forced, float dt = 0f)
	{
	}

	private Path ComputeTaxiPath(Vector3 endPos, Vector3 endDir, float turnRadius, float distPrep, bool turnOnly, bool canTransition = true)
	{
		return null;
	}

	private void AddTaxiSecSrcPoint(SegProj sp, TransitionPoint srcPoint, List<TransitionPoint> secondarySrcPoints)
	{
	}

	private void AddTaxiPreDestPoint(SegProj sp, TransitionPoint destPoint, List<TransitionPoint> preDestPoints, List<TransitionPoint> replacementPoints)
	{
	}

	public APTaxiResult SetTaxiPath(Airport.SpecialLocType destType, int idxDest)
	{
		return default(APTaxiResult);
	}

	public void SetMonotonePath(bool destroyTransitData = false)
	{
	}

	public void SetParametricPath(float speed, float altitude, float heading, bool destroyTransitData = false)
	{
	}

	public virtual void SetParametricPath(bool destroyTransitData = false)
	{
	}

	protected void SetParametricPath(float spiralSide, float distDeviation)
	{
	}

	private Path SetGoToPath(Vector3 endPos, Vector3 endDir, bool isDeviation = false, bool canTransition = true)
	{
		return null;
	}

	private bool SetTakeOffNowPath(int idxRunway = -1, int mainDir0 = -1)
	{
		return false;
	}

	public void SetCruisePath(Vector3 towardPos, PathSegment towardSegment, bool towardCPLanding = false, float speed = 0f, float altitude = 0f)
	{
	}

	public virtual int SetCruiseToLandingPath(Runway runway, bool mainDir, bool allowSetWhileAlreadyLanding)
	{
		return 0;
	}

	private int SetCruiseToLandingPath(Airport destAirport, Runway.Approach approach, bool towardCPLanding, bool canSetDirectLanding = true)
	{
		return 0;
	}

	public void SetLandingPath(Airport destAirport, Runway.Approach approach, bool towardCPLanding = false)
	{
	}

	private void SetLandingPath(Vector3 approachLocation, PathSegment approachSegment, bool towardCPLanding)
	{
	}

	private bool SetLandingPath(Runway runway, bool mainDir, bool towardCPLanding)
	{
		return false;
	}

	public virtual bool SetNearestLandingPath()
	{
		return false;
	}

	public bool SetNearestLandingPath(Airport destAirport, PathSegment prevApproachSegment, Vector3 closestPointToAirport = default(Vector3))
	{
		return false;
	}

	private Runway.Approach GetNearestLandingApproach(Airport destAirport, Vector3 closestPointToAirport = default(Vector3))
	{
		return null;
	}

	protected virtual bool SetAutoReturnLanding(bool checkOnly = false)
	{
		return false;
	}

	public void ArmAutoReturn()
	{
	}

	public void DisarmAutoReturn(bool atStart = false)
	{
	}

	private void NotifyExternalModule()
	{
	}

	public virtual void SetCheckpointPath(Checkpoint cp)
	{
	}

	public virtual void SetLoiterPath(bool newLoiterPoint)
	{
	}

	public void SetOrbitPath(Vector3 orbitPivotOnGnd, APOrbitParams orbitPrms)
	{
	}

	private void FixedUpdate()
	{
	}

	protected virtual void ExecutePathFollowing(float dt)
	{
	}

	protected virtual void ExecuteInertialMovement(float dt)
	{
	}

	protected Vector3 ChasePointUpdate(float dt, float speedAbs, float deceleration)
	{
		return default(Vector3);
	}

	private void ComputeAimDirection(Vector3 posTarget, float prevDeviation, float dt)
	{
	}

	private void ComputeSteerParams(out float directionSteer, out float magnitudeSteer, out float directionAngle)
	{
		directionSteer = default(float);
		magnitudeSteer = default(float);
		directionAngle = default(float);
	}

	private void ComputeYawPitchRollGear(float directionSteer, float magnitudeSteer, out float roll, out float pitch, out float yaw, out bool gear, out int pitchAbsolute)
	{
		roll = default(float);
		pitch = default(float);
		yaw = default(float);
		gear = default(bool);
		pitchAbsolute = default(int);
	}

	private void ComputeThrottleBrakesReversers(float speedAbs, float deceleration, float velAlignmentFactor, float directionAngle, out float throttle, out float brakes, out bool reversers)
	{
		throttle = default(float);
		brakes = default(float);
		reversers = default(bool);
	}

	public int SetRemToggleStopAndReverse(StopAndReverseMode flag, int rem0Set1Toggle2 = 1, PhysSystem ObstPhys = null, float ObstState = 0f)
	{
		return 0;
	}

	protected bool ExecuteStopAndReverse(float dt)
	{
		return false;
	}

	private void AvoidOnGroundCollisions(float dt)
	{
	}

	private void AvoidInFlightCollisionsAndStalls(float dt)
	{
	}

	public void SetActionFromStart(int takeOff1Land2, int parameter = 0)
	{
	}

	protected Intention GetActionFromStart()
	{
		return default(Intention);
	}

	protected int RefreshActionFromStart()
	{
		return 0;
	}

	protected void ExecuteActionFromStart()
	{
	}

	public Airport DecideTargetAirport(out int idxRunway, out int dir, bool forceCheckGrounded = false)
	{
		idxRunway = default(int);
		dir = default(int);
		return null;
	}

	public Airport GetNearestAirport(PathSegment prevApproachSegment = null, Vector3 closestPointToAirport = default(Vector3))
	{
		return null;
	}

	protected Vector3 GetPointAhead(float secondsAhead = 5f)
	{
		return default(Vector3);
	}

	private AircraftPhysics ValidateTrafficItemAsOtherAircraft(BaseTrafficItem trafficItem)
	{
		return null;
	}

	private void SetSafeAltitude(float altitudeAboveCollision)
	{
	}

	private float GetSafeAltitude(Vector3 loc = default(Vector3))
	{
		return 0f;
	}

	private float GetUsableSlopeCoef(float nextAltitudeWS)
	{
		return 0f;
	}

	private float GetGndSafeSlowingDist(float startSpeedFwd, float endSpeedFwd)
	{
		return 0f;
	}

	private float GetGndSafeStoppingDist(float speedFwdBack, float signSpeed)
	{
		return 0f;
	}

	protected virtual float DistPrepTransitPath(float signTurn, float endAltitudeWS)
	{
		return 0f;
	}

	private float TimePrepTransitPath(float signTurn, float endAltitudeWS)
	{
		return 0f;
	}

	private void AddParamPathExtension(Path newPath, PathSegment.ParamKind paramKind, string val, float newSegmentExtensionLength)
	{
	}

	private void AddResumePathExtension(Path newPath, bool addNewSegment = true)
	{
	}

	private void AddChangePathExtension(Path newPath, int pathIdChangeTo, bool addNewSegment = false)
	{
	}

	private void AddReverseDirectionExtension(Path newPath, float dir)
	{
	}

	private void AddExtendPathExtension(Path newPath, float distExtend)
	{
	}

	private void DebugUpdate(Vector3 posTarget, Vector3? posTargetFar)
	{
	}

	private void TempMeasureDecelerations(float dt)
	{
	}
}
