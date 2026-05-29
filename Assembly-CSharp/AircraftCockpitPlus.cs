using System;
using UnityEngine;

public class AircraftCockpitPlus : AircraftCockpit
{
	public enum InstrDialType
	{
		Altitude = 0,
		Speed = 1,
		Flaps = 20
	}

	[Serializable]
	public sealed class InstrDial
	{
		public InstrDialType DialType;

		public UILabel NumericLabel;

		public Transform Needle;

		public float ValuePerFullNeedleTurn;

		public Useful.UnitsStandard Unit;

		private float toNeedleAngle;

		public void Init()
		{
		}

		public void Update(AircraftPhysics aircraft)
		{
		}
	}

	[Space(8f)]
	public Transform[] GyroSpheres;

	[Space(5f)]
	public InstrDial[] Dials;

	public override void ExplicitInit()
	{
	}

	protected override void Update()
	{
	}
}
