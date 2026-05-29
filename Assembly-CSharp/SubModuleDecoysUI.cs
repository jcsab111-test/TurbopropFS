using UnityEngine;

public class SubModuleDecoysUI : SubModuleUI
{
	public GameObject DeployDecoysBttn;

	public float MinXDeployDecoysBttn;

	public float MaxXDeployDecoysBttn;

	public UILabel AutoDeployInfoLabel;

	[Space(4f)]
	public GameObject DecoysMixBttn;

	public UILabel DecoysMixLabel;

	[Space(4f)]
	public GameObject ProgramCont;

	public UILabel ProgramLabel;

	public GameObject ProgramHelpInfo;

	public float MaxDragXOffsetProgram;

	private ModuleAircraftCommonUI moduleAircraft;

	private FlaresChaffs flaresChaffs;

	public override void EnableDisableGameplay(bool enable)
	{
	}

	public override void SubLinkTo(ModuleGameUI module, bool enable = true)
	{
	}

	private void ResetButtons(bool show)
	{
	}

	private void ResetMixLabel(FlaresChaffs.ReleaseMix releaseMix)
	{
	}

	private void ResetAutoDeployInfo()
	{
	}

	private void StopDeployDecoys()
	{
	}

	private void OnDeployDecoys(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnChangeDecoysMix()
	{
	}
}
