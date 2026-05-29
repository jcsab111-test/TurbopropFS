using System;
using UnityEngine;

public class Turret : MonoBehaviour
{
	[Serializable]
	public sealed class AmmoCurve
	{
		public float AngleTraverse;

		public float AngleElevation;

		public Vector3[] SectionVectors;

		private float lerpFactor;

		public void EditorSetSectionVectors(Mesh referenceMesh)
		{
		}

		public void SetLerpFactors(float crtAngTraverse, float crtAngElevation, float totalTraverse, float totalElevation)
		{
		}

		public Vector3 GetWeightedSectionVector(int idx)
		{
			return default(Vector3);
		}
	}

	public Gun[] Guns;

	[Space(6f)]
	public Transform Base;

	public float BaseAngularSpeed;

	public float BaseMinTraverse;

	public float BaseMaxTraverse;

	[Space(6f)]
	public Transform Barrel;

	public float BarrelAngularSpeed;

	public float BarrelMinElevation;

	public float BarrelMaxElevation;

	public float BarrelOffsetY;

	[Range(0.1f, 3f)]
	[Space(6f)]
	public float ToleranceFire;

	[Range(0.1f, 2f)]
	public float CorrectionBelowAngle;

	[Range(0.2f, 1f)]
	public float RotationLerpFactor;

	[Space(6f)]
	public MeshFilter MeshAmmoCurve;

	public AmmoCurve[] AmmoCurves;

	public Vector3[] SectionVectorsBarrel;

	public Vector3[] SectionVectorsPlatform;

	public float SectionLongHalfDim;

	public float SectionSmallHalfDim;

	public float SectionUMin;

	public float SectionUMax;

	public float SectionVMin;

	public float SectionVMax;

	[Space(8f)]
	public Transform CrtTarget;

	public bool EstimateTargetPos;

	public int IsOnTarget;

	private int crtGunIdx;

	private Vector3 minTraverseVec;

	private Vector3 maxTraverseVec;

	private Vector3 sideTraverseVec;

	private Vector3 minElevationVec;

	private Vector3 maxElevationVec;

	private Vector3 sideElevationVec;

	private Vector3 defaultAimAhead;

	private float toleranceFireSq;

	private Vector3[] tempSections;

	private float[] tempDistances;

	private float prevTraverse;

	private float prevElevation;

	public int CrtGunIdx
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Gun CrtGun => null;

	public Vector3 OwnSpeedOffset { get; private set; }

	public float CrtTraverseAngle => 0f;

	public float CrtElevationAngle => 0f;

	private void Start()
	{
	}

	public void ExplicitUpdate()
	{
	}

	public bool RotateTurretToward(float traverseAngle, float elevationAngle, float dt)
	{
		return false;
	}

	private void LateUpdate()
	{
	}

	private void RotateTurretPart(Transform part, Vector3 posTarget, float deltaRadians, Useful.ElemName axis, Vector3 minLim, Vector3 maxLim, Vector3 sideVec)
	{
	}

	private Vector2 To2D(Vector3 vec, Useful.ElemName axis)
	{
		return default(Vector2);
	}

	public void BlendAmmoCurves()
	{
	}

	public void EditorConstructStaticSection(bool barrel, Vector3[] points)
	{
	}
}
