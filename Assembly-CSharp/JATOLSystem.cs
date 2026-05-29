using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class JATOLSystem : MonoBehaviour, IDamageReceiver
{
	public enum Mode
	{
		OFF = 0,
		AUTO = 1,
		MANUAL = 2
	}

	private enum Phase
	{
		Grounded = 0,
		TakingOff = 1,
		Flying = 2,
		Landing = 3,
		Halting = 4
	}

	public enum JetsState
	{
		Retracted = 0,
		Retracting = 1,
		ToBeRetracted = 2,
		ToBeDeployed = 9,
		Deployed = 10,
		Deploying = 11
	}

	public enum JatoGroupType
	{
		Damaged = 0,
		ThrustFixed = 1,
		LiftFixed = 2,
		BrakingFixed = 3,
		ThrustRotary = 11,
		LiftRotary = 12
	}

	[Serializable]
	public sealed class JatoPod
	{
		public Transform PodTrans;

		public GameObject Nozzles;
	}

	[Serializable]
	public sealed class JatoGroup
	{
		public JatoGroupType GroupType;

		public string JetsDeployAnimClipName;

		public int JetsAnimLayer;

		public float ThrustAcc;

		[Space(3f)]
		public JatoPod[] Pods;

		[Space(3f)]
		public Transform[] FlameContainers;

		[Space(3f)]
		public GameObject[] Flames;

		[HideInInspector]
		public JetsState JetsState;

		private Animation parentAnimation;

		private AnimationState jetsDeployAnimState;

		private float currentPodsAngle;

		public bool IsDamaged => false;

		public bool IsThrust => false;

		public bool IsLift => false;

		public bool IsBrakes => false;

		public bool CanRotate => false;

		public bool IsJetsAnimPlaying => false;

		public bool AreJetsDeployedOrDeploying => false;

		public float CrtPodsAngle => 0f;

		public float FiringFraction { get; private set; }

		public void Init(Animation animation)
		{
		}

		public void EnableDisableProxyColl(ProxyColliders proxyColl, bool enable)
		{
		}

		public Vector3 GetThrustAccForce()
		{
			return default(Vector3);
		}

		public bool RotateTowards(float targetAngle, float deltaAngle)
		{
			return false;
		}

		public void DeployRetractJets(bool deploy)
		{
		}

		public void JetsAnimNearEnds(int animPos)
		{
		}

		private void RefreshFlameContainers(int idx = -1)
		{
		}

		public float FireFlames(float firingFraction)
		{
			return 0f;
		}
	}

	public enum InfoJatoPhase
	{
		Off = 0,
		Deployed = 1,
		DeployedFwd = 2,
		DeployedBack = 3,
		DeployedLand = 4,
		BoostFlight = 5,
		PrepTakeOff = 6,
		TakingOff = 7,
		BoostTakeOff = 8,
		PrepLand = 9,
		Landing = 10,
		BoostLand = 11,
		Halting = 12,
		BoostHalt = 13,
		TurningOn = 14,
		TurningOff = 15,
		Damaged = 16,
		OutOfFuel = 17,
		None = 18
	}

	public GameObject JatoContainer;

	public JatoGroup[] JatoGroups;

	[Space(4f)]
	public float StndTransitionTime;

	public float AngularSpeed;

	public float ThrustPodsAngle;

	public float ThrustPodsLiftOffAngle;

	public float LiftPodsLiftAngle;

	public float LiftPodsLiftOffAngle;

	public float LiftPodsThrustAngle;

	public float LiftPodsBrakesAngle;

	[Space(4f)]
	public Transform IntakeCapLeft;

	public Transform IntakeCapRight;

	public float OpenIntakesAngle;

	[Space(4f)]
	public float GndDistEndLiftOff;

	public float GndDistEndThrust;

	public float GndDistTriggerLift;

	public float MaxThrottleForLanding;

	public float MaxSinkRate;

	public float StallFractionLiftOff;

	public float TimeLimitLiftOff;

	public Transform PosForceLiftOff;

	public float VertForceReduced;

	[Space(4f)]
	public float AddedDrag;

	public float AddedDragThrustDeployed;

	public float AddedDragBrakesDeployed;

	[Space(4f)]
	public float FuelConsPerUnitOfThrustAcc;

	public int MaxNumJatoGroupsOnAtOnce;

	[Space(4f)]
	public bool CanUseWhileFloating;

	[Space(4f)]
	public AudioClip JetFlameClip;

	[Range(0f, 1f)]
	public float JetFlameVolume;

	[Range(0.2f, 2f)]
	public float JetFlamePitch;

	public float JetFlameVolumeMinDist;

	public float JetFlameVolumeMaxDist;

	[Space(4f)]
	public AudioClip ActuateClip;

	[Range(0f, 1f)]
	public float ActuateVolume;

	[Range(0.2f, 2f)]
	public float ActuatePitch;

	private Rigidbody ownRigid;

	private Animation ownAnimation;

	private AircraftPhysics aircraft;

	private AircraftAIInput aiInput;

	private Floatable floatable;

	private FuelSystem fuelSystem;

	private bool proxyCollidersSet;

	private Mode crtMode;

	private int crtSubMode;

	private Phase crtPhase;

	private InfoJatoPhase infoPhase;

	private float transitionTimer;

	private bool intakesRotating;

	private float liftOffAltitude;

	private float liftOffTimer;

	private bool manualBoostOn;

	private float maxFuelConsumptionInv;

	private bool liftPodsCanBrake;

	private AudioSource jetFlameSoundSource;

	private AudioSource actuateSoundSource;

	private const int NonSubMode = -1000;

	private const float FrozenTransition = -9999f;

	private const float AtStartTime = 20f;

	private const float MidAtStartTime = 30f;

	private const float AutoModeAtStartTime = 40f;

	public bool IsAvailable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Mode CrtMode => default(Mode);

	public bool IsTransitioning => false;

	public bool IsDamaged => false;

	public bool IsOutOfFuel => false;

	private bool IsDisabledByWater => false;

	public bool ManualBoostOn
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public bool AutoModeAtStart
	{
		set
		{
		}
	}

	private bool IsLiftOffSubMode => false;

	private bool IsSlowDownSubMode => false;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void FixedUpdate()
	{
	}

	private bool UpdateRotatePods(float dt, float liftPodsAng = 0f, float thrustPodsAng = 0f)
	{
		return false;
	}

	private void UpdateRotateIntakeCaps(float dt)
	{
	}

	private void PlayStopActuateSound(bool play)
	{
	}

	private void SwitchSlowDownSubMode(float dt)
	{
	}

	private void SwitchAccelerateSubMode(float dt)
	{
	}

	private void SwitchLiftOffSubMode(float dt)
	{
	}

	private void SwitchPrepLandSubMode(float dt)
	{
	}

	private void SwitchSubMode(int newSubMode, float dt, float liftPodsAng = 0f, float thrustPodsAng = 0f)
	{
	}

	public bool SwitchMode()
	{
		return false;
	}

	public bool TurnBoostOnOff(bool turnOn)
	{
		return false;
	}

	public int GetPhaseInfo(ref InfoJatoPhase info)
	{
		return 0;
	}

	public void GetPhaseInfoRequirements(int phaseInfoResult, out float throttle, out float speed, out float distGnd, out bool gear, out bool brakes)
	{
		throttle = default(float);
		speed = default(float);
		distGnd = default(float);
		gear = default(bool);
		brakes = default(bool);
	}

	private void RefreshAdditionalDrag()
	{
	}

	private void AddSubtractDrag(bool add, ref float drag)
	{
	}

	private void JetsAnimNearStart(int idxJatoGroup)
	{
	}

	private void JetsAnimNearEnd(int idxJatoGroup)
	{
	}

	public void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
