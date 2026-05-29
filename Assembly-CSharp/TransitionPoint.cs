using System.Collections.Generic;
using UnityEngine;

public sealed class TransitionPoint : Astar.ItemAstar
{
	private Vector3 posCont;

	private float distToParent;

	private Astar.ItemAstar child;

	private float costToFirstChild;

	private List<Astar.ItemAstar> otherChildren;

	private PathPoint pointRef;

	private int astarIndex;

	public Vector3 Position
	{
		get
		{
			return default(Vector3);
		}
		set
		{
		}
	}

	public PathPoint PointRef => null;

	public PathSegment SegmentOn { get; private set; }

	public float RelLocOnSeg { get; private set; }

	public TransitionPoint(PathPoint pointRef, PathSegment segmentOn, float relativeLoc, Astar.ItemAstar pointParent = null)
	{
	}

	public TransitionPoint(Vector3 posWS)
	{
	}

	public TransitionPoint(PathPoint pointRef)
	{
	}

	public void AddChild(Astar.ItemAstar childToAdd)
	{
	}

	public void ReplaceChild(Astar.ItemAstar replacementChild)
	{
	}

	public void RemChildIfNotOnGivenPaths(IEnumerable<Path> paths)
	{
	}

	public void SetCostToFirstChild(float cost)
	{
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
}
