using System;
using UnityEngine;

[Serializable]
public struct RectSrl
{
	public float X;

	public float Y;

	public float W;

	public float H;

	public float XMin => 0f;

	public float YMin => 0f;

	public float XMax => 0f;

	public float YMax => 0f;

	public float XCenter
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float YCenter
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public RectSrl(float x, float y, float w, float h)
	{
		X = 0f;
		Y = 0f;
		W = 0f;
		H = 0f;
	}

	public static RectSrl FromMinMax(float xMin, float yMin, float xMax, float yMax)
	{
		return default(RectSrl);
	}

	public void Inflate(RectSrl rc)
	{
	}

	public bool Contains(Vector2 point)
	{
		return false;
	}

	public bool Contains(Vector3 point)
	{
		return false;
	}

	public bool ContainsForXZ(Vector3 point)
	{
		return false;
	}
}
