using UnityEngine;

public class BombPhysics : PhysSystem, IOrdnance
{
	public enum State
	{
		None = 0,
		StoredInert = 1,
		PrepInert = 2,
		ReleasedInert = 3,
		Falling = 4,
		Exploded = 5,
		Despawn = 6
	}

	public WeaponsConfig.Kind BombKind;

	[Space(4f)]
	public float Drag;

	public float AngularDrag;

	public float CapsuleRadius;

	public float CapsuleHeight;

	public int CapsuleDirection;

	public PhysicMaterial PhysMaterial;

	public CollisionDetectionMode CollisionMode;

	[Space(4f)]
	public float BlastRadius;

	public float BlastMaxProjectileDamage;

	public float BlastImpulseForce;

	public float MinCollisionImpulseExplode;

	public float TimeLimitExplode;

	[Space(4f)]
	public GameObject LightBulb;

	public GameObject ParentHideAfterExploded;

	public int IdxDamagedEffectExplosion;

	protected Rigidbody launcherRigid;

	protected State state;

	protected float stateParam;

	protected float tempParam;

	protected Vector3 prevVelo;

	protected Vector3 motionPlaneDirNorm;

	protected Vector3 motionPlanePosCont;

	protected const float TimeFallingInert = 1f;

	protected const float AngularAcceleration = 200f;

	protected const float MinStartRollingSpeed = 100f;

	protected const float PlaneUninitializedFlagY = -99999f;

	public override PhysTypeSystem PhysType => default(PhysTypeSystem);

	public override Vector3 Dimensions => default(Vector3);

	protected Vector3 InertVelo => default(Vector3);

	protected float InertAngVelo => 0f;

	protected bool MotionPlaneUninitialized => false;

	protected float TimeNow => 0f;

	public override void ExplicitInit()
	{
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	public void Store(Transform launchRack, WeaponsConfig.TrackingQuality trackingQuality = WeaponsConfig.TrackingQuality.Num)
	{
	}

	public void Prep(Rigidbody launcherRigid, bool abort = false)
	{
	}

	public WeaponsConfig.FiringState Launch(TargetedUnit _)
	{
		return default(WeaponsConfig.FiringState);
	}

	protected void Fall()
	{
	}

	public void Explode(Rigidbody impactedRigid = null)
	{
	}

	protected void Despawn()
	{
	}

	protected void DespawnNow()
	{
	}
}
