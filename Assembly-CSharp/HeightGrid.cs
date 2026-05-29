using UnityEngine;

public class HeightGrid : MonoBehaviour
{
	public LayerMask Layers;

	private int layersMask;

	private void Awake()
	{
	}

	public bool GetTriangles(Vector3 pos, Vector3 dir, float dist, float radius, float yOffset, float yMin, ArrayR<Vector3> vertices, ArrayR<int> indices)
	{
		return false;
	}
}
