using System.Collections.Generic;
using UnityEngine;

public sealed class PathPoint : PathItem, Astar.ItemAstar
{
	public int PointId;

	public Path Path;

	[Space(6f)]
	public PathSegment[] SegmentsIn;

	[Space(6f)]
	public PathSegment[] SegmentsOut;

	private int astarIndex;

	public static readonly Color C1;

	public static readonly Color C2;

	public const float HeightFromGround = 0.8f;

	private static Vector3 GizmoSize;

	public override Path PathParent => null;

	public override int PathItemId => 0;

	protected override Color SelectedGizmoColor => default(Color);

	protected override Color NormalGizmoColor => default(Color);

	public void AddSegmentsToList(LinkedList<PathSegment> segments, int operationMarker = -1)
	{
	}

	public PathSegment GetSharedSegment(PathPoint otherPP, bool forward)
	{
		return null;
	}

	public void SetAstarIndex(int index)
	{
	}

	public int GetAstarIndex()
	{
		return 0;
	}

	public Vector3 GetAstarPos()
	{
		return default(Vector3);
	}

	public Astar.ItemAstar GetAstarChild(ref int i)
	{
		return null;
	}

	public float GetAstarCost(Astar.ItemAstar otherItem, bool isOtherItemParent)
	{
		return 0f;
	}

	public float GetAstarCostToFirstChild(Astar.ItemAstar childItem)
	{
		return 0f;
	}

	public static void RefreshGizmosScale(float scaleXZ, float scaleY = 1f)
	{
	}

	public override bool CanLinkTo(PathItem other)
	{
		return false;
	}

	public PathSegment LinkToPoint(PathPoint point, bool curved, PathsManager manager)
	{
		return null;
	}

	public PathSegment LinkToPoint(PathPoint point, float endsLength, PathsManager manager)
	{
		return null;
	}

	public void UnlinkPoint(PathPoint point)
	{
	}

	public void UnlinkAll()
	{
	}

	public static PathPoint Create(Path path, Vector3 position, Quaternion rotation, PathsManager manager)
	{
		return null;
	}

	public void AddSegment(PathSegment segment, bool inSegment)
	{
	}

	public void RemoveSegment(PathSegment segment, bool inSegment)
	{
	}

	public void RecomputeSegmentsGeometry(bool useSideLengths = true)
	{
	}
}
