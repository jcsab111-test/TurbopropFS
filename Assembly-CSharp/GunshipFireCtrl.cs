using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class GunshipFireCtrl : AimController
{
	public sealed class WeaponData
	{
		public Gun Gun;

		public WeaponData(Gun gun)
		{
		}
	}

	public enum GunTransitionState
	{
		Normal = 0,
		Forward = 1,
		PrepAnglesToForward = 2,
		PrepAnimToForward = 3,
		ToForward = 4,
		PrepAnglesToNormal = 5,
		PrepAnimToNormal = 6,
		ToNormal = 7
	}

	[Serializable]
	public sealed class GunForwardTransition
	{
		public Turret TurretNormal;

		public Turret TurretForward;

		[Space(5f)]
		public float ToForwardTraverseAngle;

		public float ToForwardElevationAngle;

		[Space(5f)]
		public float ToNormalTraverseAngle;

		public float ToNormalElevationAngle;

		[Space(5f)]
		public string AnimClip;

		public int AnimLayer;

		[Space(5f)]
		public float SwapMeshCurvesAtTraverseAngle;

		private Animation ownAnimation;

		private AnimationState animState;

		public GunTransitionState State { get; private set; }

		public void Init(Animation ownAnimation)
		{
		}

		public void StartTransition(bool toForward)
		{
		}

		public void UpdateTransition(float dt)
		{
		}
	}

	[Space(5f)]
	public Turret[] Turrets;

	public AimPoint[] TurretsAimPoints;

	public GunForwardTransition GunFwdTransition;

	[Space(5f)]
	public AimPoint OrbitMarker;

	public APOrbitParams OrbitParams;

	public float RollAngleInOrbit;

	[Space(5f)]
	public float DistClearOwnColliders;

	public GameObject[] IgnoreOwnColliders;

	[HideInInspector]
	public List<WeaponData> WeaponsData;

	private int crtWeaponIdx;

	private AircraftAIInput aiInput;

	private AmmoTargetsManager ammoTargetsMng;

	private Vector3? currentOrbitPivotWC;

	private Vector3? possibleOrbitPivotWC;

	private float maxRaycastDistance;

	public bool IsInOrbit => false;

	public bool CanOrbit => false;

	public bool IsGunFwdInTransition => false;

	public override void ExplicitInit()
	{
	}

	protected override void OnDestroy()
	{
	}

	public override void SetCurrentAimMode(CamPivot.Grouping modeGroup, MarkersDisplay markersDisplay)
	{
	}

	protected override void FinishCurrentAimMode()
	{
	}

	protected override void Update()
	{
	}

	protected override void SetCrtPivotAimZoom(bool reset = false)
	{
	}

	protected override void AddAimPointMarkers(MarkersDisplay markersDisplay)
	{
	}

	protected override void RemoveAimPointMarkers()
	{
	}

	private void ReceiveFire01Input(GameObject buttonObject)
	{
	}

	private void ReceiveFire02Input(GameObject buttonObject)
	{
	}

	private void ReceiveFire03Input(GameObject buttonObject)
	{
	}

	private void ReceiveFireInput(int idxInput, GameObject buttonObject)
	{
	}

	private void ReceiveFwdGunAimInput(Vector2 input)
	{
	}

	private void ReceiveSetLinearInput()
	{
	}

	private void ReceiveSetOrbitInput()
	{
	}

	private void CancelOrbit()
	{
	}
}
