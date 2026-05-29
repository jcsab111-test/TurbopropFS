using UnityEngine;

public class CheckpointFree : CheckpointFlag
{
	public float MinLocalSpaceY;

	public float MinWorldSpaceY => 0f;

	public override Collected CheckCollected(PhysSystem[] physSystems, int layerMask = 0)
	{
		return default(Collected);
	}

	public override void ChangeVisibility(bool trySetVisible)
	{
	}

	public static CheckpointFree Create(int id, Vector3 position, Quaternion rotation, Checkpoint prevCheckpoint, Mission mission, float scale, MissionsManager manager = null)
	{
		return null;
	}
}
