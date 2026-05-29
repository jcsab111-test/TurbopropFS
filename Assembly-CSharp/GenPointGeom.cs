using UnityEngine;

public sealed class GenPointGeom
{
	public Vector3 P;

	public Vector3 V;

	public float HDistNext;

	public GenPointGeom(Vector3 pos, Vector3 dir, float dirTurn = 0f, bool dirNorm = true)
	{
	}

	public GenPointGeom GetRotatedPointGeom(float angle, float radius, Vector3 center)
	{
		return null;
	}

	public float ComputeDistToNext(GenPointGeom nextPG)
	{
		return 0f;
	}

	public void ModifyAltitude(float altitude, float slope = 0f)
	{
	}

	public float ScaleBack(GenPointGeom prevPG, float prevDot, Vector3 center)
	{
		return 0f;
	}

	public Vector3 GetSidePos(float deviation)
	{
		return default(Vector3);
	}

	public float DotWithSidePoint(Vector3 sidePoint)
	{
		return 0f;
	}

	public float CrossWithSidePoint(Vector3 sidePoint)
	{
		return 0f;
	}
}
