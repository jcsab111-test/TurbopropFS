using UnityEngine;

public class ScreenDTC : ScreenCockpit
{
	private sealed class MissileItem
	{
		public MissilePhysics Phys;

		public UISprite Sprite;

		public bool ToDisplayFlag;

		public MissileItem(GameObject prefab, MissilePhysics missilePhysics, ScreenDTC screenDTC)
		{
		}

		public void DestroySprite()
		{
		}

		public void SetSpritePosRot(float x, float y, float rot)
		{
		}
	}

	public UILabel TitleLabel;

	[Space(5f)]
	public UILabel StatusLabel;

	public UILabel SpeedLabel;

	public UILabel DistanceLabel;

	public UILabel EstimatedTimeLabel;

	public UILabel TrackingQualLabel;

	public UILabel TypeMissileLabel;

	public GameObject FrameTracking;

	[Space(5f)]
	public Transform DisplayContainer;

	public float MaxRangeMeters;

	public float MaxRangePixels;

	public float AngleMaxRange;

	public float AngleCenter;

	public Transform LockedOnTriangleIcon;

	public GameObject MissileItemPrefab;

	[Space(3f)]
	public GameObject NotchLines;

	[Space(3f)]
	public UILabel[] RangeLabels;

	[Space(5f)]
	public UILabel CamTrackingLabel;

	private MissileDetector missileDetector;

	private ArrayR<MissileItem> missileItems;

	private float maxRangeMetersInv;

	private float cosineMaxRange;

	private float cosineCenter;

	private bool lockedOnCleared;

	public override void ExplicitInit(PhysSystem physSystem)
	{
	}

	protected override void ExecuteOnEnable()
	{
	}

	protected override void ExecuteOnDisable()
	{
	}

	private void LateUpdate()
	{
	}

	private void UpdateDisplayedItems()
	{
	}

	private bool UpdateItem(MissileItem missileItem, Vector3 posDTC, Vector3 fwdDTC, Vector3 rightDTC)
	{
		return false;
	}

	private void UpdateLockedOnItem()
	{
	}

	private void ClearLockedOn()
	{
	}

	private void RefreshCameraTrackingLabel()
	{
	}

	private void OnMissileCamera()
	{
	}
}
