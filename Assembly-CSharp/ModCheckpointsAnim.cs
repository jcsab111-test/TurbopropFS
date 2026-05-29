using System.Collections.Generic;
using UnityEngine;

public class ModCheckpointsAnim : ModMission
{
	private sealed class MotionCheckpoint
	{
		public Checkpoint Checkpoint;

		public Vector3 Center;

		public Vector3 Axis;

		public float Speed;

		public bool Update(float dt)
		{
			return false;
		}
	}

	private List<MotionCheckpoint> motions;

	public override void PrepareBeforeMission(Mission mission, Mission.MsObj mo)
	{
	}

	private void Update()
	{
	}
}
