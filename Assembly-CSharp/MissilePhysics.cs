using UnityEngine;

public class MissilePhysics : PhysSystem, IOrdnance
{
	public enum State
	{
		None = 0,
		StoredInert = 1,
		LaunchedInert = 2,
		Ascending = 3,
		Tracking = 4,
		Spoofed = 5,
		Defeated = 6,
		Exploded = 7,
		Despawn = 8
	}

	public enum Vouch
	{
		NotVouchedFor = 0,
		Normal = 1,
		LockedOn = 2
	}

	public WeaponsConfig.Kind MissileKind;

	public WeaponsConfig.TrackingQuality TrackingQuality;

	[Space(2f)]
	public Vector3 SizeMissile;

	[Space(4f)]
	public float MaxThrustAcc;

	public float MaxSpeed;

	[Space(4f)]
	public float AngleOfAttackMax;

	public float AngleToTargetMax;

	[Space(4f)]
	public float LiftEffect;

	public float TurnEffect;

	public float TurnEffectRocketOff;

	[Space(4f)]
	public float MinimumDrag;

	public float LowAltDragFactor;

	public float HighAltDragFactor;

	[Space(2f)]
	public float MinimumAngularDrag;

	public float MaximumAngularDrag;

	[Space(4f)]
	public float BlastRadius;

	public float BlastMaxProjectileDamage;

	public float BlastImpulseForce;

	[Space(4f)]
	public ParticleSystem RocketFlames;

	public ParticleSystem RocketSmoke;

	public string RocketSFXParams;

	[Space(4f)]
	public GameObject ParentHideAfterExploded;

	public int IdxDamagedEffectExplosion;

	private int heat1Radar2;

	private TargetedUnit targetedUnit;

	private FlaresChaffs flaresChaffs;

	private float radiusProximityBlast;

	private TrackerLockedOn trackerLockedOnAndMiscData;

	private State state;

	private float stateParam;

	private double dynamicDragFactor;

	private float angleOfAttack;

	private float angleOfAttackMaxInv;

	private Vector3 axisRotToTarget;

	private float angleToTarget;

	private float angleToTargetMaxInv;

	private float timeRocketEngineOn;

	private AudioSource rocketAudioSource;

	private int markerUniqueId;

	private float timeCheckLineOfSight;

	public const float MissileTopSpeedKMH = 4000f;

	public const float MissileTopSpeedMS = 1111.1112f;

	private const float HighAltitude = 5000f;

	private const float HighAltitudeInv = 0.0002f;

	private const float VeryHighAltitude = 7500f;

	private const float DistMoveClearLauncher = 15f;

	private const float DistToTargetChangeAscend = 10000f;

	private const float TimeCheckSpoofed = 0.5f;

	private const float TimeToInterceptStartLockOnDecoys = 6f;

	private const float RocketAudioSelfVolumeAfterShutOff = 0.3f;

	private static readonly float[] DotMinSpoofingDifficulty;

	private static readonly float[] DistStopAscendDifficulty;

	private static readonly float[] SlopeStopAscendDifficulty;

	private static readonly float[] DurationNotchedDifficulty;

	private const float MinNotchCosine = 0.99863f;

	private const float GndDistLoseTrackOnPoor = 20f;

	public override PhysTypeSystem PhysType => default(PhysTypeSystem);

	public override Vector3 Dimensions => default(Vector3);

	public override Vector3 Velocity => default(Vector3);

	public Vector3 VeloNorm { get; private set; }

	public override Vector3 CenterOfMassRigidWS => default(Vector3);

	public float Altitude => 0f;

	public int Heat1Radar2 => 0;

	public State CrtState => default(State);

	public bool IsNotched => false;

	public bool HasLostTrack => false;

	public PhysSystem TargetedPhysSystem => null;

	public float InterceptionETA { get; private set; }

	public string InterceptionETAStr => null;

	public string TrackingQualityStr => null;

	public float MarkerThreatParam { get; private set; }

	public bool MarkerLockedOn { get; private set; }

	public Vouch MarkerVouchedFor { get; private set; }

	private bool IsRocketEngineOn => false;

	private float ConditionalLiftEffect => 0f;

	private float ConditionalTurnEffect => 0f;

	private float DurationDespawn
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private float TimeNow => 0f;

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
	}

	private void CalculateVelo()
	{
	}

	private void CalculateDrag()
	{
	}

	private bool CalculateTargetingData()
	{
		return false;
	}

	private bool CheckCanStartTracking(Vector3 normVecToTarget, float distToTarget, Vector3 posTarget)
	{
		return false;
	}

	private Vector3 AscendToStartTracking(Vector3 normVecToTarget, float distToTarget, Vector3 posMissile, Vector3 posTarget)
	{
		return default(Vector3);
	}

	private void LoseTrack(Vector3 posTarget, float timeNow)
	{
	}

	private int EvaluateNotch(AircraftPhysics aircraftTarget, Vector3 normVecToTarget, float timeNow)
	{
		return 0;
	}

	private int EvaluateDecoys(AircraftPhysics aircraftTarget)
	{
		return 0;
	}

	private void ApplyForces()
	{
	}

	private void ApplyTorque()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
	}

	private void SetCollisionDetectionMode(CollisionDetectionMode mode)
	{
	}

	public void Store(Transform launchRack, WeaponsConfig.TrackingQuality trackingQuality)
	{
	}

	public void Prep(Rigidbody launcherRigid, bool abort = false)
	{
	}

	public WeaponsConfig.FiringState Launch(TargetedUnit targetedUnit)
	{
		return default(WeaponsConfig.FiringState);
	}

	private void Ascend()
	{
	}

	private void Spoof()
	{
	}

	private void Defeat()
	{
	}

	public void Explode(Rigidbody impactedRigid = null)
	{
	}

	private void Despawn()
	{
	}

	private void EngageTargetedUnit(TargetedUnit targetedUnit)
	{
	}

	private void OtherCanEngageTargetedUnit()
	{
	}

	private void DisengageTargetedUnit()
	{
	}

	public void AddMarker(bool isLockedOn = false)
	{
	}

	public void RemoveMarker()
	{
	}

	public void UpdateMarkerBasedOnVouchedFor()
	{
	}

	public void SetMarkerVouchedFor(Vouch vouch)
	{
	}
}
