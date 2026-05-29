using UnityEngine;

public sealed class MapItemPathPoint : MapItem
{
	public PathPoint PathPoint;

	public MapItemPathPoint(PathPoint pathPoint, GameObject prefab, Transform parent)
		: base(null, null, null)
	{
	}

	public override bool UpdatePos(float scaleFactor, float zoomFactorInv, Vector3 worldOrigin)
	{
		return false;
	}
}
