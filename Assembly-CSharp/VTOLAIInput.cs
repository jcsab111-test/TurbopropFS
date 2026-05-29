using UnityEngine;

public class VTOLAIInput : AircraftAIInput
{
	private enum PostponedOperation
	{
		None = 0,
		Parametric = 1,
		Accelerate = 2,
		Transition = 3
	}

	[Space(6f)]
	public float ToHoverAboveNormalizedThrustAngle;

	public float ToFlightNormalizedThrustAng1;

	public float ToFlightNormalizedThrustAng2;

	public float ToFlightNormalizedThrustAng3;

	public float ToFlightTransitionSpeed1;

	public float ToFlightTransitionSpeed2;

	public float ToFlightTransitionSpeed3;

	[Space(5f)]
	public float ThresholdHoverAltitude;

	public float ThresholdAdjustAltitude;

	public float BiasVerticalVelocity;

	public float VertLndgMaxDescentSpeed;

	public float VertLndgMaxLateralSpeed;

	public float ApproxDistTransition;

	public float MinimumGroundDist;

	public float InMotionGroundDist;

	private VTOLPhysics vtolPhys;

	private PostponedOperation postponedOp;

	private Runway postponedRunway;

	private Useful.DualDataInt postponedPrm;

	private Vector3 headingVector;

	public override bool Active
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool IsLanding => false;

	protected override Vector3 VeloNorm => default(Vector3);

	public override bool APSpeedActiveInUI => false;

	private bool IsInVTOLFlightMode => false;

	public bool IsInHoverFlightMode
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsInVerticalLanding => false;

	public override void ExplicitInit()
	{
	}

	public bool ToggleVerticalLanding()
	{
		return false;
	}

	private void OnStartVerticalLanding()
	{
	}

	public bool ToggleVerticalTakeoff(float normalizedThrustAng = 1f)
	{
		return false;
	}

	private void OnStartVerticalTakeOff()
	{
	}

	public void PrepTransitionFromVertical()
	{
	}

	protected override float DistPrepTransitPath(float signTurn, float endAltitudeWS)
	{
		return 0f;
	}

	public override void RefreshPathSpeed()
	{
	}

	public override void RefreshPathAltitude()
	{
	}

	public override void SetParametricPath(bool destroyTransitData = false)
	{
	}

	public override void SetCheckpointPath(Checkpoint cp)
	{
	}

	public override int SetCruiseToLandingPath(Runway runway, bool mainDir, bool allowSetWhileAlreadyLanding)
	{
		return 0;
	}

	public override bool SetNearestLandingPath()
	{
		return false;
	}

	protected override bool SetAutoReturnLanding(bool checkOnly = false)
	{
		return false;
	}

	public override void SetLoiterPath(bool newLoiterPoint)
	{
	}

	protected override void ExecutePathFollowing(float dt)
	{
	}

	protected override void ExecuteInertialMovement(float dt)
	{
	}

	private void ExecuteVTOLMovement(float dt)
	{
	}

	private void ExecutePostponedOperation()
	{
	}

	private void AdjustVTOLAltitude()
	{
	}

	private float AdjustVTOLHeading()
	{
		return 0f;
	}

	private void AdjustThrustAngle(float normalizedValue, bool checkHigher)
	{
	}

	private void SetAutoThrust(bool enable)
	{
	}

	private void SetAutoBrakes(bool enable)
	{
	}
}
