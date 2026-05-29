using System;
using System.Collections.Generic;
using UnityEngine;

public class ChasePoint
{
	public enum LocationKind
	{
		StartPoint = 0,
		StopPoint = 1,
		SpeedPoint = 2,
		PathChangePoint = 3,
		TriggerPoint = 4,
		CrossRoad = 5,
		ResetToSegment = 6,
		Num = 7,
		Any = 100
	}

	[Serializable]
	public sealed class RoutePoint
	{
		public LocationKind Kind;

		public int PathId;

		public string[] ValueStrings;

		public static string[] NamesLocationKinds;

		static RoutePoint()
		{
		}

		public static LocationKind IdentifyLocationKind(string str)
		{
			return default(LocationKind);
		}

		public void SetValueStrings(string[] valueStrings, int firstIdx)
		{
		}

		public int GetSegmentId()
		{
			return 0;
		}

		public float GetRelLocation()
		{
			return 0f;
		}

		public int GetParameterInt()
		{
			return 0;
		}

		public float GetParameterFloat()
		{
			return 0f;
		}

		public string GetCallbackFunctionName()
		{
			return null;
		}
	}

	public float CurrentDistance;

	public float CurrentWantedSpeed;

	public float FutureWantedSpeed;

	private GameObject agent;

	private GameObject receiver;

	private Transform pathPivotAgent;

	private Vector3[] turnRadSpeedDist;

	private float minDistThreshold;

	private Path path;

	private List<RoutePoint> route;

	private float timeWait;

	private PathSegment.ParamKind flagStopKind;

	private float flagStopValue;

	private string crossRoadFlavour;

	public float crtSpeedLimitOnSegment;

	public float crtSpeedLimitOnPath;

	private LinkedList<PathSegment> segmentsSpan;

	private float relLocSegment;

	private SegProj projSegmentAgent;

	public float CrtSpeedLimit => 0f;

	public float VelAlignmentFactor { get; set; }

	public Path.AgentType AgentType { get; private set; }

	public int PathById
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Path Path
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public List<RoutePoint> Route
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public GameObject Receiver
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public float WaitingTime
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool ReachingFullStop { get; private set; }

	public LinkedList<PathSegment> SegmentsSpan => null;

	private PathSegment Segment => null;

	public float RelLocSegment => 0f;

	private PathSegment SegmentAgent => null;

	public SegProj ProjSegmentAgent => null;

	public ChasePoint(Path.AgentType agentType, GameObject agent, Transform pathPivotAgent, Vector3[] turnRadSpeedDist, float minDistThreshold, List<RoutePoint> route)
	{
	}

	public void ResetPathPivot(Transform pathPivotAgent)
	{
	}

	public void ResetRouteAndPath(List<RoutePoint> route)
	{
	}

	public void ResetSegmentsSpan(bool forced)
	{
	}

	public PathSegment.ParamKind GetStopFlag()
	{
		return default(PathSegment.ParamKind);
	}

	public void SetStopFlag(PathSegment.ParamKind stopFlag)
	{
	}

	public void ClearStopFlag()
	{
	}

	public Vector3 Update(float dt, float speed, float deceleration, float centrifugalFactor, float distIncreaseFactor = 1f)
	{
		return default(Vector3);
	}

	private void ComputeCurrentDistance(Vector3 chasePos)
	{
	}

	private bool CheckPermissionToMove(float dt, float speed)
	{
		return false;
	}

	private RoutePoint GetStartPoint()
	{
		return null;
	}

	private RoutePoint GetReachedRoutePoint(LocationKind kind = LocationKind.Any)
	{
		return null;
	}

	private RoutePoint QueryReachedRoutePoint()
	{
		return null;
	}

	private bool TryChangePath(int changePathId = -1)
	{
		return false;
	}

	private PathSegment ChooseNextSegment(PathPoint point, int segmentId = -1)
	{
		return null;
	}

	private bool AdvanceToNextSegmentAfterStop()
	{
		return false;
	}

	private bool AdvanceToNextSegment(PathSegment nextSegment = null)
	{
		return false;
	}

	private float GetSpeedForSegment(PathSegment segment, float relLocSegment, bool isCurrent, float centrifugalFactor)
	{
		return 0f;
	}

	private float GetDistanceFromSpeed(float speed)
	{
		return 0f;
	}

	public SegProj GetPositionAhead(float distAhead)
	{
		return null;
	}

	public Vector3 GetNodesPositionAhead(ref float distAheadMin)
	{
		return default(Vector3);
	}

	public Vector3 GetNormalDirOnAgentSegment(bool planar, bool precise = false)
	{
		return default(Vector3);
	}

	public Vector3 GetNormalDirOnChaseSegment(bool planar, bool precise = false)
	{
		return default(Vector3);
	}

	public bool VerifyOnRunway()
	{
		return false;
	}

	public bool VerifyOnStartTakeOff()
	{
		return false;
	}

	public bool VerifyOnFinalApproach()
	{
		return false;
	}

	public bool VerifyAgentOnRunway()
	{
		return false;
	}

	public bool VerifyAgentOnApproach()
	{
		return false;
	}

	public bool VerifyAgentOnFinalApproach()
	{
		return false;
	}

	public bool VerifyAgentOnFinalApproach(float afterRelLocation)
	{
		return false;
	}

	public ChasePointCollision VerifyCollisions(float colliderRadius, float upOffset)
	{
		return default(ChasePointCollision);
	}

	public ChasePointCollision VerifyCollisions(float colliderRadius, float upOffset, float fromDistAhead, float toDistAhead)
	{
		return default(ChasePointCollision);
	}
}
