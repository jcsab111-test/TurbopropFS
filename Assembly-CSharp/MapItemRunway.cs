using UnityEngine;

public sealed class MapItemRunway : MapItem
{
	public Runway Runway;

	public MapItemRunway(Runway runway, GameObject prefab, Transform parent, float scaleFactor)
		: base(null, null, null)
	{
	}

	public override bool UpdatePosRelative(Vector3 refPos, Vector3 refFlatFwd, Vector3 refFlatRight, float refHeading, float scaleFactor, float offsetY)
	{
		return false;
	}

	private void SetRunwayMarkerLength(float scaleFactor)
	{
	}
}
