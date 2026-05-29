using UnityEngine;

public abstract class FuelSupplier : ExplicitInitBehaviour
{
	[Space(5f)]
	public FuelSystem FuelSystem;

	[Space(5f)]
	public float TransferRate;

	protected FuelSystem.RefuelState refuelStatus;

	public float CrtFuelQtyCanTransfer => 0f;

	public bool IsOccupied => false;

	public bool IsStoppingFuelTransfer => false;

	public bool HasEnoughFuel => false;

	public bool IsSlowEnoughForFuelOperation => false;

	public virtual bool IsAbleToTransferFuel => false;

	public virtual Vector3 Position => default(Vector3);

	public FuelSystem.RefuelState RefuelStatus => default(FuelSystem.RefuelState);

	public override void ExplicitInit()
	{
	}

	private void Update()
	{
	}

	public abstract void ExecuteFuelTransfer();

	public abstract void StopFuelTransfer(bool immediate = false);

	public abstract void PrepTransferFuelToNearest();

	public virtual bool PrepTransferFuelTo(FuelSystem fuelReceiver)
	{
		return false;
	}

	protected int UpdateFuelFlowTransfer(float dt, FuelSystem fuelReceiver, float receiverFuelRate)
	{
		return 0;
	}

	public virtual bool IsCloseEnough(float distSq)
	{
		return false;
	}
}
