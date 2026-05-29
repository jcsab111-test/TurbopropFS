using UnityEngine;

[RequireComponent(typeof(VehiclePhysics))]
public class VehicleAIInput : BaseAIInput
{
	[Space(5f)]
	public bool DebugShowChasePoint;

	private VehiclePhysics vehiclePhys;

	private Transform debugChasePoint;

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void FixedUpdate()
	{
	}

	private void ComputeSteerParams(Vector3 posTarget, Vector3 planarFwd, out float directionSteer, out float magnitudeSteer, out float directionAngle)
	{
		directionSteer = default(float);
		magnitudeSteer = default(float);
		directionAngle = default(float);
	}

	private void ComputeThrottleBrakes(float speedAbs, float deceleration, float velAlignmentFactor, float directionAngle, out float throttle, out float brakes)
	{
		throttle = default(float);
		brakes = default(float);
	}

	private void DebugUpdate(Vector3 posTarget)
	{
	}
}
