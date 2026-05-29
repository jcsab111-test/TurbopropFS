using UnityEngine;

public class MenuPauseMission : MenuBaseMain
{
	public UICheckbox MenuCheckbox;

	[Space(5f)]
	public UILabel LevelTitle;

	public UILabel GeneralInfoLabel;

	[Space(5f)]
	public UILabel[] RewardsDescrLabels;

	public UILabel[] RewardsValLabels;

	[Space(5f)]
	public UILabel[] ProgressDescrLabels;

	public UILabel[] ProgressValLabels;

	protected UIManager manager;

	public void OneTimeInit(UIManager manager)
	{
	}

	public override void SetActive(bool value)
	{
	}

	protected virtual void PopulateOnActivate(MissionsManager missionsMng, Mission mission)
	{
	}

	protected virtual void FillGeneralInfo(MissionsManager missionsMng, Mission mission)
	{
	}

	protected void FillRewards(MissionsManager missionsMng, Mission mission)
	{
	}

	protected virtual void FillLevelProgress(MissionsManager missionsMng, Mission mission)
	{
	}

	protected void FillProgressItems(int idxFirst, bool timer, MissionsManager missionsMng)
	{
	}

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}
}
