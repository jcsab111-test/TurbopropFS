using UnityEngine;

public class MenuMissions : MenuBaseMissions
{
	public GameObject ParentMissionBttns;

	[Space(5f)]
	public UIButton StartMissionBttn;

	public GameObject[] BarSelectedItems;

	public UILabel BarSelectedLabel;

	public GameObject BarNothingSelected;

	public Transform HighlightSelected;

	[HideInInspector]
	public ButtonMission[] MissionBttns;

	public override bool OneTimeInit(UIManager manager)
	{
		return false;
	}

	private void OnEnable()
	{
	}

	private void ResetBar(bool atStart = false)
	{
	}

	protected override void OnMissionSelect(GameObject bttnSender)
	{
	}

	public override void RefreshMissionStatusInfo(Mission mission, bool includingButton = true)
	{
	}
}
