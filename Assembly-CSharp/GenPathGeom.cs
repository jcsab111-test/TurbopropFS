using UnityEngine;

public static class GenPathGeom
{
	public static ArrayR<GenPointGeom> Points;

	public const float MaxSlopeUp = 0.45f;

	public const float MaxSlopeDown = 0.55f;

	public const float SlopeChangeUp = 0.2f;

	public const float SlopeChangeDown = 0.25f;

	private static int NumDivs;

	private static float RotAngle;

	private static float MinDist;

	private static int NumPointsForStartSlope;

	private static bool ForFlight;

	private const int NumDivsFlight = 24;

	private const int NumDivsGround = 6;

	public const int MinDistFlight = 100;

	public const int MinDistGround = 2;

	private static int NumPointsForStartSlopeFlight;

	private static int NumPointsForStartSlopeGround;

	public static void SetConstantsForFlightOrGround(bool flight)
	{
	}

	public static float GetStandardLength(int arc0Min1Ends2, float radius)
	{
		return 0f;
	}

	public static float GetMaxSlope(float slopeCoef, float slopeSign)
	{
		return 0f;
	}

	public static float GetSlopeChange(float slopeCoef, float slopeSign)
	{
		return 0f;
	}

	public static ArrayR<GenPointGeom> CreateSpiralPath(Vector3 startPos, Vector3 startDir, float endAltitude, float side, float radius, float distPrep, float slopeCoef)
	{
		return null;
	}

	public static ArrayR<GenPointGeom> CreateTurnPath(Vector3 startPos, Vector3 startDir, float endAltitude, Vector3 endDir, float radius, float distPrep, float distTotal, float slopeCoef)
	{
		return null;
	}

	public static ArrayR<GenPointGeom> CreateGoToPath(Vector3 startPos, Vector3 startDir, Vector3 endPos, Vector3 endDir, float radius, float distPrep, float slopeCoef, bool append = false)
	{
		return null;
	}

	private static void TurnFromTo(Vector3 fromCenter, float fromSide, Vector3 toCenter, float toSide, float radius)
	{
	}

	private static void TurnFromTo(Vector3 fromCenter, float fromSide, Vector3 toPos, float radius)
	{
	}

	private static void TurnToward(Vector3 fromCenter, float fromSide, Vector3 toPos, float radius)
	{
	}

	private static bool EnsureNotTooClose(GenPointGeom pgNew, float minDistPoints, bool canAdd = true)
	{
		return false;
	}

	private static void EnsureNotTooCloseAndSubdivide(GenPointGeom pgNew, float minDistPoints, float stdDistPoints, int minNumPointsSubdivide, float dirLength = -1f)
	{
	}

	private static void SmoothAt(int idx, float f = 0.45f)
	{
	}

	private static void ComputeDistances(int startIdx = 0)
	{
	}

	private static void ComputeAltitudes(Vector3 startDir, float endAltitude, float turnParam, float slopeCoef, int numPrepPoints, int startIdx = 0, bool canAddPoints = true, bool stopWhenAltitudeReached = false)
	{
	}

	public static float ComputeDistToFlat(Vector3 startDir, float radius, float slopeCoef)
	{
		return 0f;
	}

	public static ArrayR<GenPointGeom> CreateOrbitEx(Vector3 startPos, Vector3 startDir, Vector3 center, float radiusIn, float radiusOut, out int indexLoopBack)
	{
		indexLoopBack = default(int);
		return null;
	}
}
