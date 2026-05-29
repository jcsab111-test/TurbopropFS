using System;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Ax Joystick")]
public class AxJoystick : IgnoreTimeScale
{
	[Serializable]
	public class DrivenThumb
	{
		public Transform Trans;

		public bool Active;
	}

	public enum ResetOnRelease
	{
		None = 0,
		XAxis = 1,
		YAxis = 2,
		Both = 3
	}

	public Transform thumb;

	public float thumbPaddingX;

	public float thumbPaddingY;

	public DrivenThumb[] drivenThumbs;

	public float drivenThumbsDelta;

	[Space(4f)]
	public bool xAxis;

	public bool yAxis;

	public ResetOnRelease resetOnRelease;

	public float exponentialCoef;

	public GameObject eventReceiver;

	public string functionName;

	private Plane intersPlane;

	private bool isPressed;

	private int touchID;

	private Vector3 originalThumbPosRelative;

	private Vector2 minBoundsRelative;

	private Vector2 maxBoundsRelative;

	private Vector2 factorNormalize;

	private bool hasDrivenThumbs;

	private const int InitialFlag = 9999999;

	private const int DummyFlag = 9999998;

	public bool IsPressed => false;

	private Vector3 OriginalThumbPos => default(Vector3);

	private float OriginalThumbPosX => 0f;

	private float OriginalThumbPosY => 0f;

	private float MinBoundsX => 0f;

	private float MinBoundsY => 0f;

	private float MaxBoundsX => 0f;

	private float MaxBoundsY => 0f;

	public void ResetThumbPos()
	{
	}

	public void SetAlpha(float alpha)
	{
	}

	public void SetAxis(bool xAxis, bool yAxis)
	{
	}

	private void ComputeOriginalValues()
	{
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

	private void SetTargetPosition(ResetOnRelease reset = ResetOnRelease.None)
	{
	}

	public void CalculateAndSetThumbPos(float valX, float valY, bool sendMessage = false)
	{
	}

	private void Update()
	{
	}
}
