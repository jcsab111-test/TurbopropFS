using UnityEngine;

public sealed class MapItemCheckpoint : MapItem
{
	public Checkpoint Checkpoint;

	public int SetVisible;

	public static int OperationRefreshRemCP;

	public static int OperationRefreshSetCP;

	public MapItemCheckpoint(Checkpoint checkpoint, GameObject prefab, Transform parent, float alpha = 0.5f)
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

	private bool UpdateVisibility()
	{
		return false;
	}

	public static void Refresh(ArrayR<MapItem> items, Mission mission, GameObject prefab = null, Transform parent = null, float alpha = 0.5f)
	{
	}
}
