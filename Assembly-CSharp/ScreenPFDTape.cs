using UnityEngine;

public class ScreenPFDTape : ScreenPFD
{
	[Space(5f)]
	public UILabel HeadingTape;

	public UILabel[] HeadingValLabels;

	public float HeadingTapeMaxMoveIntervals;

	public int HeadingTapeValPerInterval;

	private float maxValHeadingTape;

	private float factorHeadingTape;

	public override void ExplicitInit(PhysSystem physSystem)
	{
	}

	protected override void UpdateHeadingDisplay()
	{
	}
}
