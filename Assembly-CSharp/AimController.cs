using System;
using UnityEngine;

public class AimController : ExplicitInitBehaviour, IDamageReceiver
{
	public enum AimType
	{
		Simple = 0,
		MaintainDirection = 1,
		MaintainPoint = 2,
		MaintainObjectLock = 3
	}

	[Serializable]
	public sealed class Mode
	{
		public CamPivot[] Pivots;

		public float MinTraverseAngle;

		public float MaxTraverseAngle;

		public float DefaultTraverseAngle;

		public float MinElevationAngle;

		public float MaxElevationAngle;

		public float DefaultElevationAngle;

		public float MaxMagnification;

		public float MinZoomRotFactor;

		public float MaxZoomRotFactor;

		public float DefaultZoomLevel;

		[Space(4f)]
		public Damageable.DamageType DmgType;

		public CamPivot.Grouping Group => default(CamPivot.Grouping);

		public bool Is360 => false;
	}

	[Space(5f)]
	public Mode[] Modes;

	[Space(5f)]
	public AimPoint AimPoint;

	public AimType AimMode;

	public float DistMaintainPoint;

	public float ZoomRateMouse;

	protected Mode crtMode;

	protected CamViews views;

	protected FollowCams cams;

	protected MarkersDisplay markersDisplay;

	protected float crtZoomLevel;

	protected float nextZoomLevel;

	protected float crtTraverseAngle;

	protected float nextTraverseAngle;

	protected float crtElevationAngle;

	protected float nextElevationAngle;

	protected bool is360;

	public bool IsOn => false;

	public bool IsBroken { get; private set; }

	public float NextZoomLevel => 0f;

	public float NextTraverseNormalized => 0f;

	public float NextElevationNormalized => 0f;

	public override void ExplicitInit()
	{
	}

	protected virtual void Start()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public virtual void SetCurrentAimMode(CamPivot.Grouping modeGroup, MarkersDisplay markersDisplay)
	{
	}

	protected virtual void FinishCurrentAimMode()
	{
	}

	protected virtual void Update()
	{
	}

	protected virtual void SetCrtPivotAimZoom(bool reset = false)
	{
	}

	protected virtual void RepositionAimPoint()
	{
	}

	protected virtual void AddAimPointMarkers(MarkersDisplay markersDisplay)
	{
	}

	protected virtual void RemoveAimPointMarkers()
	{
	}

	private void OnPaning(AxSimpleDrag.DragData dragData)
	{
	}

	private void ReceiveZoomCamInput(Vector2 input)
	{
	}

	public void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}

	public bool HasReceivedDamage(Damageable.DamageData dmgData)
	{
		return false;
	}
}
