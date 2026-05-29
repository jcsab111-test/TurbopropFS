using UnityEngine;

public class SubModuleFuelUI : SubModuleUI
{
	public DrawerShelf FuelDrawer;

	public GameObject BarHUDSprite;

	[Space(5f)]
	public Transform FuelBar;

	public UISprite FuelRateArrow;

	public UISprite RefuelRateArrow;

	public UISprite AuxFuelRateBar;

	public float TopY;

	public float BottomY;

	[Space(5f)]
	public UILabel RefuelingBttnLabel;

	public UILabel RefuelingStatusLabel;

	public UILabel TransferringBttnLabel;

	public UILabel TransferringStatusLabel;

	[Space(5f)]
	public UILabel EstimatedRangeTitle;

	public UILabel EstimatedTimeTitle;

	public UILabel EstimatedRangeLabel;

	public UILabel EstimatedTimeLabel;

	public UILabel InfoEstimationLabel;

	private ModuleGameUI moduleGameUI;

	private FuelSystem fuelSystem;

	private FuelSupplier fuelSupplier;

	private FuelSystem.RefuelState prevRefuelStatus;

	private FuelSystem.RefuelState prevTransferStatus;

	public override void SubLinkTo(ModuleGameUI module, bool enable = true)
	{
	}

	public override void UpdateUI()
	{
	}

	private void OnRequestRefuel()
	{
	}

	private void OnTransferFuel()
	{
	}
}
