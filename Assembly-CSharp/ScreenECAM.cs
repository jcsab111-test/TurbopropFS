using System;
using UnityEngine;

public class ScreenECAM : ScreenCockpit
{
	[Serializable]
	public sealed class EngineDisplayParams
	{
		public Transform PowerNeedle;

		public UILabel PowerLabel;

		public UISprite PowerBackDial;

		[Space(4f)]
		public Transform NPRPMNeedle;

		public UILabel NPRPMLabel;

		[Space(4f)]
		public Transform TempNeedle;

		public UILabel TempLabel;

		[HideInInspector]
		public float CrtTemperature;
	}

	[Space(5f)]
	public EngineDisplayParams[] EnginesDispPrms;

	[Space(5f)]
	public float PowerNeedleIdleAngle;

	public float PowerNeedleFullAngle;

	public float NPRMPNeedleMinAngle;

	public float NPRMPNeedleMaxAngle;

	public float TempNeedleMinAngle;

	public float TempNeedleMaxAngle;

	[Space(5f)]
	public float PowerIdle;

	public float PowerFull;

	public float NPRPMIdle;

	public float NPRPMFull;

	public float IdleTemperature;

	public float FullTemperature;

	public float LerpTemperature;

	[Space(5f)]
	public bool DiffVisWhenOff;

	public Color ONColor;

	public Color OFFColor;

	[Space(5f)]
	public Transform Flaps;

	private AircraftPhysics aircraft;

	private float ambientTemperature;

	private float powerFullInv;

	private float nprpmFullInv;

	public override void ExplicitInit(PhysSystem physSystem)
	{
	}

	private void Update()
	{
	}
}
