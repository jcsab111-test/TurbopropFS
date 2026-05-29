using System.Collections.Generic;
using UnityEngine;

public class ModStallTraining : ModMission
{
	private enum StatusSeries
	{
		NotInitialized = 0,
		InitializedNow = 1,
		ChasingStall = 2,
		ChasingRecover = 3,
		OutOfStall = 4
	}

	private sealed class StallCheckpointSeries
	{
		public CheckpointNormal StallCP;

		public CheckpointTrigger RecoverCP;

		public float InitialDist;

		public float SlopeVComp;

		public float TimerStart;

		private float distMin;

		private bool IsInitialized => false;

		public StallCheckpointSeries(Mission mission, string[] prms)
		{
		}

		public StatusSeries UpdateCPPositions(ModStallTraining mod, float dt)
		{
			return default(StatusSeries);
		}
	}

	[HideInInspector]
	public float SpeedModifyPosStallCP;

	public float DistModifyPosStallCP;

	public float DistRaisePosStallCP;

	public float SlopeVIncStallCP;

	public float LerpModifyPosStallCP;

	private Mission mission;

	private AircraftPhysics aircraft;

	private List<StallCheckpointSeries> series;

	private PanelGame gamePanel;

	private int messageRecover;

	private float finishTimer;

	public override void PrepareBeforeMission(Mission mission, Mission.MsObj mo)
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void ChangedChekpointNotification(Checkpoint cp)
	{
	}
}
