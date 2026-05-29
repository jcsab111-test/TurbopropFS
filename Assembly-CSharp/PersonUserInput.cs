using UnityEngine;

[RequireComponent(typeof(PersonPhysics))]
public class PersonUserInput : Controllable
{
	public enum SubState
	{
		Move = 0,
		PrepMove = 1,
		Parachute = 2,
		Seated = 3,
		Attached = 4
	}

	[Space(5f)]
	public LayerMask CamHeightLimitMask;

	[Space(5f)]
	public Parachute Parachute;

	private PersonPhysics personPhys;

	private SubState subState;

	private PhysSystem physSystemSeatedIn;

	private float devLateralSpecView;

	private float devForwardSpecView;

	private PhysAttachement crtAttachement;

	private float move;

	private float strafe;

	private float turn;

	private float tilt;

	private float idleTilt;

	private bool jump;

	private Vector4 rawValues;

	private CamViews camViews;

	private Transform camPivot;

	private GameObject tempCamPivotParent;

	private Vector3 defaultCamPivotLocalPos;

	private Quaternion defaultCamPivotLocalRot;

	private Useful.AveragerVector3 camRightPara;

	private int camLimitMask;

	public override ControlStatus State
	{
		get
		{
			return default(ControlStatus);
		}
		set
		{
		}
	}

	public bool InSeatedMode => false;

	public bool InAttachedMode => false;

	public bool InParachuteMode => false;

	public PersonPhysics PersonPhys => null;

	public PhysSystem SeatedInPhysSystem => null;

	public PhysAttachement Attachement => null;

	public Transform CamPivotTransform => null;

	public override Useful.EventReceivers[] WarningEventReceivers => null;

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public bool ToggleSeated(FollowCams cams = null, PhysSystem physSystem = null, Transform newCamPivotParent = null, int devLateralmm = 0, int devForwardmm = 0, int nearViewMode = 0)
	{
		return false;
	}

	public void LeaveSeat(bool checkIfSeated)
	{
	}

	public void Attach(PhysAttachement attachement)
	{
	}

	private void Detach()
	{
	}

	public void AttachSimple(float camPivotDevForward = 0f)
	{
	}

	public void DetachSimple()
	{
	}

	private void ResetToSubState(SubState newSubState, bool setDefaultCamPivotLoc = false)
	{
	}

	public override void DisableOnMissionEnded()
	{
	}

	protected override void Update()
	{
	}

	private void FixedUpdate()
	{
	}

	private void LimitCamPos(float dt)
	{
	}

	private void ReceiveMoveInput(Vector2 data)
	{
	}

	private void ReceiveRotateInput(Vector2 data)
	{
	}

	private void ReceiveJumpInput()
	{
	}

	private void ReceiveParaInput()
	{
	}
}
