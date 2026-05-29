public class ModFollowTraining : ModTraining
{
	private AircraftPhysics ownAircraft;

	private AircraftPhysics otherAircraft;

	private float maxDistance;

	private Path route;

	private float routeLength;

	private float routeTraveled;

	private float minPercentageNormalized;

	private MarkersDisplay markersDisplay;

	private MarkersDisplay.Marker marker;

	public override void PrepareBeforeMission(Mission mission, Mission.MsObj mo)
	{
	}

	protected override void OnDestroy()
	{
	}

	private void Update()
	{
	}
}
