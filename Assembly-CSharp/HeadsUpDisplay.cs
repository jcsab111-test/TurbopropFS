using UnityEngine;

public class HeadsUpDisplay : HeadsUpDisplayBase
{
	[Space(5f)]
	public UILabel SpeedLabel;

	public UILabel SpeedUnitLabel;

	public UILabel SpeedTape;

	public float SpeedTapeMaxMoveIntervals;

	public int SpeedTapeValPerInterval;

	public int SpeedTapeTextMidLineIdx;

	[Space(2f)]
	public Transform StallSpeedBar;

	public Transform TakeOffSpeedBar;

	public Transform CriticalSpeedBar;

	public Transform WantedSpeedBox;

	[Space(5f)]
	public UILabel AltLabel;

	public UILabel AltUnitLabel;

	public UILabel AltTape;

	public float AltTapeMaxMoveIntervals;

	public int AltTapeValPerInterval;

	public int AltTapeTextMidLineIdx;

	public UISprite AltTrendVector;

	public float AltTrendRegularHeightInv;

	public float AltTrendLimitHeight;

	[Space(5f)]
	public UIPanel CompassPanel;

	public Transform Compass;

	public Transform PathContainer;

	public Transform PathAlignment;

	public Transform PathDeviation;

	public float PathDevPointsPerDeg;

	public float MaxPathDevPoints;

	public Transform WindContainer;

	public UISprite WindVectors;

	public float WindVectorsBaseY;

	public float WindVectorsRegularLenInv;

	public float WindVectorsMaxLen;

	private float maxValSpeedTape;

	private float factorSpeedTape;

	private float prevSpeedConversionFactor;

	private float maxValAltTape;

	private float factorAltTape;

	private float prevAltConversionFactor;

	private float defaultAltTextScaleX;

	private float smallerAltTextScaleX;

	private float defaultClippingHeight;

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

	public override void SetGyroParams(float gyroTapeMaxMoveIntervals, int gyroTapeValPerInterval, int gyroTapeTextMidLineIdx, float compassClipFactor = 1f)
	{
	}

	private void Update()
	{
	}

	protected override void UpdateSpeedDisplay()
	{
	}

	protected override void UpdateAltDisplay()
	{
	}

	protected override void UpdateCompassDisplay()
	{
	}
}
