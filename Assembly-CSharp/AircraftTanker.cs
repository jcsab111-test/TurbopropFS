using System;
using System.Collections.Generic;
using UnityEngine;

public class AircraftTanker : FuelSupplier, IDamageReceiver
{
	[Serializable]
	public sealed class RefuelingPod
	{
		public Transform Drogue;

		public MeshFilter ProceduralHose;

		[HideInInspector]
		public float DroguePosX;

		[HideInInspector]
		public AircraftFuelSystem FuelReceiver;

		private int defaultDrogueLayer;

		private int defaultHoseLayer;

		public bool IsStowed => false;

		public void Init(AircraftTanker airTanker)
		{
		}

		public void DestroyProceduralHose()
		{
		}

		public void Stow(AircraftTanker airTanker)
		{
		}

		public void UnStow()
		{
		}

		public void RefreshPos(Vector3 pos)
		{
		}

		public void RefreshPosAndScale(Vector3 pos, Vector3 scale)
		{
		}

		public bool RefreshConnection(AircraftTanker airTanker)
		{
			return false;
		}

		public bool IsWithinLimits(AircraftTanker airTanker)
		{
			return false;
		}

		public Vector3 GetStowedPos(AircraftTanker airTanker)
		{
			return default(Vector3);
		}

		public Vector3 GetDeployedPos(AircraftTanker airTanker)
		{
			return default(Vector3);
		}

		public Vector3 GetHoseSectionPodSide(AircraftTanker airTanker)
		{
			return default(Vector3);
		}

		public Vector3 GetHoseSectionDrogueSideWS(AircraftTanker airTanker)
		{
			return default(Vector3);
		}

		public bool CheckWrecked()
		{
			return false;
		}
	}

	[Space(5f)]
	public Transform PodsParent;

	public List<RefuelingPod> Pods;

	[Space(4f)]
	public Vector3 StowedDroguesPos;

	public Vector3 DeployedDroguesPos;

	public float StowedDroguesScaleXY;

	public float DeployDroguesDistRescale;

	public float SpeedDeployDrogues;

	[Space(5f)]
	public float ToleranceZ;

	public float ToleranceSideUp;

	public float LimitZ;

	public float LimitDown;

	public float LimitLateral;

	[Space(5f)]
	public Transform SectionProcHose;

	[Space(3f)]
	public Vector2 UVProceduralHose;

	public float RadProceduralHose;

	public float PodHoseSectionZOffset;

	public float DrogueHoseSectionZOffset;

	public Transform[] LocatorsSectionsProcHose;

	private float fullDeployedDistInv;

	private float distStartRescaleNormalized;

	private float distEndRescaleNormalized;

	private float limitLateralSqInv;

	private int numSections;

	private static Vector3[] VertsSectionProceduralHose;

	private static Vector3[] NormsSectionProceduralHose;

	private const int NumVertsPerSection = 6;

	private const float RadiusDrogue = 0.42f;

	public AircraftPhysics AircraftPhys => null;

	public bool IsFullyDestroyed => false;

	public override bool IsAbleToTransferFuel => false;

	public override void ExplicitInit()
	{
	}

	private void OnDestroy()
	{
	}

	public override void PrepTransferFuelToNearest()
	{
	}

	public override void ExecuteFuelTransfer()
	{
	}

	public override void StopFuelTransfer(bool immediate)
	{
	}

	public override bool PrepTransferFuelTo(FuelSystem fuelReceiver)
	{
		return false;
	}

	private void FillProceduralHoseMesh(MeshFilter proceduralHose, Vector3 hoseFixedSectionLocalPos)
	{
	}

	private void FillHoseSections(MeshFilter proceduralHose, Vector3[] vertices, Vector3[] normals)
	{
	}

	public void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
