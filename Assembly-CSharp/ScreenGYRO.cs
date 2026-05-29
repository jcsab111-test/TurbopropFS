using UnityEngine;

public class ScreenGYRO : ScreenCockpit
{
	[Space(5f)]
	public Transform Gyro;

	public UILabel GyroTape;

	public float GyroTapeMaxMoveIntervals;

	public int GyroTapeValPerInterval;

	public int GyroTapeTextMidLineIdx;

	public Transform GyroGround;

	private AircraftPhysics aircraft;

	private string specialCharTape;

	private float maxValGyroTape;

	private float factorGyroTape;

	private float maxDispGyroGround;

	private string charSequenceLines;

	private string charSequenceInterLines;

	private string charSequenceGyroHorizon;

	public override void ExplicitInit(PhysSystem physSystem)
	{
	}

	private void Update()
	{
	}

	private void AppendGyroTextLine(int iVal, bool lastOne = false)
	{
	}
}
