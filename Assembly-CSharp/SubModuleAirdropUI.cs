using UnityEngine;

public sealed class SubModuleAirdropUI : SubModuleUI
{
	public DrawerShelf AirdropDrawer;

	[Space(4f)]
	public UISprite PrepLightON;

	public UISprite CamLightON;

	public UILabel ItemsDropLabel;

	public UIButton DropButton;

	[Space(4f)]
	public GameObject ItemsDragSelect;

	public float DragDelta;

	[Space(4f)]
	public GameObject InfoContainer;

	public UILabel InfoLabel;

	private ModuleAircraftCommonUI moduleAircraft;

	private bool wasDrawerExtended;

	private int numTotalItems;

	private bool hasSubItemsDispenser;

	private Interior.DoorState airdropPrep;

	private float crtDragDelta;

	private int specialCam;

	public override void EnableDisableGameplay(bool enable)
	{
	}

	public override void SubLinkTo(ModuleGameUI module, bool enable = true)
	{
	}

	private void ResetMode(CargoBay cargoBay)
	{
	}

	public override void UpdateUI()
	{
	}

	private void RefreshAirdropDrawer(bool onlyIfNumTotalItemsChanged = false)
	{
	}

	private void RefreshCargoBayNumItemsLabel(CargoBay cargoBay)
	{
	}

	private void OnPrepareAirdrop(GameObject sender)
	{
	}

	private void OnSpecialDropCam()
	{
	}

	private void OnItemsToDrop(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnAirdrop()
	{
	}
}
