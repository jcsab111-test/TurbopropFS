using UnityEngine;

public struct ChasePointCollision
{
	public Vector3 PosOnSegment;

	public Vector3 DirSegment;

	public float DistFromAgent;

	public bool HasCollided => false;
}
