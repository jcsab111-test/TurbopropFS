using System.Text;
using UnityEngine;

public abstract class HeadsUpDisplayBase : MonoBehaviour
{
	[Space(5f)]
	public GameObject HUDContainer;

	public bool IsAircraftComponent;

	[Space(5f)]
	public UILabel GyroTape;

	public float GyroTapeMaxMoveIntervals;

	public int GyroTapeValPerInterval;

	public int GyroTapeTextMidLineIdx;

	public int GyroSpaceEmptyLines;

	public UILabel GyroFivePlus;

	public UILabel GyroFiveMinus;

	public int GyroHorizonLineVisualType;

	[Space(2f)]
	public Transform BankAngleIcon;

	public Transform BankAngleRuler;

	[Space(5f)]
	public Transform PitchAngIcon;

	public Transform VectorIcon;

	[Space(5f)]
	public GameObject DistGndItem;

	public UILabel DistGndLabel;

	[Space(5f)]
	public UILabel GFactor;

	public int GFactorVisualType;

	protected AircraftPhysics aircraft;

	protected string specialCharTape;

	protected StringBuilder sb;

	protected float maxValGyroTape;

	protected float factorGyroTape;

	protected string charSequenceGyroTapePlus;

	protected string charSequenceGyroTapeMinus;

	protected string charSequenceGyroHorizon;

	protected bool isStarted;

	protected virtual void Start()
	{
	}

	protected abstract string GetSpecialCharacter();

	public void SetActiveContainer(bool active)
	{
	}

	public virtual void LinkToAircraft(AircraftPhysics aircraft)
	{
	}

	public virtual void SetGyroParams(float gyroTapeMaxMoveIntervals, int gyroTapeValPerInterval, int gyroTapeTextMidLineIdx, float compassClipFactor = 1f)
	{
	}

	private void Update()
	{
	}

	protected abstract void UpdateSpeedDisplay();

	protected abstract void UpdateAltDisplay();

	protected void UpdateGyroDisplay()
	{
	}

	private void AppendGyroTextLine(int iVal, bool lastOne = false)
	{
	}

	protected virtual void UpdateCompassDisplay()
	{
	}

	protected virtual void UpdateMiscDisplay()
	{
	}
}
