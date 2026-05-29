using UnityEngine;

public class PersonPhysics : PhysSystem
{
	public float MoveFwdSpeed;

	public float MoveBackSpeed;

	public float StrafeSpeed;

	public float TurnSpeed;

	public float TerminalVelocity;

	public bool TurnByAngle;

	[Space(5f)]
	public float BringDownMaxAcc;

	public float BringDownMaxHeight;

	public float JumpHeight;

	[Space(5f)]
	public LayerMask CheckMask;

	[Space(5f)]
	public Collider BottomCollider;

	public PhysicMaterial SlipperyPhysMat;

	public PhysicMaterial GrippyPhysMat;

	private float turnSpeedRad;

	private float prevTurnInput;

	private float originalDrag;

	private float jumpSpeedForce;

	private float jumpAirTime;

	private float jumpedInAirTimer;

	private ProxyColliders proxyParent;

	private Vector3 posOnProxyLocal;

	private Vector3 forwardProxyLocal;

	private Vector3 rightProxyLocal;

	private Vector3 lookVectorProxyLocal;

	private Vector3 addedVelocity;

	private bool isGrippySet;

	private BoxCollider nearbyLadder;

	public const float MaxTurnAngle = 170f;

	public const float HumanRadius = 0.2f;

	public const float HumanMinHeight = 1.3f;

	public static Vector3 HumanDimens;

	public override PhysTypeSystem PhysType => default(PhysTypeSystem);

	public override ProxyColliders IsOnProxyCollider => null;

	public override float ForwardSpeed => 0f;

	public override float Velo => 0f;

	public override Vector3 Dimensions => default(Vector3);

	public Vector3 VelocityAfterResume { get; set; }

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	public void PrepMove()
	{
	}

	public bool Move(float dt, float moveInput, float strafeInput, float turnInput, bool jumpInput)
	{
		return false;
	}

	private void TryClimbLadder(Vector3 forward, ref Vector3 targetVelocity)
	{
	}

	public override void MoveTransformToPosOnProxy(Transform transToMove, bool useLinkedInsteadOfProxy = false)
	{
	}

	public void MaintainKinematic()
	{
	}

	private void MaintainPosOnCamMoved(FollowCams followCams)
	{
	}

	public void ResetPos(Vector3 location)
	{
	}

	public void ResetPos(Transform location)
	{
	}

	public void ResetPosInside(PhysSystem otherPhysSystem, bool useDefaultPersonPivot = true, bool movePersonTransform = false)
	{
	}

	private void ResetPosOnProxy(Vector3 location, bool locInWorldSpace = false, bool movePersonTransform = false)
	{
	}

	public void ResetPosOnProxy(ProxyColliders otherProxy, Vector3 location, bool locInWorldSpace = false, bool faceProxyFwd = true, bool movePersonTransform = false)
	{
	}

	public void ResetOutOfProxy()
	{
	}

	public void ManualSetProxyAndPosOnIt(ProxyColliders proxy, Vector3 localPos, Vector3 forwardWS, Vector3 rightWS)
	{
	}

	public void ManualSetProxyAndPosOnItLocals(ProxyColliders proxy, Vector3 localPos, Vector3 localForward, Vector3 localRight)
	{
	}

	private void IntersectProxyColliders(Vector3 up, bool refreshLookVector = true)
	{
	}

	public void SetSlipperyPhysMat(bool setStationary)
	{
	}

	private void OnTriggerEnter(Collider collider)
	{
	}

	private void OnTriggerExit(Collider collider)
	{
	}
}
