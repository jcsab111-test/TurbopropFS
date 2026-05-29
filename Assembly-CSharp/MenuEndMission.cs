using UnityEngine;

public class MenuEndMission : MenuPauseMission
{
	public GameObject NextLabel;

	public GameObject CancelLabels;

	public override void SetActive(bool value)
	{
	}

	protected override void PopulateOnActivate(MissionsManager missionsMng, Mission mission)
	{
	}

	protected override void FillGeneralInfo(MissionsManager missionsMng, Mission mission)
	{
	}

	protected override void FillLevelProgress(MissionsManager missionsMng, Mission mission)
	{
	}

	private void FillProgressOutcome(int idx, MissionsManager missionsMng)
	{
	}

	private void FillProgressEarnings(int idx, MissionsManager missionsMng)
	{
	}
}
