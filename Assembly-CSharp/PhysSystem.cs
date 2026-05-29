using UnityEngine;

public abstract class PhysSystem : ExplicitInitBehaviour
{
	public enum MobilityState
	{
		Mobile = 0,
		Immobile = 1,
		Immobilized = 2,
		ToImmobilize = 10
	}

	public string InfoPrefabName;

	protected Rigidbody ownRigid;

	public MissionsManager.VehiclePrepPrms PrepPrms => null;

	public Rigidbody OwnRigid => null;

	public abstract PhysTypeSystem PhysType { get; }

	public bool IsMechanical => false;

	public bool IsCrtControllable => false;

	public Vector3 Position => default(Vector3);

	public Vector3 Forward => default(Vector3);

	public virtual float Heading
	{
		get
		{
			return 0f;
		}
		protected set
		{
		}
	}

	public virtual float GroundDist
	{
		get
		{
			return 0f;
		}
		protected set
		{
		}
	}

	public bool InWater { get; set; }

	public virtual Vector4 ContactNormalAndY => default(Vector4);

	public virtual ProxyColliders ProxyColl => null;

	public virtual ProxyColliders IsOnProxyCollider => null;

	public Rigidbody IsOnProxyLinkedToRigid => null;

	public GameObject IsOnProxyLinkedToObject => null;

	public abstract Vector3 Dimensions { get; }

	public virtual float ForwardSpeed { get; protected set; }

	public virtual float FwdAndBackSpeed
	{
		get
		{
			return 0f;
		}
		protected set
		{
		}
	}

	public virtual float FwdAndBackSpeedAbs
	{
		get
		{
			return 0f;
		}
		protected set
		{
		}
	}

	public virtual float Velo { get; protected set; }

	public virtual Vector3 Velocity => default(Vector3);

	public virtual Vector3 Acceleration
	{
		get
		{
			return default(Vector3);
		}
		protected set
		{
		}
	}

	public virtual float AdditionalDragFactor
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public virtual float GAcc => 0f;

	public virtual Vector3 CenterOfMassRigidWS => default(Vector3);

	public MobilityState Mobility { get; set; }

	public bool IsBodyDestroyed { get; protected set; }

	public bool IsMostlyDestroyed { get; protected set; }

	public virtual bool IsFullyDestroyed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int ActiveLOD { get; set; }

	public bool CanBeLeftHere => false;

	public virtual float GetConsumptionRate(FuelSystem fuelSystem)
	{
		return 0f;
	}

	public virtual void ResetRigidbodyParams()
	{
	}

	public virtual void DisableProxyColliders()
	{
	}

	public virtual void SendWarningEventMessage(WarningsDisplay.WarnType warnType)
	{
	}

	public ProxyColliders CheckOnProxy(out RaycastHit hitInfo)
	{
		hitInfo = default(RaycastHit);
		return null;
	}

	public ProxyColliders CheckOnProxy()
	{
		return null;
	}

	public virtual void MoveTransformToPosOnProxy(Transform transToMove, bool useLinkedInsteadOfProxy = false)
	{
	}

	public ProxyColliders CheckObstructsCargoBayEntrance(ProxyColliders onProxyCollider)
	{
		return null;
	}

	public virtual WheelCollider[] GetWheelCollidersInOrder()
	{
		return null;
	}
}
