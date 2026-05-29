using UnityEngine;

public class ModBasicTraining : ModTraining
{
	private sealed class SeriesOfCheckpoints
	{
		public CheckpointTrigger Silent1;

		public CheckpointTrigger Silent2;

		public Checkpoint[] Visibles;

		public SeriesOfCheckpoints(int[] checkpointsIds, Mission mission)
		{
		}

		public void PrepareCheckpoints(Transform transform, float dist, float minAlt, float maxAlt)
		{
		}
	}

	[Space(5f)]
	public float DistToCheckpoint;

	public float MinAltitude;

	public float MaxAltitude;

	public float AutoSpeed;

	[Space(5f)]
	public float WarningMessagesYOffset;

	private AircraftUserInput userInput;

	private AircraftPhysics aircraft;

	private SeriesOfCheckpoints[] seriesCheckpoints;

	private MenuControls controlsMenu;

	private UISlider sensitivitySlider;

	private bool supressSenseSlider;

	private bool toResetSenseSlider;

	private int idxSensitivity;

	private float[] sensitivity;

	public override void PrepareBeforeMission(Mission mission, Mission.MsObj mo)
	{
	}

	protected override void OnDestroy()
	{
	}

	private void Update()
	{
	}

	public override void ExecuteButtonEvent(int idxBttnEvent)
	{
	}

	private void SetMeasurementSystem(float val)
	{
	}

	private void SetControlMethod(int idxPreset, bool trySave = false)
	{
	}

	private void PreferredControlMethod(int idxPreset)
	{
	}

	private void OnSetMixedControlMethod()
	{
	}

	private void OnEnablePitchControl()
	{
	}

	private void OnEnableRollControl()
	{
	}

	private void OnEnableYawControl()
	{
	}

	private void OnEnableFullControl()
	{
	}

	private void OnDisableAllControls()
	{
	}

	private void OnSensitivity(float slider)
	{
	}

	private void SetPitchInverted(bool val)
	{
	}

	public override void ExecuteAnimationEvent(int idxAnimEvent)
	{
	}

	private void OnEnableCheckpoints()
	{
	}

	private void OnEnableFinalCheckpoints()
	{
	}

	private void EnableCheckpointsSeries(int idxSeries)
	{
	}
}
