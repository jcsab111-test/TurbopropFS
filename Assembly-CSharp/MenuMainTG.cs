using UnityEngine;

public sealed class MenuMainTG : MenuMain
{
	[Space(5f)]
	public UIButton FreeFlightBttn;

	public GameObject FreeFlightLock;

	public bool IsFreeFlightUnlocked => false;

	public override void OneTimeInit(UIManager manager)
	{
	}

	public void UnlockFreeFlight()
	{
	}
}
