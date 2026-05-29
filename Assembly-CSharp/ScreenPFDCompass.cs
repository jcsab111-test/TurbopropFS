using UnityEngine;

public class ScreenPFDCompass : ScreenPFD
{
	[Space(5f)]
	public Transform Compass;

	public Transform PathContainer;

	public Transform PathAlignment;

	public Transform PathDeviation;

	public float PathDevPointsPerDeg;

	public float MaxPathDevPoints;

	protected override void UpdateHeadingDisplay()
	{
	}
}
