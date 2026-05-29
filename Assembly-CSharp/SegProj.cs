using UnityEngine;

public sealed class SegProj
{
	public enum SearchDir
	{
		BackOnly = 1,
		ForwardOnly = 2,
		BackFirst = 4,
		ForwardFirst = 8,
		Siblings = 0x10
	}

	public PathSegment Segment;

	public float RelativeLoc;

	public float HDist;

	public float VDist;

	public bool IsInside;

	private Vector3 locationCont;

	public static int ComputeBasics;

	public static int ComputeLateralDistNo0Yes1Sq2;

	public Vector3 Location => default(Vector3);

	public Vector3 ApproxNormal => default(Vector3);

	public float ApproxDeviation => 0f;

	public bool DataBool
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float Data1
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float Data2
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float Data3
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public SegProj(PathSegment segment, Vector3 point, Vector3 location, float relativeLoc, bool isInside)
	{
	}

	public SegProj(PathSegment segment, Vector3 location, bool dataBool = false, float data1 = -1f, float data2 = -1f, float data3 = -1f)
	{
	}

	public float FinalizeHDist()
	{
		return 0f;
	}

	public string GetDebugDescription()
	{
		return null;
	}

	public static bool operator <(SegProj sp1, SegProj sp2)
	{
		return false;
	}

	public static bool operator >(SegProj sp1, SegProj sp2)
	{
		return false;
	}

	public static bool operator <=(SegProj sp1, SegProj sp2)
	{
		return false;
	}

	public static bool operator >=(SegProj sp1, SegProj sp2)
	{
		return false;
	}

	public static int Compare(SegProj sp1, SegProj sp2)
	{
		return 0;
	}
}
