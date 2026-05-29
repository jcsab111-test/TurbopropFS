using System;
using UnityEngine;

public class PanelMainGame : PanelGame
{
	[Serializable]
	public class ModeButton
	{
		public UICheckbox Checkbox;

		public UILabel Label;

		public virtual void SetActive(bool active, string text = "")
		{
		}
	}

	[Serializable]
	public sealed class SubModeButton : ModeButton
	{
		[HideInInspector]
		public int IdxParentModeButton;

		[HideInInspector]
		public Type MechanismType;

		public override void SetActive(bool active, string text = "")
		{
		}

		public void SetData(int idxParentModeButton, Type mechanismType)
		{
		}
	}

	[Serializable]
	public sealed class CtrlsGroup
	{
		public UICheckbox Checkbox;

		public GameObject Container;

		public string MaskLocation;
	}

	[Space(20f)]
	public TweenPosition ModesDrawer;

	public Transform[] ModesArrows;

	public ModeButton[] ModeButtons;

	public SubModeButton[] SubModeButtons;

	[Space(5f)]
	public TweenPosition CtrlsDrawer;

	public Transform[] CtrlsArrows;

	public CtrlsGroup[] CtrlsGroups;

	public override void OneTimeInit()
	{
	}

	protected override void InitiateModesOnLinkToMission()
	{
	}

	protected override void ExecuteChangeModeByPhysSystem(int controllableIdx, Type mechanismType)
	{
	}

	private void OnExtendRetractModes()
	{
	}

	private void OnModeButtonOne(int state)
	{
	}

	private void OnModeButtonTwo(int state)
	{
	}

	private void OnModeButtonThree(int state)
	{
	}

	private void OnModeButton(int buttonIdx, int state)
	{
	}

	private void OnSubModeButtonOne(int state)
	{
	}

	private void OnSubModeButtonTwo(int state)
	{
	}

	private void OnSubModeButtonThree(int state)
	{
	}

	private void OnSubModeButton(int buttonIdx, int state)
	{
	}

	private void OnExtendRetractCtrls()
	{
	}

	private void OnCtrlsGroup(int state)
	{
	}
}
