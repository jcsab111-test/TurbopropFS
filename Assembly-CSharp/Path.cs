using System.Collections.Generic;
using UnityEngine;

public class Path : MonoBehaviour
{
	public enum AgentType
	{
		Any = 0,
		Aircraft = 20,
		Vehicle = 40,
		Vessel = 60,
		Person = 80,
		Cam = 100
	}

	public int PathId;

	[Space(10f)]
	public PathPoint FirstPoint;

	public int NumPoints;

	public int NextPointId;

	public int NextSegmentId;

	[Space(6f)]
	public PathsManager Manager;

	[HideInInspector]
	public int CurrentOperationMarker;

	[Space(8f)]
	public bool VisibleInTheEditor;

	private ArrayR<PathPoint> points;

	private LinkedList<PathSegment> segments;

	public static bool ExtendingPath;

	public ArrayR<PathPoint> Points => null;

	public LinkedList<PathSegment> Segments => null;

	public PathSegment FirstSegment => null;

	public PathSegment LastSegment => null;

	public bool IsMissionOrCargoPath => false;

	public bool IsTransitPath => false;

	private void Awake()
	{
	}

	public PathSegment GetSegment(int segmentId)
	{
		return null;
	}

	public SegProj GetPositionAlongPath(PathSegment segment, float relLocation, ref float moveDistance, AgentType agentType = AgentType.Any)
	{
		return null;
	}

	public SegProj FindClosestSegmentProjection(Vector3 point, AgentType agentType = AgentType.Any, bool atStart = false)
	{
		return null;
	}

	public SegProj FindClosestSegmentProjection(Vector3 point, Vector3 forward, float lateralLimitSq, float dotProdMin, AgentType agentType = AgentType.Any, bool atStart = false)
	{
		return null;
	}

	public static SegProj FindClosestSegmentProjection(Vector3 point, IEnumerable<PathSegment> segments, AgentType agentType = AgentType.Any, bool atStart = false)
	{
		return null;
	}

	public static SegProj FindClosestSegmentProjection(Vector3 point, Vector3 forward, float lateralLimitSq, float dotProdMin, IEnumerable<PathSegment> segments, AgentType agentType = AgentType.Any, bool atStart = false)
	{
		return null;
	}

	public static SegProj FindClosestSegmentProjection(Vector3 point, PathSegment initialSeg, float lateralDim, SegProj.SearchDir searchDir)
	{
		return null;
	}

	public SegProj FindClosestSegmentPlanarInters(Vector3 point, Vector3 dirNormPlanar, AgentType agentType = AgentType.Any, bool atStart = false)
	{
		return null;
	}

	public static SegProj FindClosestSegmentPlanarInters(Vector3 point, Vector3 dirNormPlanar, IEnumerable<PathSegment> segments, AgentType agentType = AgentType.Any, bool atStart = false)
	{
		return null;
	}

	public float CalculateTotalLength()
	{
		return 0f;
	}

	public PathPoint AddPoint(Vector3 pos, Vector3 fwd, PathPoint linkToPrevPoint = null, bool curvedSegment = false)
	{
		return null;
	}

	public PathPoint AddPoint(Vector3 pos, Vector3 fwd, PathPoint linkToPrevPoint, float endsLength)
	{
		return null;
	}

	public PathSegment AddSegment(PathSegment appendAfterSegment, Vector3 pos, Vector3 dir, bool copyPrms = true)
	{
		return null;
	}

	public PathSegment AddSegment(PathSegment appendAfterSegment, float dist, bool planar, bool copyPrms = true)
	{
		return null;
	}

	public bool TryExtendPath(PathSegment segmentToExtendFrom)
	{
		return false;
	}

	public void ModifyAllSegmentsParam(PathSegment.Param prm, bool allowAppendPrm)
	{
	}
}
