using System.Collections.Generic;
using UnityEngine;

public class ModCheckpointsGlide : ModMission
{
	private sealed class GlideCheckpoint
	{
		public Checkpoint Checkpoint;

		public float MinHeight;

		private const float VerticalDist = 5000f;

		public GlideCheckpoint(Checkpoint checkpoint)
		{
		}

		public bool Update(float y, int layersMask)
		{
			return false;
		}
	}

	public LayerMask StationaryLayers;

	private Mission mission;

	private AircraftPhysics aircraft;

	private List<GlideCheckpoint> glideCps;

	private int layersMask;

	public override void PrepareBeforeMission(Mission mission, Mission.MsObj mo)
	{
	}

	private void Update()
	{
	}
}
