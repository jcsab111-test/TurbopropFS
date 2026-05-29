using UnityEngine;

public class AirborneRadar : Radar
{
	[Space(5f)]
	public Damageable.DamageType[] DamageTypes;

	private AircraftPhysics aircraft;

	protected override void Start()
	{
	}

	protected override void Update()
	{
	}
}
