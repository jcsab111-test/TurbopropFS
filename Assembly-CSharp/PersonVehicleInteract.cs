using UnityEngine;

public class PersonVehicleInteract : PersonMechanicalInteract
{
	[Space(5f)]
	public Transform[] ExitLocations;

	private VehiclePhysics vehicle;

	private CargoItem cargoItem;

	protected override void Start()
	{
	}

	protected override void SpecificUpdateOfSelectedItem()
	{
	}

	protected override bool SpecificInteractionWithNewItem()
	{
		return false;
	}

	public override void LeaveSeat(bool resetPersonPosNearSeat)
	{
	}

	public Transform GetValidPersonExitLocation(PersonPhysics personPhys)
	{
		return null;
	}

	protected Transform GetValidPersonExitLocation()
	{
		return null;
	}

	protected Transform GetValidPersonExitLocation(float radiusPerson, float height, int layerMask)
	{
		return null;
	}

	private void OnDrive()
	{
	}

	private void OnControlsDrive()
	{
	}

	private void OnSeatResumeDriving()
	{
	}

	private void TryDriving(CamPivot.Flavour camFlavour = CamPivot.Flavour.Invalid)
	{
	}

	private void OnExitVehicle()
	{
	}

	private void OnDrop()
	{
	}
}
