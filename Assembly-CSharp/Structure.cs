using System;
using UnityEngine;

public class Structure : ExplicitInitBehaviour
{
	[Serializable]
	public sealed class BulbLight
	{
		public Vector3 Location;

		public Color Color;

		public float Size;
	}

	[Space(5f)]
	public BulbLight[] Bulbs;

	public float BulbsDefaultSize;

	public override void ExplicitInit()
	{
	}
}
