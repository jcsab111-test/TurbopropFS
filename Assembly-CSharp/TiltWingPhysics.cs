using UnityEngine;

public sealed class TiltWingPhysics : VTOLPhysics
{
	[Space(15f)]
	public float MaxThrustAccFull;

	[Space(5f)]
	public Transform[] WingAxles;

	public float WingsTiltedDragFactor;

	[Space(5f)]
	public float BladesMaxExtension;

	public float BladesMaxExtTiltForward;

	public float BladesExtSpeed;

	public float BladesMaxExtFromTiltAng;

	public float BladesMaxExtUntilSpeed;

	public float BladesFullyRetractAtSpeed;

	public Transform[] BladesPositiveExt;

	public Transform[] BladesNegativeExt;

	[Space(5f)]
	public float BladesAngleAtMaxExt;

	public float RPMCoefAtMaxBladesExt;

	private float ratioThrustAcc;

	private float ratioFwdToMaxExt;

	private float crtBladesExt;

	private float targetBladesExt;

	private float bladesMaxExtInv;

	private float wingsActualAoA;

	public float NormalizedCrtBladesExt { get; private set; }

	public override void ExplicitInit()
	{
	}

	public override void SetInitialVTOLElements(float normalizedState)
	{
	}

	protected override void CalculateGeneralValues(float dt)
	{
	}

	protected override bool ChangeThrustAngle(float dt)
	{
		return false;
	}

	protected override void ComputeThrustLerpFactors()
	{
	}

	private void CalculateBladesExt(float dt)
	{
	}

	protected override void CalculateAngleOfAttackAndDeflection()
	{
	}

	protected override void CalculateDrag(float suplimentaryDragFactor = 0f)
	{
	}

	protected override float CalculateLiftFactor()
	{
		return 0f;
	}

	protected override float GetAdjustedThrustAcc()
	{
		return 0f;
	}

	protected override void UpdateControlSurfaces(float dt)
	{
	}

	protected override float GetBladeAngle()
	{
		return 0f;
	}

	protected override float GetInterlinkedRPMCoef()
	{
		return 0f;
	}

	public override bool ToggleReverserState(bool canIssueWarning = false)
	{
		return false;
	}
}
