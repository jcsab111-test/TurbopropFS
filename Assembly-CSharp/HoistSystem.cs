using System;
using UnityEngine;

public sealed class HoistSystem : ExplicitInitBehaviour
{
	[Serializable]
	public sealed class HoistInst
	{
		public Transform DrumCont;

		public GameObject Drum;

		public MeshFilter ProcRope;

		public Transform Hook;

		[Space(4f)]
		public Transform RelatedDoor;

		public Vector3 StepInsidePos;

		[Space(4f)]
		public float AngleDrumDeployed;

		public float AngleRopeDeployed;

		private HoistSystem parentSystem;

		private Interior.DoorOperation relatedDoorOp;

		private ProxyColliders.ProxyLink proxyHookLink;

		private PhysAttachement crtPhysAttached;

		private float crtRopeLength;

		private float lastMaxRopeLength;

		private float timeLastMaxRopeLength;

		private float stepExtendRetract;

		private float rotateDrumTimeInv;

		private float rotateRopeTimeInv;

		public bool IsRetracted => false;

		public bool IsRetracting => false;

		public bool IsRetractedOrRetracting => false;

		public bool IsExtended => false;

		public bool IsExtending => false;

		public bool IsExtendedOrExtending => false;

		public bool IsFreeHanging => false;

		public bool IsGoingToDrum => false;

		public bool IsAtLiftedPos => false;

		public bool IsGoingToLiftedPos => false;

		public bool IsAtGroundPos => false;

		public bool IsGoingToGroundPos => false;

		public bool IsAtGroundPosOrGoing => false;

		public bool IsAtAPos => false;

		public bool IsAttached => false;

		public ProxyColliders.ProxyLink ProxyHookLink => null;

		public void Init(HoistSystem parentSystem, Interior interior)
		{
		}

		public void Clear()
		{
		}

		public void UpdateRopeMesh()
		{
		}

		public void Update(float dt, HoistingConditions conditions)
		{
		}

		private void UpdateFreeHanging(float dt)
		{
		}

		private void UpdateExtensionRetraction(float dt)
		{
		}

		private void OnExtensionStarted()
		{
		}

		private void OnRetractionEnded()
		{
		}

		private void SetExtendRetract(bool extend)
		{
		}

		public int EnableDisableProxyHookLinkColliderRaycast(int restoreLayer)
		{
			return 0;
		}

		public PhysAttachement SetGoToPos(bool liftedPos, PhysSystem theHoistedOne)
		{
			return null;
		}

		public void DetachHoistedOne(int finalPhase = 2, Vector3 finalPos = default(Vector3))
		{
		}
	}

	public enum HoistingConditions
	{
		Unsuitable = 0,
		Damaged = 1,
		Suitable = 2
	}

	[Space(5f)]
	public PersonInteraction PersonInteract;

	[Space(5f)]
	public float MaxSpeedForHoisting;

	public float MaxTiltAngForHositing;

	public float MaxGndDistAllowDetach;

	public float MaxDistAllowAttach;

	[Space(5f)]
	public HoistInst[] Hoists;

	[Space(5f)]
	public float RotateSpeed;

	public float RopeSpoolingSpeed;

	public float StandardHookGndHeight;

	public float StandardHookWaterHeight;

	public float DrumGndHeight;

	public float LiftedProcLength;

	public float BaseRopeLength;

	public float MaxRopeLength;

	[Space(5f)]
	public float RadProceduralRope;

	public Vector2 UVProceduralRope;

	private PhysSystem phys;

	private float limitUpYForHoisting;

	private float timeCheckForLiftedPos;

	private static int layerMaskCollisions;

	private static Vector3[] VertsSectionProceduralRope;

	private static Vector3[] NormsSectionProceduralRope;

	private const int NumSectionsPerRope = 2;

	private const int NumVertsPerSection = 6;

	public bool IsAvailable { get; set; }

	private bool AllowDetach => false;

	private float StndAttachYCoord => 0f;

	public override void ExplicitInit()
	{
	}

	private void Start()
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

	public PhysAttachement ToggleHoistLift(int idxHoist, PhysSystem theHositedOne)
	{
		return null;
	}

	public int StateHoist(int idxHoist)
	{
		return 0;
	}

	private HoistingConditions EvaluateConditions()
	{
		return default(HoistingConditions);
	}

	private float GetExtendedRopeLength(HoistInst hoist)
	{
		return 0f;
	}

	private void FillProceduralRopeMesh(MeshFilter proceduralRope, float ropeLength)
	{
	}
}
