using System;
using UnityEngine;

public class AircraftPhysics : PhysSystem, IDamageReceiver
{
	[Serializable]
	public sealed class ControlSurface
	{
		public enum TypeSurf
		{
			Flaps = 0,
			Aileron = 1,
			Rudder = 2,
			Elevator = 3,
			Spoiler = 4,
			Reverser = 5,
			Ruddervator = 6
		}

		public enum TypeAxis
		{
			X = 0,
			Y = 1,
			Z = 2
		}

		public TypeSurf Surface;

		public Transform Trans;

		public TypeAxis Axis;

		public float Angle;

		public float SlerpFactor;

		[HideInInspector]
		public Quaternion DefaultLocalRotation;

		public void Rotate(float dt, float input)
		{
		}
	}

	[Serializable]
	public sealed class GearWheelsModels
	{
		public enum Longitudinal
		{
			Steer = 0,
			Fore = 1,
			Aft = 2
		}

		public enum Transversal
		{
			Left = 0,
			Center = 1,
			Right = 2
		}

		public enum Suspension
		{
			Axial = 0,
			Swing = 1
		}

		public Transform[] Trans;

		public float Radius;

		public Longitudinal LongitudinalPos;

		public Transversal TransversalPos;

		public Suspension SuspensionType;

		public ParticleSystem TiresSmoke;

		[HideInInspector]
		public float CrtAngVelocity;

		[HideInInspector]
		public float InitialSuspensionPos;
	}

	[Serializable]
	public sealed class EnginePropFan
	{
		public enum Spin
		{
			CW = 0,
			CCW = 1
		}

		public enum Location
		{
			None = 0,
			LeftWing = 1,
			RightWing = 2,
			Tail = 3,
			Body = 4,
			All = 5,
			This = 6
		}

		public Transform Trans;

		public Spin SpinDir;

		public Location Loc;

		public Transform[] Blades;

		[HideInInspector]
		public float RPM;

		[HideInInspector]
		public float BladesAngle;

		public const float CanStartRPM = 0.1f;

		public const float InertiaRPM = 5f;

		public float AbsoluteRPM => 0f;

		public bool IsStopped => false;

		public bool IsShutDown => false;

		public bool IsShuttingDown => false;

		public Vector3 SpinAxis => default(Vector3);

		public bool IsStarted(float idleRPM)
		{
			return false;
		}

		public bool IsStarting(float idleRPM)
		{
			return false;
		}

		public bool IsTransitioning(float idleRPM)
		{
			return false;
		}

		public void Start()
		{
		}

		public void ShutDown()
		{
		}

		public float GetThrottleLerp(float idleRPM, float fullRPM)
		{
			return 0f;
		}

		public void ChangeBladesAngle(float newBladeAngle, float lerp = 0.06f)
		{
		}

		public void FeatherBladesIfNeeded()
		{
		}
	}

	public enum ModeAutoBrakes
	{
		None = 0,
		TAXI = 1,
		LNDG = 2,
		APPR = 3,
		FORM = 4,
		VTOL = 5,
		HOVR = 6
	}

	public enum ModeFormation
	{
		None = 0,
		Follow = 1,
		FollowThenCancel = 2
	}

	[Space(5f)]
	public string ProxyCollidersName;

	public bool DisableProxyWhenDamaged;

	[Space(5f)]
	public bool IsSeaPlane;

	[Space(5f)]
	public float MaxThrustAcc;

	public float MaxSpeed;

	public float TakeOffSpeed;

	public float LandingSpeed;

	public float StallSpeed;

	public float StallRecoveryFallSpeed;

	public float FullLiftSpeed;

	public float ApproachSpeed;

	public float FlapsWarningSpeed;

	public float GearUpWarningSpeed;

	public float GearDownLimitSpeed;

	public float VibrationsSpeed;

	public float CriticalSpeed;

	public float GroundShakeSpeed;

	public float MinTurnAutoSpeed;

	public float LandingSpeedWindCoef;

	public float GroundShakeDist;

	public float MaxAltitude;

	[Space(8f)]
	public float RollInputEffect;

	public float PitchInputEffect;

	public float YawInputEffect;

	public float BankedTurnEffect;

