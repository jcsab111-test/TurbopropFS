using System.Text;
using UnityEngine;

public class MenuBriefing : MenuBaseMain
{
	public UICheckbox[] MenuCheckboxes;

	[Space(5f)]
	public UILabel TitleLabel;

	public UILabel BriefText;

	public UILabel CondText;

	[Space(5f)]
	public float DistBetweenItems;

	[Space(5f)]
	public UIDraggablePanel PlanPanel;

	public GameObject PrefabItemPlan;

	public GameObject LinePlanPanel;

	[Space(5f)]
	public UIDraggablePanel ReqPanel;

	public GameObject PrefabItemReq;

	public GameObject LineReqPanel;

	[Space(5f)]
	public UIDraggablePanel RewardsPanel;

	public GameObject PrefabItemRewards;

	public GameObject LineRewardsPanel;

	private Mission mission;

	private StringBuilder strBuilder;

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}

	public void Populate(Mission mission)
	{
	}

	public void PopulatePlanSteps()
	{
	}

	public void PopulateRequirements()
	{
	}

	public void PopulateRewards()
	{
	}

	private void PopulateGeneric(int plan1Req2Rew3)
	{
	}
}
