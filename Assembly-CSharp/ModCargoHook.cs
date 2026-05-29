using UnityEngine;

public class ModCargoHook : ModTraining
{
	private CargoHook cargoHook;

	private CargoItem cargoItem;

	private Rigidbody cargoItemRigid;

	private float maxGLoad;

	private float reachedGLoad;

	private Vector3 prevVelocity;

	private float timerSettle;

	private CheckpointTrigger liftCp;

	private CheckpointLanding deliverCp;

	private const float TimeSettle = 2f;

	public override void PrepareBeforeMission(Mission mission, Mission.MsObj mo)
	{
	}

	private void Update()
	{
	}

	private float ComputeCargoGLoad(float dt)
	{
		return 0f;
	}
}
