using UnityEngine;

public class SimpleLODTrafficItem : BaseLODTrafficItem
{
	[Space(4f)]
	public GameObject LODHighSharedItems;

	[Space(4f)]
	public Transform ParentLODs;

	public float DespawnDistSq;

	public string NamePrefabsLOD;

	[Space(5f)]
	public MatIllumOcc MatIllumOcclusion;

	protected bool someLODsSpawned;

	public override void ExplicitInit()
	{
	}

	public override void ForceFirstLevelOfDetailAndDisable()
	{
	}

	protected override void SwitchActiveLOD(int newActiveLODIdx, float distSq)
	{
	}

	protected override void OnActiveLODChanged(int prevActiveLODIdx)
	{
	}

	protected void RefreshMatIllumShadow()
	{
	}
}
