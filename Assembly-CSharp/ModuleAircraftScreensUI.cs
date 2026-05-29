using UnityEngine;

public class ModuleAircraftScreensUI : ModuleGameUI
{
	[Space(5f)]
	public HeadsUpDisplay HUD;

	public HUDScreensDisplay ScreensDisplay;

	[Space(5f)]
	public GameObject InPersonButton;

	public override void LinkTo(MonoBehaviour mechanism, bool missionOver = false)
	{
	}

	private void OnViewDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
