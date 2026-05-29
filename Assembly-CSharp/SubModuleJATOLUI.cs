using UnityEngine;

public class SubModuleJATOLUI : SubModuleUI
{
	public UILabel ModeLabel;

	public ButtonGeneric BoostBttn;

	public UILabel PhaseInfoLabel;

	public UILabel PhaseReqLabel;

	public Transform InfoDisplay;

	public float BaseHeightInfoDisplay;

	public float FullHeightInfoDisplay;

	private ModuleAircraftCommonUI moduleAircraft;

	private JATOLSystem jatol;

	private JATOLSystem.InfoJatoPhase info;

	private bool isTransitioning;

	public override void EnableDisableGameplay(bool enable)
	{
	}

	public override void SubLinkTo(ModuleGameUI module, bool enable = true)
	{
	}

	public override void UpdateUI()
	{
	}

	private void RefreshPhaseInfoTitle()
	{
	}

	private void RefreshPhaseInfoRequirements(int result)
	{
	}

	private void RefreshModeItems()
	{
	}

	private void OnSwitchJATOLMode(GameObject sender)
	{
	}

	private void OnJATOManualBoost(GameObject sender)
	{
	}
}
