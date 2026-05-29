using UnityEngine;

public class ModTraining : ModMission
{
	public GameObject PrefabTutorial;

	protected Mission mission;

	protected Tutorial tutorial;

	protected PanelGame gamePanel;

	public Checkpoint CrtCheckpoint => null;

	public int NumCheckpointsReached => 0;

	public override void PrepareBeforeMission(Mission mission, Mission.MsObj mo)
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public override void AdjustAnchors()
	{
	}

	public virtual void ExecuteButtonEvent(int idxBttnEvent)
	{
	}

	public virtual void ExecuteAnimationEvent(int idxAnimEvent)
	{
	}
}