	public float BankedTurnOwnUpAxisLerp;

	public float RollAngleForMaxTurn;

	public float AbsoluteRollSlowAng;

	public float AbsolutePitchSlowAng;

	public float AbsoluteElevationSlowAng;

	public float AbsoluteSmallDifAng;

	[Range(0f, 1f)]
	public float AdjustSlowPitchEffect;

	[Space(8f)]
	public float AutoRollLevel;

	public float AutoRollMaxAngle;

	public float AutoRollLevelSmall;

	public float AutoPitchLevel;

	public float AutoPitchMaxAngle;

	public float StallAutoRecover;

	[Space(8f)]
	public float AngleOfAttackInFlight;

	public float AngleOfAttackTakeOff;

	public float AngleOfAttackOptimal;

	public float AngleOfAttackMax;

	public float AngleOfAttackMaxDragFactor;

	public float AngleDeflectionMax;

	public int IdxFlapsTakeOff;

	public int IdxFlapsLanding;

	public int IdxFlapsFull;

	public float FullFlapsDragFactor;

	public ControlSurface[] ControlSurfaces;

	[Space(8f)]
	public int DragVersion;

	public float MinimumAngularDrag;

	public float AerodynamicEffect;

	[Range(0f, 2f)]
	public int AerodynamicEffectVariance;

	[Range(0.01f, 0.8f)]
	public float MassFractionUsedForTorque;

	public Vector3 InertiaTensor;

	public float ThrottleChangeRate;

	[Range(0f, 0.5f)]
	public float ReverserPercentage;

	public float ReverseMoveDragFactor;

	public float SpoilersEffect;

	public float PropsEffect;

	[Space(8f)]
	public Vector2[] GearSpeedBrakesEffect;

	public float GearAddedDragFactor;

	public Useful.EventReceivers[] GearEventReceivers;

	public GameObject[] GearParentObjects;

	public string GearAnimClipName;

	public WheelCollider SteerableWheel;

	public Vector3 SideStiffnessSteerWheel;

	public float WheelsDampRotation;

	public float SmallMotorTorque;

	public float MaxSteerAngle;

	public float ChangeSteerAngleRate;

	public GearWheelsModels[] WheelsModels;

	public string TireSkidCallbackFunction;

	public string GroundRollCallbackFunction;

	public float GroundClearance;

	public MeshFilter[] MainFuselageMeshes;

	[Space(8f)]
	public EnginePropFan[] Engines;

	public float EngineIdleRPM;

	public float EngineFullRPM;

	public float BladeAngleIdle;

	public float BladeAngleForward;

	public float BladeAngleReverse;

	public float BladeAngleShowcase;

	public bool PropsInterlinked;

	[Space(8f)]
	public float GLimitPositive;

	public float GLimitNegative;

	public float GLimitPositiveDeltaFactor;

	public float GLimitNegativeDeltaFactor;

	public float GLimitPositivePitchInputReduce;

	public float GLimitNegativePitchInputReduce;

	[Space(5f)]
	public float FrequencyVibration;

	public float AmplitudeVibration;

	public bool LimitVibrationSpeed;

	public Damageable.DamageType[] VibrationDmgTypes;

	public Vector3 WindForce;

	[Space(5f)]
	public float WarnBankAngle;

	public float WarnSinkRateAngle;

	public Useful.EventReceivers[] WarningEventReceivers;

	public Vector4[] LocatorsCheckImpacts;

	public int IndexCenterLocCheckImpacts;

	[Space(5f)]
	public float InfoLength;

	public float InfoWidth;

	public float InfoHeight;

	public float InfoTakeoffDist;

	public float InfoLandingDist;

	public float InfoSpeed80PercentKMH;

	[Space(10f)]
	public Vector3 DebugForces;

	public Vector3 DebugTorque;

	public Vector3 DebugUpDir;

	private float staticDragFactor;

	private double dynamicDragFactor;

	private float originalAngularDrag;

	private Vector3 prevVelocity;

	protected Vector3 axisAoALocal;

	protected Vector3 axisAoAWorld;

	protected Vector3 axisMaxAoA;

	protected Vector3 axisThrust;

	protected Vector3 axisWings;

	private float beforeCriticalSpeed;

