using UnityEngine;

public class CheckpointTrigger : Checkpoint
{
	public enum TriggerType
	{
		None = 0,
		LandedAnywhere = 1,
		LandedWater = 2,
		TookOff = 6,
		BoardAircraft = 10,
		BoardVehicle = 11,
		LoadedAircraft = 20,
		LoadedVehicle = 21,
		UnloadedAircraft = 22,
		UnloadedVehicle = 23,
		External = 200,
		ExternalReached = 201,
		ExternalMissed = 202,
		MapMarker = 255
	}

	public TriggerType Trigger;

	[Space(5f)]
	public Useful.MajorComponents Target;

	public string Function;

	public override Collected IsCollected
	{
		get
		{
			return default(Collected);
		}
		set
		{
		}
	}

	public override float Scale => 0f;

	public override bool IsSilent => false;

	protected override void CalculateExtents()
	{
	}

	protected override void Update()
	{
	}

	public override bool IsUsableBy(PhysTypeSystem physSystemType)
	{
		return false;
	}

	public override Collected CheckCollected(PhysSystem[] physSystems, int layerMask)
	{
		return default(Collected);
	}

	public override void SetNextState(bool reset)
	{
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
}
