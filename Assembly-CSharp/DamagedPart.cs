using UnityEngine;

public class DamagedPart : MonoBehaviour
{
	public Mesh CustomColliderMesh;

	public float TimeAlive;

	public Transform ParentWreckLateDetach;

	public float TimeLateDetach;

	public Vector3 ImpulseLateDetach;

	public bool AsChildAddCollider;

	[Space(6f)]
	public int IdxTarget;

	[Space(6f)]
	public int InitialParentMsObjUniqueId;

	protected Rigidbody partRigid;

	protected float partMass;

	private const float TimeFlagSpecialDetach = -999f;

	private const float TimeAliveMax = 100000f;

	private const float TimeLongLived = 1000f;

	private const float TimeReenableDamageableCollisions = 4f;

	private const float MinSpeedEnableContinuousCollisionsSq = 3600f;

	public bool IsRegistered { get; private set; }

	private bool IsSpecialLateDetach => false;

	public bool Prepare(float partMass, Vector3 explosionPosLocalParent, float explosionForce)
	{
		return false;
	}

	public void PrepareClearLateDetach()
	{
	}

	public void Register(Transform parent, float timeOffset, float timeAliveRandomOffset)
	{
	}

	public Rigidbody CreatePartRigid(Vector3 velocity, float drag, float mass = -1f)
	{
		return null;
	}

	public virtual void TriggerDamagedEffects()
	{
	}

	public virtual int RefreshStatus(float dt, float minY)
	{
		return 0;
	}

	public void RefreshOnFixedUpdate()
	{
	}

	public void PrepRemoval()
	{
	}
}
