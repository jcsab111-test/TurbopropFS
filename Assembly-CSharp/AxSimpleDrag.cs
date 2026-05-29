using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Ax Simple Drag")]
public class AxSimpleDrag : IgnoreTimeScale
{
	public enum DragFlag
	{
		Ended = 0,
		EndedBrief = 1,
		EndedReset = 2,
		Normal = 3,
		Pinch = 4,
		Pressed = 5
	}

	public struct DragData
	{
		public float OffsetX;

		public float OffsetY;

		public float DeltaX;

		public float DeltaY;

		public DragFlag Flag;

		public DragData(float offX, float offY, float dx, float dy, DragFlag flag)
		{
			OffsetX = 0f;
			OffsetY = 0f;
			DeltaX = 0f;
			DeltaY = 0f;
			Flag = default(DragFlag);
		}

		public DragData(DragFlag flag)
		{
			OffsetX = 0f;
			OffsetY = 0f;
			DeltaX = 0f;
			DeltaY = 0f;
			Flag = default(DragFlag);
		}
	}

	public Useful.EventReceivers Receiver;

	public bool SendPressedEvent;

	private int touchID;

	private int pinchID;

	private bool isPressed;

	private int isPinchedFlag;

	private Vector2 origin;

	private float screenWidthInv;

	private float screenHeightInv;

	private float screenAspect;

	private float crtPinchDist;

	private bool IsPinched
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected override void OnEnable()
	{
	}

	private void OnPress(bool pressed)
	{
	}

	private void OnDrag(Vector2 delta)
	{
	}

	private void OnClick()
	{
	}

	private void OnDoubleClick()
	{
	}
}
