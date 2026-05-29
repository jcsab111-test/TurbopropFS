using UnityEngine;

public class PersonAircraftInteract : PersonMechanicalInteract
{
	[Space(4f)]
	public Useful.Area InteriorArea2;

	public Useful.Area CockpitArea2;

	private AircraftPhysics aircraft;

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

	protected override bool CheckInsideInteriorArea(Vector3 camPos)
	{
		return false;
	}

	protected override bool CheckInsideCockpitArea(Vector3 camPos)
	{
		return false;
	}

	private void OnSeatResumePiloting()
	{
	}

	private void OnFlightPanelPiloting()
	{
	}

	private void OnDoorEject()
	{
	}

	private void OnStartEngine()
	{
	}

	private void OnBladesAngle(float sliderVal)
	{
	}

	private void OnFlapsPosition(float sliderVal)
	{
	}

	private void OnWingsTilt(float sliderVal)
	{
	}

	private void OnCargoHook()
	{
	}

	private void OnHoist()
	{
	}
}
