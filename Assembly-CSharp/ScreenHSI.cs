using UnityEngine;

public class ScreenHSI : ScreenCockpit
{
	[Space(5f)]
	public Transform Compass;

	public Transform PathContainer;

	public Transform PathAlignment;

	public Transform PathDeviation;

	public float PathDevPointsPerDeg;

	public float MaxPathDevPoints;

	private void Update()
	{
	}
}
