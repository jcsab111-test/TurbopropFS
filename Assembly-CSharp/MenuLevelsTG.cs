using UnityEngine;

public class MenuLevelsTG : MenuBaseMissions
{
	[Space(5f)]
	public GameObject Chart;

	public float ChartXBegin;

	public float ChartXEnd;

	public float ChartXSpace;

	[Space(5f)]
	public UIButton StartLevelBttn;

	public UIButton UnlockSkipLevelBttn;

	public UILabel UnlockSkipLevelTitle;

	public UILabel UnlockSkipCostLabel;

	public UISprite UnlockSkipDisplay;

	[Space(5f)]
	public UILabel GeneralInfoLabel;

	public UILabel[] RewardsDescrLabels;

	public UILabel[] RewardsValLabels;

	[Space(5f)]
	public GameObject HighlightSelected;

	public GameObject[] BlinkingHiglights;

	public GameObject UnlockArrow;

	public GameObject GetWingsArrow;

	public string CodeMissionFirstUnlock;

	[Space(5f)]
	public GameObject PressToSelect;

	public GameObject InPersonInfo;

	public string CodeMissionFirstInPerson;

	[HideInInspector]
	public ButtonLevel[] LevelsBttns;

	public override bool OneTimeInit(UIManager manager)
	{
		return false;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	protected override void OnMissionSelect(GameObject bttnSender)
	{
	}

	private void OnTestProgress01()
	{
	}

	private void OnTestProgress02()
	{
	}

	private void OnTestProgress03()
	{
	}

	private void TestProgress(int idxReward)
	{
	}

	public override void RefreshMissionStatusInfo(Mission mission, bool includingButton = true)
	{
	}

	private bool SetBlinkingHighlights(Mission prevMission)
	{
		return false;
	}
}
