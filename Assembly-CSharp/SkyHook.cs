using UnityEngine;

public class SkyHook : MonoBehaviour, IDamageReceiver
{
	public enum State
	{
		Retracted = 0,
		Deployed = 1,
		Retracting = 2,
		Deploying = 3,
		Unknown = 99,
		Damaged = 111
	}

	public enum ItemPhase
	{
		None = 0,
		Deploying = 1,
		Ready = 2,
		Caught = 3,
		Towed = 4,
		Reeling = 5,
		Storing = 6,
		Stored = 7,
		CutAlign = 8,
		CutSpeed = 9,
		Dropped = 10,
		DroppedGear = 11,
		Unknown = 99
	}

	private enum CraneState
	{
		Idle = 0,
		OpeningJammed = 1,
		Ready = 2,
		Deploying = 3,
		DeployingRod = 4,
		RetractingRod = 5,
		ReelingItem = 6,
		AligningItem = 7,
		SettlingItem = 8,
		Retracting = 9,
		Damaged = 111
	}

	public GameObject SkyhookContainer;

	public GameObject SkyhookBase;

	[Space(4f)]
	public AircraftPhysics Aircraft;

	public CargoBay CargoBay;

	[Space(4f)]
	public Animation Animation;

	public string ArmsAnimClipName;

	public int ArmsAnimLayer;

	public string GuardsAnimClipName;

	public int GuardsAnimLayer;

	[Space(2f)]
	public float AddedDragDeployed;

	[Space(4f)]
	public Vector2[] DistScoreGraph;

	public Vector2[] RatioScoreGraph;

	[Space(4f)]
	public float IntersXMidExtent;

	[Space(4f)]
	public float SpeedReel;

	public float YDistSettleOnFloor;

	public Vector3 PersonStoreLocalPosOnProxy;

	[Space(4f)]
	public Transform CraneFrame;

	public Transform CraneArmPivot;

	public Transform CraneArm;

	public Transform CatchingRod;

	public Transform CatchingLock;

	public Transform ExtensionRod;

	public float CrnFrameRetractedXAng;

	public float CrnFrameDeployedXAng;

	public float CrnFrameSettlingXAng;

	public float CrnArmRetractedXAng;

	public float CrnArmDeployedXAng;

	public float CrnArmAvoidXAng;

	public float CrnArmSettlingXAng;

	public float CthRodRetractedZ;

	public float CthRodDeployedZ;

	public float CthLockOpenZAng;

	[Space(4f)]
	public MeshFilter GuardRopeL;

	public MeshFilter GuardRopeR;

	public Vector2 GuardProceduralRopeUV;

	public Transform[] GuardRopeSectionsLocators;

	public Transform GuardEndRopeLocatorL;

	public Transform GuardEndRopeLocatorR;

	public float GuardRopeStickToContourDistSq;

	[Space(4f)]
	public Transform[] ContourSectionLocators;

	[HideInInspector]
	public float[] ContourSegmentsLengths;

	[Space(2f)]
	public Transform TopContourSectionLocator;

	public Transform RearContourLimitLocator;

	[Space(2f)]
	public Transform CraneReelLipSectionLocator;

	public Transform CraneReelSectionLocator;

	[Space(2f)]
	public Transform[] CatchReelSectionLocators;

	private State crtState;

	private ItemPhase crtItemPhase;

	private SkyHookItem crtItem;

	private CraneState craneState;

	private float scanRange;

	private float scanExtent;

	private float distMin;

	private float distMax;

	private AnimationState armsAnimState;

	private float timePlayingArmsAnim;

	private AnimationState guardsAnimState;

	private float timePlayingGuardsAnim;

	private float storeLongitude;

	private float storeLatitude;

	private GameObject guardTriggerL;

	private GameObject guardTriggerR;

	private int guardRopeNumSections;

	private Vector3[] guardRopeLContourPos;

	private bool guardTriggersChecked;

	private bool areGuardRopesProcedural;

	private bool waitingForUIUpdateBeforeClear;

	public const float CatchSpeedLimitMS = 139f;

	private const float CraneAngularSpeed = 35f;

	private const float CraneLinearSpeed = 0.9f;

	private static int ScanSessionNumber;

	public const int NumSpecialContourLocators = 2;

	private const int NumVertsPerSection = 5;

	private static Vector3[] VertsNormsSection;

	private const float RadiusRope = 0.02f;

	public float ScanRangeKM { get; private set; }

	public float IntersXExtent { get; private set; }

	public float IntersYExtent { get; private set; }

	public BoxCollider IntersTrigger { get; private set; }

	public Vector3 IntersTriggerPos => default(Vector3);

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

	public bool IsDamaged => false;

	public bool IsCraneDamaged => false;

	public State CrtState => default(State);

	public ItemPhase CrtItemPhase => default(ItemPhase);

	public SkyHookItem CrtItem => null;

	public float DistToCrtItem => 0f;

	public bool TooFastToCatch => false;

	public bool IsGearUnretracted => false;

	public Vector3 InheritVelocityOnDrop => default(Vector3);

	public int LayerForNear => 0;

	public bool IsCraneHandlingItem => false;

	public int IdxContourFlatLocator { get; private set; }

	public float TimeReelContourRopeInv { get; private set; }

	private float TimeNow => 0f;

	private void Awake()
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

	private void UpdateArmsAndItem()
	{
	}

	private void UpdateCrane()
	{
	}

	private void LateUpdate()
	{
	}

	private void UpdateGuards()
	{
	}

	public int DeployRetract()
	{
		return 0;
	}

	public int ScanForNextItem()
	{
		return 0;
	}

	private bool EngageWithNewItem(SkyHookItem skyHookItem)
	{
		return false;
	}

	private void DisengageFromCrtItem(bool waitForUIUpdate = false)
	{
	}

	private void ClearCrtItem(bool waitForUIUpdate = false)
	{
	}

	private void PrepareReelCrtItem()
	{
	}

	private void PrepareSettleCrtItem()
	{
	}

	private void PrepareStoreCrtItem()
	{
	}

	private void DropCrtItem()
	{
	}

	public void ReceiveCaughtItem(SkyHookItem skyHookItem)
	{
	}

	public void ReceiveItemPhaseChange()
	{
	}

	private void ReadyTheCrane()
	{
	}

	private bool RotateXCraneElement(Transform craneElem, float targetXAng, float angDelta)
	{
		return false;
	}

	private bool RotateXCraneElementNoGimbalLock(Transform craneElem, float targetXAng, float angDelta)
	{
		return false;
	}

	private bool RotateZCraneElement(Transform craneElem, float targetZAng, float angDelta)
	{
		return false;
	}

	private bool MoveXCraneElement(Transform craneElem, float targetX, float delta)
	{
		return false;
	}

	private bool MoveZCraneElement(Transform craneElem, float targetZ, float delta)
	{
		return false;
	}

	private bool MoveCatchingRod(float targetZ, float delta)
	{
		return false;
	}

	private bool RetrieveIntersectorTrigger()
	{
		return false;
	}

	private void EnableDisableIntersectorTrigger()
	{
	}

	private void RetrieveGuardTriggers()
	{
	}

	private void EnableDisableGuardTriggers()
	{
	}

	public bool IntersPointInside(Vector3 posPoint)
	{
		return false;
	}

	public Vector3 IntersConstrain(Vector3 pos, ref bool apex)
	{
		return default(Vector3);
	}

	public void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
