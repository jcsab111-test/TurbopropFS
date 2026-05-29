using UnityEngine;

public sealed class UIManagerGG : UIManager
{
	[Space(10f)]
	public MenuMainGG MainMenuGG;

	protected override void OneTimeInitMenus(string prevVersion, int osVersion)
	{
	}

	private void OnActivateMain(int state)
	{
	}

	protected override string GetBackToMenuName()
	{
		return null;
	}
}
