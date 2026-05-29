using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Button Message")]
public class UIButtonMessage : MonoBehaviour
{
	public enum Trigger
	{
		OnClick = 0,
		OnMouseOver = 1,
		OnMouseOut = 2,
		OnPress = 3,
		OnRelease = 4,
		OnDoubleClick = 5,
		OnPressAndRelease = 6,
		Unknown = 7
	}

	private sealed class RecordedOperation
	{
		public int IdTypeOperation;

		public GameObject IssuerObject;

		public Trigger TriggerType;

		public RecordedOperation(GameObject issuerObject, bool isPressed)
		{
		}

		public void SetPressStatus(bool isPressed)
		{
		}
	}

	private static readonly List<RecordedOperation> PressAndReleaseRecords;

	public GameObject target;

	public string functionName;

	public Trigger trigger;

	public bool includeChildren;

	private bool mStarted;

	private bool mHighlighted;

	public static int NumPressAndReleaseRecords => 0;

	private static void AddPressAndReleaseRecord(GameObject issuerObject, bool isPressed)
	{
	}

	public static void RemovePressAndReleaseRecord(GameObject issuerObject)
	{
	}

	public static void ClearPressAndReleaseRecords()
	{
	}

	public static Trigger GetPressAndReleaseState(GameObject issuerObject, int idTypeOperation)
	{
		return default(Trigger);
	}

	private static RecordedOperation FindPressAndReleaseRecord(GameObject issuerObject)
	{
		return null;
	}

	private static RecordedOperation FindPressAndReleaseRecord(int IdTypeOperation)
	{
		return null;
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnHover(bool isOver)
	{
	}

	private void OnPress(bool isPressed)
	{
	}

	public void Click()
	{
	}

	private void OnClick()
	{
	}

	private void OnDoubleClick()
	{
	}

	private void Send()
	{
	}
}
