using UnityEngine;

public class MapItem
{
	public Transform TargetTrans;

	public Transform MarkerTrans;

	public UISprite Marker;

	public bool IsDestroyed => false;

	public static MapItem Create(MonoBehaviour target, GameObject prefab, Transform parent, float param = 0.5f)
	{
		return null;
	}

	public MapItem(MonoBehaviour target, GameObject prefab, Transform parent)
	{
	}

	public void DestroyMarker()
	{
	}

	public void SetPosOnly(Vector3 posWS, float scaleFactor, Vector3 worldOrigin)
	{
	}

	public virtual bool UpdatePos(float scaleFactor, float zoomFactorInv, Vector3 worldOrigin)
	{
		return false;
	}

	public virtual bool UpdatePosRelative(Vector3 refPos, Vector3 refFlatFwd, Vector3 refFlatRight, float refHeading, float scaleFactor, float offsetY)
	{
		return false;
	}
}
