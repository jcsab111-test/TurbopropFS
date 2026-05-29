using UnityEngine;

public sealed class MapItemFixed : MapItem
{
	public MapItemFixed(MonoBehaviour target, GameObject prefab, Transform parent)
		: base(null, null, null)
	{
	}

	public override bool UpdatePos(float scaleFactor, float zoomFactorInv, Vector3 worldOrigin)
	{
		return false;
	}
}
