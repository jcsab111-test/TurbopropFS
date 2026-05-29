using UnityEngine;

public sealed class EasterEggTrafficItem : SimpleLODTrafficItem
{
	[Space(8f)]
	public float ShowInsideDistSq;

	public string NameInsidePrefab;

	public GameObject OtherInsideObj;

	private GameObject insideObj;

	public override void ExplicitInit()
	{
	}

	public override void RefreshLOD()
	{
	}

	protected override void OnActiveLODChanged(int prevActiveLODIdx)
	{
	}
}
