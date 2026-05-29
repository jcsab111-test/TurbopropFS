using UnityEngine;

public class AircraftFloatable : MechanicalFloatable
{
	[Space(5f)]
	public float MinSpeedBreakLandingGear;

	protected AircraftPhysics aircraft;

	protected override void Awake()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected override bool TryApplyDamage(Floater floater, bool damaged, float vSpeed, float hSpeed)
	{
		return false;
	}
}