	private float offsetStallSpeed;

	private int layerMaskFull;

	private int layerMaskStationary;

	private float wantedSpeed;

	private float wantedSpeedThreshold;

	private float wantedSpeedRateSign;

	private ModeFormation formationMode;

	private int formationLeadUniqueId;

	private MovableBaseTrafficItem formationLeadTrafficItem;

	private float setInFlightSpeed;

	private float setInMotionSpeed;

	private float bankedTurnAmount;

	private float bankedTurnUpAxisLerp;

	protected int reverserState;

	private float gLimitPitchReduction;

	private WheelCollider[] wheelColliders;

	private float backWheelCollidersLocalZ;

	private float backWheelCollidersSuspDist;

	private float evaluateWheelsHitsTimer;

	private Animation gearAnimation;

	private float checkForEmergenciesTimer;

	private int crtLocatorCheckImpact;

	private const float CheckForEmergencyRepeatTime = 0.8f;

	public const float CheckStandardDistance = 1600f;

	private float warnSinkRateCosine;

	protected Damageable damageable;

	protected float[] malfunctions;

	protected float rollEffectDamageValue;

	protected float wingsHealth;

	private float vibration;

	private float engineReverserRPM;

	private float engineIdleRPMInv;

	private int flapsIndex;

	private int lastMinimumCall;

	private int prevMinimum;

	private float timerMinimumCalls;

	private ProxyColliders proxyColliders;

	public const float CentrifugalAccLimit = 3f;

	public const float CentrifugalAccLimitInv = 1f / 3f;

	private static readonly float[] Minimums;

	private const float TimeMinimumCalls = 0.2f;

	public bool ShowcasedInViewer { get; set; }

	public override PhysTypeSystem PhysType => default(PhysTypeSystem);

	public Vector3 ForwardAxisAoA => default(Vector3);

	public override float FwdAndBackSpeed { get; protected set; }

	public override float FwdAndBackSpeedAbs { get; protected set; }

	public override Vector3 Acceleration { get; protected set; }

	public override float AdditionalDragFactor { get; set; }

	public float Altitude { get; private set; }

	public override float GroundDist { get; protected set; }

	public float Throttle { get; protected set; }

	public float ThrustAcc { get; protected set; }

	public float ThrustNormalized => 0f;

	public virtual bool ThrustAngMostlyForward => false;

	public bool Reversers => false;

	public bool ReversersNoBrakes => false;

	public Vector3 VeloNorm => default(Vector3);

	public Vector3 FlatForward { get; private set; }

	public Vector3 FlatRight { get; private set; }

	public Vector3 RealForceUp { get; private set; }

	public override Vector3 Dimensions => default(Vector3);

	public float Length { get; private set; }

	public float WingSpan { get; private set; }

	public float WheelBase { get; private set; }

	public float SizeExtent { get; private set; }

	public float FrontMostZCoord { get; private set; }

	public float RearMostZCoord { get; private set; }

	public override float Heading { get; protected set; }

	public override ProxyColliders ProxyColl => null;

	public float AngleOfAttack { get; private set; }

	public float AngleDeflection { get; private set; }

	public float LongitWind { get; protected set; }

	public float LateralWind { get; protected set; }

	public float TotalWind { get; private set; }

	public float BellyLandingSpeed { get; private set; }

	public float WindLandingSpeed => 0f;

	public virtual float LandingSpeedRequiredNow => 0f;

	public bool MightBeLanding => false;

	public float MaxSpeedKmph => 0f;

	public bool AutoFlaps { get; private set; }

	public bool AutoLevel { get; set; }

	public int FlapsIndex
	{
		get
		{
			return 0;
		}
		protected set
		{
		}
	}

	public float FlapsPosition { get; private set; }

	public float FlapsMaxAngle { get; private set; }

	public float SteerAngle => 0f;

	public float SteerAngleNorm => 0f;

	public bool GearDown { get; private set; }

	public bool GearDownOrLowering => false;

	public bool GearAnimPlaying => false;

	public int GearStateByAnimation => 0;

	public bool IsGrounded { get; private set; }

	public virtual bool IsAirborne => false;

	public bool IsAboveGndOrFast => false;

	public bool IsOverWater { get; private set; }

