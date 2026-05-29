using UnityEngine;

public class CargoHook : ExplicitInitBehaviour
{
	public VTOLPhysics VTOLPhys;

	public CargoBay CargoBay;

	[Space(5f)]
	public CamPivot CamPivotHook;

	public float CamAimTowardHookCoef;

	[Space(5f)]
	public float MaxAttachDistSq;

	public Transform HookDrum;

	public Transform Hook;

	[Space(5f)]
	public Transform SectionProcRope;

	[Space(3f)]
	public MeshFilter ProceduralRope;

	public Vector2 UVProceduralRope;

	public float RadProceduralRope;

	public Vector3 ClampProceduralRope;

	[Space(3f)]
	public MeshFilter ProcRopesInHook;

	public Vector2 UVProcRopesInHook;

	public GameObject RopesInHook;

	public Transform[] LocatorsRopesInHook;

	[Space(5f)]
	public GameObject RopePrefab;

	public Vector3 RopeAtachementPos;

	public float RopeFixedHeight;

	public float ExtendedHookYLocalPos;

	public float StandardHookGndHeight;

	public float DrumRotateSpeed;

	public float RopeSpoolingSpeed;

	public float AdjustAnchorSpeed;

	public float CalmRadBringRopeUnder;

	[Space(5f)]
	public float JointHeight;

	public float JointLinSpring;

	public float JointLinDamper;

	public float JointAngSpring;

	public float JointAngDamper;

	public float JointAngXZLimit;

	[Space(5f)]
	public float DragHooked;

	public Vector3 InertiaTensorHooked;

	public float AccBringRopeUnder;

	[Space(5f)]
	public float AircraftAddedDragByHook;

	public float AircraftAddedDragByLoad;

	private ProxyColliders proxyColl;

	private float originalDrumZAngle;

	private float rotateDrumTimeInv;

	private float originalHookXLocalPos;

	private float originalHookYLocalPos;

	private float extendedHookTimeInv;

	private float stepExtendRetract;

	private Interior.DoorOperation doorOpHook;

	private ConfigurableJoint ropeTopJoint;

	private CharacterJoint ropeHookJoint;

	private Rigidbody ropeRigid;

	private CargoItem hookedItem;

	private Rigidbody hookedRigid;

	private float originalDragHooked;

	private Vector3 originalInertiaTensorHooked;

	private float maxDistTillRopeBreakSq;

	private static Vector3[] VertsSectionProceduralRope;

	private static Vector3[] NormsSectionProceduralRope;

	private const int NumSections = 3;

	private const int NumVertsPerSection = 8;

	private static Vector3[] VertsSectionProcRopesInHook;

	private static Vector3[] NormsSectionProcRopesInHook;

	private const int NumSectionsRIH = 8;

	private const int NumSectionsRIHP2 = 4;

	private const int NumVertsPerSectionRIH = 5;

	public bool IsAvailable { get; set; }

	public int RopeExtendedState => 0;

	public bool HasHookedItem => false;

	public CargoItem HookedItem => null;

	public bool CanTryDetachHookedItem => false;

	public override void ExplicitInit()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void LateUpdate()
	{
	}

	private void FixedUpdate()
	{
	}

	private void BringRopeUnder(float crtRopeHeight)
	{
	}

	public bool ExtendRetractHook()
	{
		return false;
	}

	private void ExecuteExtensionRetraction(float dt)
	{
	}

	private void CreateRope()
	{
	}

	private bool DestroyRope()
	{
		return false;
	}

	public void AttachDetachHook()
	{
	}

	private void DetachHookedItem()
	{
	}

	private void SetResetHookedRigidParams(bool reset = false)
	{
	}

	private void FillProceduralRopeMesh()
	{
	}

	private void FillRopeSections(Vector3[] vertices, Vector3[] normals)
	{
	}

	private void FillProceduralRopesInHookMesh()
	{
	}

	private void FillRopesInHookSections(Vector3[] vertices, Vector3[] normals, Transform[] locators, int idxVert = 20)
	{
	}
}
