using UnityEngine;

public class FuelStation : FuelSupplier
{
	[Space(5f)]
	public float MaxRangeTransfer;

	public Transform HoseDrum;

	public GameObject HoseFromDrum;

	public Transform FuelNozzle;

	public float DistHoseAround;

	protected FuelSystem fuelReceiver;

	protected float transferStep;

	public const float CurvedHoseLength = 0.25f;

	protected const float AnimationDurationInv = 0.5f;

	protected const float MinHoseLengthSq = 4f;

	public float MaxRangeSq { get; protected set; }

	public override Vector3 Position => default(Vector3);

	public virtual bool DeployHoseAnim => false;

	public Vector3 NormalHoseFrom { get; protected set; }

	public Vector3 NormalHoseTo { get; protected set; }

	public float LengthHoseFrom { get; protected set; }

	public float LengthHoseTo { get; protected set; }

	public override void ExplicitInit()
	{
	}

	private void OnDestroy()
	{
	}

	public override void ExecuteFuelTransfer()
	{
	}

	public override void StopFuelTransfer(bool immediate = false)
	{
	}

	private void ChangeRefuelStatus(FuelSystem.RefuelState rs)
	{
	}

	protected void PrepareBeforeFuelTransfer()
	{
	}

	protected void CleanupAfterFuelTransfer()
	{
	}

	protected void FinishTransfer()
	{
	}

	public override void PrepTransferFuelToNearest()
	{
	}

	public override bool PrepTransferFuelTo(FuelSystem fuelReceiver)
	{
		return false;
	}

	protected virtual bool ChooseHoseDirections()
	{
		return false;
	}

	public override bool IsCloseEnough(float distSq)
	{
		return false;
	}

	public virtual void AnimateDeployHose(float f)
	{
	}
}
