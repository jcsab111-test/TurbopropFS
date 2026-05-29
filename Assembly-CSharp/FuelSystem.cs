using UnityEngine;

public class FuelSystem : ExplicitInitBehaviour
{
	public enum RefuelState
	{
		None = 0,
		GndDestroyed = 1,
		AirDestroyed = 2,
		Destroyed = 5,
		GndPreparing = 10,
		GndTransferring = 11,
		GndDisconnected = 12,
		AirPreparing = 20,
		AirTransferring = 21,
		AirDisconnected = 22,
		AirFinishing = 23,
		Unknown = 127
	}

	[Space(5f)]
	public PhysSystem PhysSystem;

	[Space(5f)]
	public float Capacity;

	public float ConsRateIdle;

	public float ConsRateFull;

	public float ConsRateMaxAltCoef;

	public float RefuelRateOnGnd;

	[Space(5f)]
	public Transform Intake;

	public Transform FuelDoor;

	public float AngleOpenedFuelDoor;

	protected double crtQtyNormalized;

	protected double reserveFuelFiveMinutesNormalized;

	protected float invCapacity;

	protected float invConsRateFull;

	protected float latestModifiedFuelQty;

	protected Vector3 initialAnglesFuelDoor;

	protected float speedAt80PercentKMPS;

	protected float consRateAt80Percent;

	protected RefuelState refuelStatus;

	protected FuelSupplier fuelSupplier;

	public float CrtQuantityNormalized
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float CrtQuantity => 0f;

	public float CrtQuantityMinusFiveMinReserve => 0f;

	public float CrtConsRateNormalized { get; protected set; }

	public float AuxConsRateNormalized { get; set; }

	public bool HasTenMinReserveFuel => false;

	public bool IsAbleToReceiveFuel => false;

	public bool IsSlowEnoughForFuelOperation => false;

	public bool IsOccupied => false;

	public RefuelState RefuelStatus => default(RefuelState);

	public bool IsStoppingRefuel => false;

	public bool ExposeIntakeAnim => false;

	public override void ExplicitInit()
	{
	}

	protected virtual void Update()
	{
	}

	public float LerpConsumptionRate(float lerp)
	{
		return 0f;
	}

	public virtual void RequestRefuelFromNearest()
	{
	}

	public void PrepRefuelFrom(FuelSupplier fuelSupplier)
	{
	}

	public void ModifyFuelQuantity(float fuelFlow)
	{
	}

	public virtual void StopRefuel(bool immediate = false)
	{
	}

	public void ChangeRefuelStatus(RefuelState rs)
	{
	}

	public void AnimateExposeIntake(float f, bool midAir = false)
	{
	}

	public float GetEstimatedMovingTime()
	{
		return 0f;
	}

	public float GetEstimatedMovingRangeKM(float movingTime)
	{
		return 0f;
	}
}