	public virtual bool IsStalling => false;

	public bool IsStallingHighAbove => false;

	public virtual bool IsVectorVisible => false;

	public float GFactor { get; protected set; }

	public override float GAcc => 0f;

	public float WetFactor { get; set; }

	public float VibrationFactor => 0f;

	public float BrakeIntensity => 0f;

	public float SpoilerBrakeIntensity => 0f;

	public float PropsBrakeIntensity => 0f;

	public int ParkingBrakes => 0;

	public bool ParkingBrakesOverriden { get; set; }

	public bool AutoBrakes { get; private set; }

	public virtual float AutoBrakesThrottleLimit => 0f;

	public virtual ModeAutoBrakes AutoBrakesMode => default(ModeAutoBrakes);

	public float TargetSpeed { get; protected set; }

	public bool ZeroAutoSpeed => false;

	public bool LimitSteerAngleWithSpeed { get; set; }

	public float EnginesInitialRPM { get; set; }

	public float EnginesActiveRatio { get; private set; }

	public float EnginesActiveRatioWithShutdown { get; private set; }

	public bool EnginesAllStopped => false;

	public float EngineReverserRPM => 0f;

	public override bool IsFullyDestroyed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool GearDamagedShortcut { get; private set; }

	public bool FlapsDamagedShortcut { get; private set; }

	public float LastCheckedDist { get; private set; }

	public float SetInFlightSpeed => 0f;

	public float PitchAngleInFlightOffset => 0f;

	public float RollAngle { get; private set; }

	public float PitchAngle { get; private set; }

	public float PitchElevation { get; private set; }

	public float RollInput { get; private set; }

	public float RollInputRaw { get; private set; }

	public float PitchInput { get; private set; }

	public float PitchInputRaw { get; private set; }

	public float YawInput { get; private set; }

	public float YawInputRaw { get; private set; }

	public float ThrottleInput { get; private set; }

	public float BrakesInput { get; private set; }

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public void Move(float dt, float rollInput, float pitchInput, float yawInput, float throttleInput, float brakesInput, bool rollAbsolute, int pitchAbsolute, int throttleState)
	{
	}

	protected void CalculateEnginesActiveRatio()
	{
	}

	protected virtual void CalculateTargetSpeed()
	{
	}

	protected virtual void CalculateGeneralValues(float dt)
	{
	}

	protected virtual void CalculateForwardSpeed()
	{
	}

	protected virtual void CalculateThrust(float dt, bool throttleAbsolute, bool throttleNewInput)
	{
	}

	private void CalculateRollAndPitchAngles(float dt)
	{
	}

	private void AdjustPitchRollYawInputs(bool rollAbsolute, int pitchAbsolute)
	{
	}

	private bool ApplyGLimit()
	{
		return false;
	}

	protected virtual float GetYawInputInAbsoluteElevationMode(float pitch, float yaw)
	{
		return 0f;
	}

	private void AutoSpeedBrakes()
	{
	}

	protected virtual void CalculateAngleOfAttackAndDeflection()
	{
	}

	protected virtual void CalculateDrag(float suplimentaryDragFactor = 0f)
	{
	}

	protected virtual float CalculateLiftFactor()
	{
		return 0f;
	}

	protected int ComputeOptimalFlaps(float airSpeed)
	{
		return 0;
	}

	protected float ComputeLiftFactorTotal(float flapsLiftFactor, float wingsAngleOfAttack, float airSpeed)
	{
		return 0f;
	}

	public float GetAltitudeLerp(float firstPadding = 1000f, float secondPadding = 0f)
	{
		return 0f;
	}

	private float CalculateAerodynamicEffect(float dt, float liftFactor)
	{
		return 0f;
	}

	protected virtual Vector3 GetAxisToBendVelocityVector(Vector3 veloNorm)
	{
		return default(Vector3);
	}

	protected virtual float GetFactorBendVelocityVector()
	{
		return 0f;
	}

	protected virtual bool CalculateWind(float dt)
	{
		return false;
	}

	private void ApplyForces(float liftFactor)
	{
	}

	protected virtual float GetAdjustedThrustAcc()
	{
		return 0f;
	}

	private void ApplyTorque(float aeroFactor)
	{
	}

