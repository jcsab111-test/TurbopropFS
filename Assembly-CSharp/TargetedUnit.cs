using UnityEngine;

public sealed class TargetedUnit
{
	public int MissionObjectUniqueId;

	public float TimeReviewEngagement;

	public int CrtEngagements;

	public int TotalEngagements;

	private MovableBaseTrafficItem trafficItem;

	private bool lastLineOfSightValid;

	private Vector3 lastVectorToIt;

	private float signLastCrossProd;

	private const float SignUnknownCrossProd = -10f;

	public bool HasDetectionCapability { get; private set; }

	public TargetedUnit(MovableBaseTrafficItem trafficItem)
	{
	}

	public MovableBaseTrafficItem GetTrafficItem()
	{
		return null;
	}

	public PhysSystem GetPhysSystem()
	{
		return null;
	}

	public bool VerifyIsMostlyDestroyed()
	{
		return false;
	}

	public bool VerifyIsBodyDestroyed()
	{
		return false;
	}

	public void ClearRadarRelatedData()
	{
	}

	public bool VerifyRadarBeamCross(float newCrossProd)
	{
		return false;
	}

	public bool VerifyRadarDetection(Vector3 radarPos, Vector3 vector)
	{
		return false;
	}
}
