using UnityEngine;

public sealed class MapItemTrafficItem : MapItem
{
	public MovableBaseTrafficItem MovableTrafficItem;

	public MapItemTrafficItem(MovableBaseTrafficItem mbti, GameObject prefab, Transform parent)
		: base(null, null, null)
	{
	}

	public override bool UpdatePos(float scaleFactor, float zoomFactorInv, Vector3 worldOrigin)
	{
		return false;
	}

	public override bool UpdatePosRelative(Vector3 refPos, Vector3 refFlatFwd, Vector3 refFlatRight, float refHeading, float scaleFactor, float offsetY)
	{
		return false;
	}

	private void UpdateVisibility()
	{
	}

	public static void Refresh(ArrayR<MapItem> items, Mission mission, int prevLastSpawnRefreshIdx, GameObject[] prefabs, Transform parent, ProcessMapItemMode processMode)
	{
	}

	public static MapItemTrafficItem AddTrafficMapItem(MovableBaseTrafficItem mbti, ArrayR<MapItem> items, GameObject[] prefabs, Transform parent, ProcessMapItemMode processMode)
	{
		return null;
	}
}
