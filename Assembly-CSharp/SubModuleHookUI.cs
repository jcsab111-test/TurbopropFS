using UnityEngine;

public class SubModuleHookUI : SubModuleUI
{
	public UISprite PrepLightON;

	public UISprite ViewLightON;

	public UISprite AttachedLightON;

	private ModuleAircraftCommonUI moduleAircraft;

	private CargoHook hook;

	private int prevRopeState;

	private int specialCam;

	public override void SubLinkTo(ModuleGameUI module, bool enable = true)
	{
	}

	public override void UpdateUI()
	{
	}

	private void OnPrepareHook(GameObject sender)
	{
	}

	private void OnSpecialHookView()
	{
	}

	private void OnAttachDetachHook()
	{
	}
}
