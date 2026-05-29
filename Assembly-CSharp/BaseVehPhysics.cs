using System;
using UnityEngine;

public abstract class BaseVehPhysics : PhysSystem
{
	[Serializable]
	public sealed class WheelParams
	{
		public Transform Model;

		public WheelCollider WCollider;

		public bool Steerable;

		public bool Motor;

		[HideInInspector]
		public float RotAngle;

		[HideInInspector]
		public float LerpBetween;

		public bool OwnsWheelCollider => false;

		public void EnableDisableWheelCollider(bool enable)
		{
		}
	}

	[Space(8f)]
	public string ProxyCollidersName;

	[Space(8f)]
	public WheelParams[] Wheels;

	[Range(0.01f, 0.25f)]
	public float WheelsDampRotation;

	[Space(8f)]
	public Vector3 SizeVehicle;

	public float SizeOffsetZ;

	public float GroundClearance;

	public Transform CenterOfMass;

	public Vector3 InertiaTensor;

	public float TerminalVelocity;

	protected ProxyColliders ownProxyColliders;

	protected ProxyColliders proxyParent;

	protected Vector3 posOnProxyLocal;

	protected Vector3 forwardProxyLocal;

	protected Vector3 upProxyLocal;

	protected float maxSpeedSqMS;

	protected float brakingTorquePerWheel;

	protected int halfNumWheels;

	protected float radWheels;

	protected float dragTerminalVelo;

	protected float timerSettle;

	protected const float CantDriveProxySqVelo = 100f;

	public override ProxyColliders ProxyColl => null;

	public override ProxyColliders IsOnProxyCollider => null;

	public override float FwdAndBackSpeed { get; protected set; }

	public override float FwdAndBackSpeedAbs { get; protected set; }

	public override Vector3 Acceleration { get; protected set; }

	public virtual float MaxDecel => 0f;

	public override Vector3 Dimensions => default(Vector3);

	public bool Reverse { get; set; }

	public float CrtAbsWheelsAngSpeed { get; protected set; }

	public float CrtAbsSpeedFromWheels { get; protected set; }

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

	public bool CanBeDrivenOnProxy => false;

	public bool CanExitCargoBay => false;

	public CargoBay InsideCargoBay => null;

	protected void ExplicitInitRigidAndOthers()
	{
	}

	protected void ExplicitInitProxyColliders()
	{
	}

	protected int AwakeWheels()
	{
		return 0;
	}

	protected virtual void Start()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	protected abstract void UpdateWheels(float dt, bool applyTorques = true);

	protected void UpdateForTerminalVelo(float veloSq = -1f)
	{
	}

	public void EnableDisableMovement(bool enable, float dt = 0f)
	{
	}

	protected virtual void NonControlledInputs(bool immobile)
	{
	}

	protected virtual void SetImmobilized(ProxyColliders proxy)
	{
	}

	public virtual void EndImmobilized(bool becomeMobile)
	{
	}

	protected void AddImmobilizedCollider()
	{
	}

	public void RemoveImmobilizedCollider()
	{
	}

	public void RefreshOwnProxyColliders(float dt)
	{
	}

	public Vector3 GetPosOnProxy(bool worldSpace = true)
	{
		return default(Vector3);
	}

	public void ChangePosOnProxy(float longitudeDelta, float heightDelta = 0f, float angleDelta = 0f)
	{
	}

	public override void MoveTransformToPosOnProxy(Transform transToMove, bool useLinkedInsteadOfProxy = false)
	{
	}

	public override WheelCollider[] GetWheelCollidersInOrder()
	{
		return null;
	}

	private void MaintainPosOnCamMoved(FollowCams followCams)
	{
	}

	public override void ResetRigidbodyParams()
	{
	}

	public override void DisableProxyColliders()
	{
	}
}
