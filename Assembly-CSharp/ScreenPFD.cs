using UnityEngine;

public class ScreenPFD : ScreenCockpit
{
	[Space(5f)]
	public UILabel SpeedLabel;

	public UILabel SpeedUnitLabel;

	public UILabel SpeedTape;

	public float SpeedTapeMaxMoveIntervals;

	public int SpeedTapeValPerInterval;

	public int SpeedTapeTextMidLineIdx;

	[Space(5f)]
	public UILabel AltLabel;

	public UILabel AltUnitLabel;

	public UILabel AltTape;

	public float AltTapeMaxMoveIntervals;

	public int AltTapeValPerInterval;

	public int AltTapeTextMidLineIdx;

	[Space(5f)]
	public UILabel DistGndLabel;

	public GameObject DistGndBox;

	[Space(5f)]
	public Transform Gyro;

	public UILabel GyroTape;

	public float GyroTapeMaxMoveIntervals;

	public int GyroTapeValPerInterval;

	public int GyroTapeTextMidLineIdx;

	public int GyroSpaceEmptyLines;

	public int GyroHorizonScheme;

	public int GyroSideLinesNum;

	public Transform GyroGround;

	[Space(5f)]
	public UIWidget PitchAngIcon;

	public Transform VectorIcon;

	private AircraftPhysics aircraft;

	private string specialCharTape;

	private float maxValSpeedTape;

	private float factorSpeedTape;

	private float prevSpeedConversionFactor;

	private float maxValAltTape;

	private float factorAltTape;

	private float prevAltConversionFactor;

	private float maxValGyroTape;

	private float factorGyroTape;

	private float maxDispGyroGround;

	private string charSequenceGyroTapePlus;

	private string charSequenceGyroTapeMinus;

	private string charSequenceGyroHorizon;

	public override void ExplicitInit(PhysSystem physSystem)
	{
	}

	private void Update()
	{
	}

	private void UpdateSpeedDisplay()
	{
	}

	private void UpdateAltDisplay()
	{
	}

	private void UpdateGyroDisplay()
	{
	}

	private void AppendGyroTextLine(int iVal, bool lastOne = false)
	{
	}

	protected virtual void UpdateHeadingDisplay()
	{
	}
}