	protected virtual float GetTorqueFactor(float aeroFactor)
	{
		return 0f;
	}

	protected virtual float GetPitchTorqueFactor(float baseTorqueFactor)
	{
		return 0f;
	}

	protected virtual float GetRollTorqueFactor(float baseTorqueFactor)
	{
		return 0f;
	}

	protected virtual float GetYawTorqueFactor(float baseTorqueFactor)
	{
		return 0f;
	}

	public Vector3 CalculateAltitudeAndGroundDist()
	{
		return default(Vector3);
	}

	private void Gear(float down)
	{
	}

	private void GearRetractionComplete()
	{
	}

	private void DisableGearParents()
	{
	}

	private void UpdateLandingGear(float dt, Vector3 gndProjPoint)
	{
	}

	private float ComputeSuspensionCompression(Vector3 pointHit, WheelCollider wheelCollider)
	{
		return 0f;
	}

	protected virtual void UpdateControlSurfaces(float dt)
	{
	}

	private void UpdatePropFans(float dt)
	{
	}

	protected virtual float GetBladeAngle()
	{
		return 0f;
	}

	protected virtual float GetInterlinkedRPMCoef()
	{
		return 0f;
	}

	private void CalculateGFactor(float dt)
	{
	}

	private void CheckForEmergencies(float dt)
	{
	}

	public void SetZeroThrottleInput(bool setThrottleAlso = false)
	{
	}

	public float SetInFlight(float speedKmph, float throttle = -1f)
	{
		return 0f;
	}

	public float SetInFlight(Vector3 pos, Vector3 euler, float speedKmph)
	{
		return 0f;
	}

	public float SetInFlightNow(Vector3 pos, Vector3 forward, float speedKmph)
	{
		return 0f;
	}

	public float SetInMotion(float speedKmph, float throttle = -1f)
	{
		return 0f;
	}

	public float ComputeThrottleForSpeed(float speedMps)
	{
		return 0f;
	}

	public void SetWantedSpeed(float wantedSpeed, float speedThreshold = 0.02f, bool kmph = true)
	{
	}

	public float GetSpeedLimitForSteer(float steerAngleRadians)
	{
		return 0f;
	}

	public override float GetConsumptionRate(FuelSystem fuelSystem)
	{
		return 0f;
	}

	public float GetEnginesIdleRPMFraction()
	{
		return 0f;
	}

	public bool StartStopAllEngines(bool start)
	{
		return false;
	}

	public bool ToggleEngineState(int idxEngine, bool canIssueWarning = true)
	{
		return false;
	}

	public bool ToggleAutoBrakes(bool canIssueWarning = true)
	{
		return false;
	}

	public bool SetFormationAutoBrakes(MonoBehaviour leadAircraft, ModeFormation mode, int checkForMalfunctions = 2)
	{
		return false;
	}

	public void SetFormationToCancel()
	{
	}

	public bool ToggleLandingGear(bool canIssueWarning = true)
	{
		return false;
	}

	public void ChangeReverserState(bool enableReverser)
	{
	}

	public virtual bool ToggleReverserState(bool canIssueWarning = false)
	{
		return false;
	}

	public bool ChangeFlapsState(bool increase, bool canIssueWarning = true)
	{
		return false;
	}

	public bool ChangeFlapsState(float lerp, bool canIssueWarning = true)
	{
		return false;
	}

	public void ChangeFlapsToAuto(bool canIssueWarning = true)
	{
	}

	public override WheelCollider[] GetWheelCollidersInOrder()
	{
		return null;
	}

	public float GetMalfunction(Damageable.DamageType dmgType, int index = 0)
	{
		return 0f;
	}

	private void SetMalfunction(Damageable.DamageType dmgType, int index = 0, float val = -1f)
	{
	}

	public void ApplyDamage(Damageable.DamageData dmgData, WarningsDisplay.WarnType warnType = WarningsDisplay.WarnType.SystemsDamaged)
	{
	}

	public void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}

	public override void ResetRigidbodyParams()
	{
	}

	public override void DisableProxyColliders()
	{
	}

	public override void SendWarningEventMessage(WarningsDisplay.WarnType warnType)
	{
	}
}
