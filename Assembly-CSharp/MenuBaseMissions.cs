using UnityEngine;

public abstract class MenuBaseMissions : MenuBaseMain
{
	public UICheckbox MenuCheckbox;

	[Space(5f)]
	public string CodeFirstMission;

	protected UIManager manager;

	protected static string StartMissionCode;

	protected static readonly string MissionsStatsKey;

	protected static readonly string LastPlayedMissionKey;

	public string SelectedMissionCode { get; protected set; }

	public bool TowardNextMission { get; set; }

	public bool IsFirstStartEver { get; private set; }

	public Color RewardPendingColor => default(Color);

	public Color RewardWonColor => default(Color);

	public virtual bool OneTimeInit(UIManager manager)
	{
		return false;
	}

	public byte[] SaveMissionsStats(byte[] missionsStats, bool atStart = false)
	{
		return null;
	}

	public void SaveLoadLastPlayedMission(bool atStart = false)
	{
	}

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}

	protected abstract void OnMissionSelect(GameObject bttnSender);

	public abstract void RefreshMissionStatusInfo(Mission mission, bool includingButton = true);
}
