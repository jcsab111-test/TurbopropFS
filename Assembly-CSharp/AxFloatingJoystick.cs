using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Ax Floating Joystick")]
public class AxFloatingJoystick : IgnoreTimeScale
{
	public Vector2 maxDisplacement;

	public float exponentialCoef;

	[Space(5f)]
	public GameObject eventReceiver;

	public string functionName;

	[Space(5f)]
	public Transform thumbSprite;

	public Transform arrowSprite;

	public float thumbRadius;

	public float arrowMinLength;

	private Vector3 pressPos;

	private Plane intersPlane;

	private bool isPressed;

	private int touchID;

	private float maxDx;

	private float maxDy;

	private Vector2 factorNormalize;

	private float arrowScaleFactor;

	private const int InitialFlag = 9999999;

	private void ComputeParameters()
	{
	}

	protected override void OnEnable()
	{
	}

	public void ShowHideSprites(bool show)
	{
	}

	private void OnPress(bool pressed)
	{
	}

	private void OnDrag(Vector2 delta)
	{
	}

	private void SetTargetPosition(bool reset = false)
	{
	}
}
