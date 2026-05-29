using UnityEngine;

public class CheckpointDamage : CheckpointNormal
{
	[Space(5f)]
	public Damageable.DamageType DamageType;

	[TextArea(1, 3)]
	public string DamageMessage;

	public GameObject WarningIcon;

	private const float MessageTime = 40f;

	private const float WarningIconDefaultY = 5.3f;

	private const float WarningIconDefaultScale = 0.7f;

	public override bool IsSilent => false;

	public override Collected CheckCollected(PhysSystem[] physSystems, int layerMask)
	{
		return default(Collected);
	}

	public override void ChangeVisibility(bool trySetVisible)
	{
	}

	public override float GetMessageText(bool after, out string title, out string msg)
	{
		title = null;
		msg = null;
		return 0f;
	}

	public new static CheckpointDamage Create(int id, Vector3 position, Quaternion rotation, Checkpoint prevCheckpoint, Mission mission, float scale, MissionsManager manager = null)
	{
		return null;
	}

	public override void SetScale(float scale, bool atRuntime = false)
	{
	}
}
