using System;
using UnityEngine;

public class MechanicalFloatable : Floatable
{
	[Serializable]
	public struct FloodDoor
	{
		public int IdxDoor;

		public float SinkRate;
	}

	[Space(5f)]
	public FloodDoor[] FloodDoors;

	public Useful.Area AreaInside;

	protected Interior interior;

	protected float timerChecks;

	protected float timerWaterline;

	protected float TimeCheck;

	protected float TimeWaterline;

	protected override void Awake()
	{
	}

	protected override void RefreshWaterlineMask(float dt)
	{
	}

	protected override void ResetWhenOutOfWater()
	{
	}

	protected void SinkWhenFloodDoorsOpen()
	{
	}
}
