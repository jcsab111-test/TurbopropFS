using UnityEngine;

public class AircraftFuelSystem : FuelSystem
{
	[Space(5f)]
	public float RefuelRateMidAir;

	[Space(5f)]
	public Transform ProbeTip;

	public Transform NoseAhead;

	[Space(5f)]
	public Animation Animation;

	public string ProbeAnimClipName;

	public int ProbeAnimLayer;

	[Space(5f)]
	public GameObject AuxFuelTanksContainer;

	public float AuxFuelCapacity;

	public float AuxFuelTanksAddedDrag;

	private bool refuelableInMidAir;

	private AircraftPhysics aircraftPhys;

	private AnimationState probeAnimState;

	private float finishTimer;

	public bool CanRefuelInMidAir
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool HasAuxFuelTanks
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int AircraftBodyLayer => 0;

	public override void ExplicitInit()
	{
	}

	protected override void Update()
	{
	}

	public override void RequestRefuelFromNearest()
	{
	}

	private void RequestMidAirRefueler()
	{
	}

	public override void StopRefuel(bool immediate = false)
	{
	}

	private void DeployRetractProbe(bool deploy)
	{
	}
}
