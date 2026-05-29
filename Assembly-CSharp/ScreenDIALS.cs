using UnityEngine;

public class ScreenDIALS : ScreenCockpit
{
	[Space(5f)]
	public UILabel SpeedNumLabel;

	public Transform SpeedNeedle;

	public UILabel SpeedUnitLabel;

	[Space(5f)]
	public UILabel RPMNumLabel;

	public Transform RPMNeedle;

	[Space(5f)]
	public UILabel FuelNumLabel;

	public Transform FuelNeedle;

	[Space(5f)]
	public float NeedleMinAngle;

	public float NeedleMaxAngle;

	private VehiclePhysics vehicle;

	private FuelSystem fuelSystem;

	private float rpmFullValInv;

	private float speedFullValInv;

	public override void ExplicitInit(PhysSystem physSystem)
	{
	}

	private void Update()
	{
	}
}
