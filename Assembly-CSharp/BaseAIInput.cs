using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseAIInput : ExplicitInitBehaviour
{
	[Flags]
	public enum StopAndReverseMode : byte
	{
		None = 0,
		WhenDirChange = 1,
		WhenMovePause = 2,
		WhenGiveWay = 4
	}

	public Transform PathPivot;

	public Transform PathPivotReverse;

	[Space(5f)]
	public List<ChasePoint.RoutePoint> Route;

	[Space(5f)]
	public Vector2[] SpeedDecel;

	[Space(5f)]
	public Vector3[] TurnRadSpeedDist;

	[Range(1f, 3f)]
	[Space(5f)]
	public float MinDistThreshold;

	[Space(5f)]
	[Range(0.4f, 1f)]
	public float InReverseCentrifugalReduction;

	protected ChasePoint chasePoint;

	protected float minDistAhead;

	protected int forwardReverse;

	public bool HasPath => false;

	public Path CrtPath => null;

	public SegProj CrtProj => null;

	public void AwakeAndSetPath(Path.AgentType agentType, Path newPath = null)
	{
	}

	public void SetNewPath(int newPathId)
	{
	}

	public void SetNewPath(Path path)
	{
	}

	public void ResetRouteAndPath()
	{
	}

	public void SetRouteEventsReceiver(GameObject receiver)
	{
	}

	public void ResumeAfterWait()
	{
	}

	public virtual void OnForwardReverse(int val)
	{
	}

	public virtual void OnAskToContinue(PathSegment.ParamKind paramKind)
	{
	}

	protected virtual void OnChangedPath(Path oldPath)
	{
	}
}
