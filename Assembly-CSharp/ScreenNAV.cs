using UnityEngine;

public class ScreenNAV : ScreenCockpit
{
	[Space(5f)]
	public Transform HeadingScale;

	public Transform HeadingDashedLines;

	public UILabel[] HeadingValLabels;

	public float HeadingScaleMaxMoveIntervals;

	public int HeadingScaleValPerInterval;

	[Space(5f)]
	public UILabel CrtHeadingLabel;

	[Space(5f)]
	public float ItemsScale;

	public float ItemsOffsetY;

	public GameObject PrefabAircraft;

	public GameObject PrefabVehicle;

	public GameObject PrefabShip;

	public GameObject PrefabCheckpoint;

	public GameObject PrefabRunway;

	private AircraftPhysics aircraft;

	private float maxValHeadingTape;

	private float factorHeadingTape;

	private Mission mission;

	private GameObject[] prefabs;

	private ArrayR<MapItem> items;

	private float crtZoom;

	private int prevLastSpawnRefreshIdx;

	private int prevOperationRefreshRemCP;

	private int prevOperationRefreshSetCP;

	private const float AngleMultipleOf = 10f;

	private const float AngleMultipleOfInv = 0.1f;

	public override void ExplicitInit(PhysSystem physSystem)
	{
	}

	protected override void ExecuteOnEnable()
	{
	}

	protected override void ExecuteOnDisable()
	{
	}

	private void Update()
	{
	}

	private void UpdateHeading()
	{
	}

	private void UpdateItems()
	{
	}
}
