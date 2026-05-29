using UnityEngine;

public sealed class VehicleTanker : FuelStation
{
	public float AngleDrumUp;

	public float AngleDrumLeft;

	public float AngleDrumRight;

	private float angleDrum;

	private Vector3 initialAnglesDrum;

	public override bool IsAbleToTransferFuel => false;

	public override bool DeployHoseAnim => false;

	public override void ExplicitInit()
	{
	}

	protected override bool ChooseHoseDirections()
	{
		return false;
	}

	public override void AnimateDeployHose(float f)
	{
	}
}
