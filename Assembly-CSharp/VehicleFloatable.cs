using UnityEngine;

public class VehicleFloatable : MechanicalFloatable
{
	[Space(5f)]
	public float DepthStopEngine;

	protected VehiclePhysics vehicle;

	protected override void Awake()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected virtual void InWaterFixedUpdate()
	{
	}
}
