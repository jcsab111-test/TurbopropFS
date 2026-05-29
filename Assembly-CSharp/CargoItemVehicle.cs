using UnityEngine;

public class CargoItemVehicle : CargoItem
{
	[Space(5f)]
	public BaseVehPhysics Vehicle;

	[Space(5f)]
	public Parachute Parachute;

	public override Rigidbody OwnRigid => null;

	public override bool IsFullyDestroyed => false;

	protected void FixedUpdate()
	{
	}

	public override void StartDropOut(float delay)
	{
	}

	public override bool UpdateDropOut(float dt, Vector3 dirNormal)
	{
		return false;
	}

	public override bool NotifiedCargoBayMostlyDestroyed(CargoBay cargoBay)
	{
		return false;
	}
}
