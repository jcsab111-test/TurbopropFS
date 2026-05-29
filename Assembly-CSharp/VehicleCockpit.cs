using UnityEngine;

public class VehicleCockpit : Cockpit
{
	[Space(8f)]
	public Transform SteeringWheel;

	public float SteerMaxTurnAngle;

	public Useful.ElemName SteerAxis;

	[Space(8f)]
	public Transform ThrottlePedal;

	public Transform BrakesPedal;

	public float PedalsMaxPressedAng;

	public float PedalsMaxAngSpeed;

	[Space(5f)]
	public Transform GearShifterLever;

	public float GearShifterParkAngle;

	public float GearShifterAngInc;

	[Space(5f)]
	public Transform HandBrakeLever;

	public float HandBrakeOFFAngle;

	public float HandBrakeONAngle;

	[Space(5f)]
	public float LeversAngSpeed;

	[Space(5f)]
	public Transform RPMNeedle;

	public float RPMNeedleZeroAng;

	public float RPMNeedleFullAng;

	public float RPMFullVal;

	[Space(5f)]
	public Transform SpeedNeedle;

	public float SpeedNeedleZeroAng;

	public float SpeedNeedleFullAng;

	public float SpeedFullVal;

	[Space(5f)]
	public Transform FuelNeedle;

	public float FuelZeroAng;

	public float FuelFullAng;

	private VehiclePhysics vehicle;

	private float rpmFullValInv;

	private float speedFullValInv;

	public override void ExplicitInit()
	{
	}

	protected override void Update()
	{
	}
}
