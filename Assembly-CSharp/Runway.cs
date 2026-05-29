using System;
using UnityEngine;

public class Runway : MonoBehaviour
{
	public enum ApproachType
	{
		EntryLim = 0,
		Entry = 1,
		StartFF = 2
	}

	[Serializable]
	public sealed class Approach
	{
		public ApproachType TypeApproach;

		public PathSegment Segment;

		public float RelativeLocation;

		public float Parameter;

		public Vector3 Location => default(Vector3);

		public Vector3 Direction => default(Vector3);

		public Vector3 Eulers => default(Vector3);

		public int RunwayDir(Runway runway)
		{
			return 0;
		}

		public bool IsValidApproachFor(Vector3 posAircraft, Vector3 dirAircraft)
		{
			return false;
		}
	}

	public string MainName;

	public string BackName;

	public Path MainDir;

	public Path BackDir;

	[Space(5f)]
	public Path TaxiwayToMain;

	public Path TaxiwayToBack;

	[Space(3f)]
	public Path TaxiwayFromMain;

	public Path TaxiwayFromBack;

	[Space(5f)]
	public Approach[] Approaches;

	[Space(5f)]
	public float Length;

	public float HalfWidth;

	public float LightYOffset;

	public const float CloseApproachAddedAltitude = 0.5f;

	public const float DistToTouchDownLoc = 310f;

	private const float SizeLightsEdge = 1.5f;

	private const float SizeLightsCenter = 1.4f;

	private const float SizeLightsEnds = 1f;

	private const float SpacingLightsEdge = 60f;

	private const float SpacingLightsCenter = 30f;

	private const float SpacingLightsEnds = 3f;

	private const int NumLightsEnds = 4;

	private static readonly Color ColorLightsEdges;

	private static readonly Color ColorLightsCenter;

	private static readonly Color ColorLightsEnds;

	public Airport Airport { get; private set; }

	public int IdxRunwayInAirport => 0;

	public int NumTotalLights => 0;

	public int NumDivEdgeLights => 0;

	public int NumDivCenterLights => 0;

	public void OneTimeInit(Airport airport)
	{
	}

	public string GetRunwayHeadingCode(int mainDir0)
	{
		return null;
	}

	public int GetTakeoffPos(bool mainDir, out Vector3 pos, out Vector3 eulers, float offsetAlongRunway = 0f)
	{
		pos = default(Vector3);
		eulers = default(Vector3);
		return 0;
	}

	public int GetCloseApproachPos(bool mainDir, out Vector3 pos, out Vector3 eulers, bool planar)
	{
		pos = default(Vector3);
		eulers = default(Vector3);
		return 0;
	}

	public int GetBestApproachPos(bool mainDir, out Vector3 pos, out Vector3 eulers, bool planar, float padding = 500f)
	{
		pos = default(Vector3);
		eulers = default(Vector3);
		return 0;
	}

	public int GetSameFarApproachPos(bool mainDir, out Vector3 pos, out Vector3 eulers, bool planar, float padding = 500f)
	{
		pos = default(Vector3);
		eulers = default(Vector3);
		return 0;
	}

	public int GetFarthestApproachPos(bool mainDir, out Vector3 pos, out Vector3 eulers, bool planar, float padding = 500f)
	{
		pos = default(Vector3);
		eulers = default(Vector3);
		return 0;
	}

	public Approach GetApproach(bool mainDir, bool priorityLim = false)
	{
		return null;
	}

	public int GetApproachIndex(bool mainDir, bool priorityLim = false)
	{
		return 0;
	}

	public PathSegment GetFarthestApproachSegment(bool mainDir)
	{
		return null;
	}

	public PathSegment GetFarthestApproachSegment(bool mainDir, ref float dist)
	{
		return null;
	}

	public PathSegment GetGlideSlopeSegment(bool mainDir)
	{
		return null;
	}

	public PathSegment GetEndOfRunway(bool mainDir)
	{
		return null;
	}

	public void TurnLightsOn(WorldContainer world)
	{
	}

	public int IsAircraftOnOrApproaching(AircraftPhysics aircraft, float distLimApproach = 5000f, float deviationLim = 200f)
	{
		return 0;
	}

	public float DeviationFromCenterline(Vector3 pos)
	{
		return 0f;
	}
}
