using UnityEngine;

public class HeadsUpDisplayDials : HeadsUpDisplayBase
{
	[Space(5f)]
	public UILabel SpeedLabel;

	public UILabel SpeedUnitLabel;

	public Transform SpeedNeedle;

	[Space(2f)]
	public Transform PointerStallSpeed;

	public Transform PointerTakeOffSpeed;

	public Transform PointerCriticalSpeed;

	public Transform PointerWantedSpeed;

	[Space(5f)]
	public UILabel AltLabel;

	public UILabel AltUnitLabel;

	public Transform AltNeedle;

	public float SmallerAltTextDecrease;

	[Space(5f)]
	public UILabel HeadingLabel;

	public UILabel HeadingTape;

	public UILabel[] HeadingValLabels;

	public float HeadingTapeMaxMoveIntervals;

	public int HeadingTapeValPerInterval;

	[Space(5f)]
	public UILabel SpecialCharacter;

	private float prevSpeedConversionFactor;

	private float prevAltConversionFactor;

	private float maxValHeadingTape;

	private float factorHeadingTape;

	private float defaultAltTextScaleX;

	private const float ToSpeedNeedleAng = 3.6f;

	private const float ToAltNeedleAng = 0.36f;

	protected override void Start()
	{
	}

	protected override string GetSpecialCharacter()
	{
		return null;
	}

	public override void LinkToAircraft(AircraftPhysics aircraft)
	{
	}

	protected override void UpdateSpeedDisplay()
	{
	}

	private void SetPointer(Transform pointer, float pointerSpeed, float aircraftSpeed)
	{
	}

	protected override void UpdateAltDisplay()
	{
	}

	protected override void UpdateCompassDisplay()
	{
	}
}
