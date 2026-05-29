using UnityEngine;

public class MovableBaseTrafficItem : SimpleLODTrafficItem
{
	[Space(5f)]
	public PhysTypeSystem PhysType;

	public PhysSystem PhysSystem;

	public bool Military;

	public MarkersDisplay.Relation Relation;

	private float timeVisibleOnMap;

	public override PhysSystem PhysSys => null;

	public override PhysTypeSystem PhysTypeSys => default(PhysTypeSystem);

	public override bool IsMechanical => false;

	public override bool IsCrtControllable => false;

	public override bool IsBodyDestroyed => false;

	public override bool IsMostlyDestroyed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool IsFullyDestroyed => false;

	public override float ForwardSpeed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public override float Velo
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float Heading => 0f;

	public override bool IsMilitary => false;

	public override MarkersDisplay.Relation RelationType => default(MarkersDisplay.Relation);

	public override bool IsEnemy => false;

	public override float TimeVisibleOnMap => 0f;

	public override bool IsAlwaysVisibleOnMap => false;

	public override bool IsNowFullyVisibleOnMap => false;

	public override bool IsAllowedToChangeTimeVisibleOnMap => false;

	public float RadiusSphereSqForVisibleOnMap { get; private set; }

	public float MediumFarDistSqLOD { get; private set; }

	public override void ExplicitInit()
	{
	}

	public void SetTimeVisibleOnMap(float timeRemainVisible)
	{
	}

	public void SetTimeVisibleOnMapNoCheck(float timeRemainVisible)
	{
	}

	public override void ComputePos()
	{
	}

	protected override void OnActiveLODChanged(int prevActiveLODIdx)
	{
	}

	private void RefreshPhysSystemActiveLOD()
	{
	}
}
