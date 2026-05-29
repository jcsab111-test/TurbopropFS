using UnityEngine;

public sealed class EnemySAMCommandUnit : EnemyUnit
{
	[Space(3f)]
	public Transform MainRadar;

	public Transform TrackingRadar;

	public float AngRetractedTrackingRadar;

	public string RadarAnimClipName;

	public string DeployRetractSFXName;

	[Space(6f)]
	public EnemiesConfig.EnemyTargetType TargetType;

	public EnemiesConfig.EnemyActivation Activation;

	public EnemiesConfig.EnemyDeactivation Deactivation;

	public EnemiesConfig.EnemyMissileTracking MissileTracking;

	[Space(3f)]
	public float FiringRange;

	public float ActivationRange;

	public float IdleTime;

	public float MissileMix;

	private ArrayR<EnemySAMLauncherUnit> launcherUnits;

	private ArrayR<TargetedUnit> targetedUnits;

	private Animation ownAnimation;

	private AnimationState radarAnimState;

	private float timerWaitForAnim;

	private bool alignRetractRadars;

	private float timeCheckActivateDeactivate;

	private float timeTargetsListRefresh;

	private TargetedUnit trackedTargetedUnit;

	private Vector3 batteryCentroidCont;

	private float batteryRadius;

	private float batteryRadiusSq;

	private float firingRangeSq;

	private const float TimeNextActivationCheck = 2f;

	private const float TimeNextRefreshTargetsList = 5f;

	private const float TimeAddedAfterRetract = 10f;

	private const float TimeTrackFireAscend = 3f;

	private const float RadarNearbyRadiusSq = 400f;

	private const float AddedNearbyRadius = 50f;

	private const float AddedDetectRange = 2000f;

	private const float AngSpeedMainRadar = 45f;

	private const float AngSpeedTrackingRadar = 120f;

	public bool IsDeployedOrDeploying { get; private set; }

	public bool MissilesDepleted { get; private set; }

	private void Awake()
	{
	}

	private void Start()
	{
	}

	protected override void OnDestroy()
	{
	}

	public override void SetConfigString(string configString)
	{
	}

	private void Update()
	{
	}

	private bool UpdateDuringAnim()
	{
		return false;
	}

	private void UpdateWhenDeployed()
	{
	}

	private void UpdateWhenRetracted()
	{
	}

	private bool UpdateRadarRotation(Transform radarTrans, float angSpeed)
	{
		return false;
	}

	private void DeployRetract(bool deploy)
	{
	}

	private void RefreshUnitsToTarget(int activation1fire2)
	{
	}

	private void RefreshDetectAndTarget()
	{
	}

	private bool RefreshTrackingAndEngage()
	{
		return false;
	}

	private void BeginUnitTracking(TargetedUnit targetedUnit)
	{
	}

	private void EndUnitTracking()
	{
	}

	private bool EngageTrackedTarget(PhysSystem physSystemTarget, Vector3 vector)
	{
		return false;
	}
}
