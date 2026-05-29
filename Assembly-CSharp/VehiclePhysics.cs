using UnityEngine;

public class VehiclePhysics : BaseVehPhysics, IDamageReceiver
{
	public enum EngineState
	{
		OFF = 0,
		ON = 1,
		NOFUEL = 10,
		DEFECTIVE = 100
	}

	[Space(4f)]
	public float MaxSpeed;

	public float MaxAcceleration;

	public float MaxDeceleration;

	public float ThrottleChangeRate;

	[Space(8f)]
	public float FixedAxleLocalZ;

	[Range(30f, 50f)]
	public float MaxSteerAngle;

	public float ChangeSteerAngleRate;

	public bool LimitSteerAngleWithSpeed;

	public float LimitCentrifugalAcceleration;

	[Space(8f)]
	public float AutoSpeedMin;

	public float AutoSpeedMax;

	public float InfoSpeed80PercentKMH;

	[Space(8f)]
	public AudioClip EngineClip;

	[Range(0f, 1f)]
	public float EngineMinVolume;

	[Range(0f, 1f)]
	public float EngineMaxVolume;

	[Range(0.1f, 1f)]
	public float EngineMinPitch;

	[Range(0.5f, 1.5f)]
	public float EngineMaxPitch;

	[Space(5f)]
	public float EngineRPMIdle;

	public float EngineRPMMax;

	[Space(8f)]
	public Useful.EventReceivers[] WarningEventReceivers;

	[Space(8f)]
	public float DebugSpeed;

	public float DebugAcceleration;

	public float DebugOther;

	private float wheelBase;

	private float wheelBaseInv;

	private float highSpeedSqMS;

	private float crtSteerAngle;

	private EngineState crtEngineState;

	private float motorTorquePerWheel;

	private int wantedSpeedRateSign;

	private AudioSource engineSoundSource;

	public override PhysTypeSystem PhysType => default(PhysTypeSystem);

	public float MaxSpeedMS => 0f;

	public override float MaxDecel => 0f;

	public int AutoBrakes => 0;

	public float SteerInput { get; private set; }

	public float ThrottleInput { get; private set; }

	public float BrakesInput { get; private set; }

	public float CrtSteerAngle => 0f;

	public EngineState CrtEngineState
	{
		get
		{
			return default(EngineState);
		}
		set
		{
		}
	}

	public float CrtEngineRPMNormalized { get; private set; }

	public float CrtEngineRPM => 0f;

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void OnDestroy()
	{
	}

	private void Update()
	{
	}

	public void Move(float dt, float steerInput, float throttleInput, float brakesInput)
	{
	}

	private void CalculateForwardSpeed(float dt)
	{
	}

	private void CalculateSteering(float dt)
	{
	}

	private void AutoSpeedBrakes()
	{
	}

	protected override void UpdateWheels(float dt, bool applyTorques = true)
	{
	}

	public float GetSpeedLimitForSteer(float steerAngleRadians)
	{
		return 0f;
	}

	public bool ToggleAutoBrakes()
	{
		return false;
	}

	public bool ToggleReverse()
	{
		return false;
	}

	protected override void NonControlledInputs(bool immobile)
	{
	}

	protected override void SetImmobilized(ProxyColliders proxy)
	{
	}

	public override void EndImmobilized(bool becomeMobile)
	{
	}

	public override float GetConsumptionRate(FuelSystem fuelSystem)
	{
		return 0f;
	}

	public void ApplyDamage(Damageable.DamageData dmgData)
	{
	}

	public void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}

	public override void SendWarningEventMessage(WarningsDisplay.WarnType warnType)
	{
	}
}
