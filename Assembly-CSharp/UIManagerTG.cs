using UnityEngine;

public sealed class UIManagerTG : UIManager
{
	[Space(10f)]
	public MenuMainTG MainMenuTG;

	[Space(5f)]
	public MenuAircraft AircraftViewerMenu;

	public ButtonsGroup AircraftViewerBttns;

	[Space(5f)]
	public MenuFreeFlightEx FreeFlightExMenu;

	public MenuBaseMain PauseFreeFlightMenu;

	public ButtonsGroup SelectFreeFlightExBttns;

	public ButtonsGroup PauseFreeFlightBttns;

	[Space(5f)]
	public GameObject GenericFlightBttn;

	public MenuBaseMain PauseGenericFlightMenu;

	public ButtonsGroup PauseGenericFlightBttns;

	[Space(5f)]
	public string MissionCodeInteractFull;

	public string MissionCodeInteractPartial;

	private string crtGenericMissionCode;

	public bool IsFreeFlightUnlockedEx => false;

	protected override void OneTimeInitMenus(string prevVersion, int osVersion)
	{
	}

	public override void UnlockFreeFlight()
	{
	}

	public override bool UseCustomItem(FFParamType itemType, string controllableName)
	{
		return false;
	}

	private void OnActivateMain(int state)
	{
	}

	private void OnActivateViewer(int state)
	{
	}

	private void OnActivateFreeFlightEx(int state)
	{
	}

	private void OnActivatePauseFreeFlight(int state)
	{
	}

	private void OnActivatePauseGenericFlight(int state)
	{
	}

	protected override void ExecuteStartMenuMission()
	{
	}

	private void OnPlayFreeFlightEx()
	{
	}

	private void OnStartFreeFlight()
	{
	}

	private void OnAircraftViewer()
	{
	}

	private void OnStartGenericLevel()
	{
	}

	public override void OnPause()
	{
	}

	protected override void OnRestart()
	{
	}

	private void OnGoToFreeFlight()
	{
	}

	private void OnUnlockFFItem()
	{
	}

	protected override void OnReimburse()
	{
	}

	private void OnEnableInteractiveMenuMission()
	{
	}

	private void OnSwitchToPartInteractMenuMission()
	{
	}

	protected override string GetBackToMenuName()
	{
		return null;
	}

	protected override Color GetBackToMenuColor()
	{
		return default(Color);
	}
}
