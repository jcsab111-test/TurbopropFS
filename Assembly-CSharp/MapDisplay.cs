using UnityEngine;

public class MapDisplay : MonoBehaviour
{
	public Transform ContainerZoom;

	public Transform ContainerMove;

	public float ScaleFactor;

	[Space(5f)]
	public GameObject PrefabAircraft;

	public GameObject PrefabVehicle;

	public GameObject PrefabShip;

	public GameObject PrefabMissile;

	public GameObject PrefabPerson;

	public GameObject PrefabCheckpoint;

	public GameObject PrefabRunwayDir;

	public GameObject PrefabHighlight;

	public GameObject PrefabExclZone;

	[Space(5f)]
	public MapInteract Interact;

	public Transform Compass;

	public Transform Direction;

	public Transform DirToMarker;

	public Transform[] DistScales;

	[Space(5f)]
	public int widgetsDepthOffset;

	private WorldContainer world;

	private Mission mission;

	private GameObject[] prefabs;

	private ArrayR<MapItem> items;

	private MapItemCheckpoint markerItem;

	private float dirToMarkerLength;

	private MarkersDisplay markDisplay;

	private int markerUniqueId;

	private MapItemPathPoint runwayDirItem;

	private MapItem cpHighlightItem;

	private int prevLastSpawnRefreshIdx;

	private int prevOperationRefreshRemCP;

	private int prevOperationRefreshSetCP;

	private bool firstFocusOnNewMission;

	private const float IntersectRadiusCheckpoint = 1000f;

	private const float MinYAboveGndCheckpoint = 100f;

	private const float MinSqDistBetweenCheckpoints = 62500f;

	private readonly Vector2[] SpeedZoomGraphAircraft;

	public float CrtZoom => 0f;

	public void ActivateDeactivate(bool activate)
	{
	}

	private void InitTrafficMapItemPrefabs()
	{
	}

	private void Update()
	{
	}

	public void Zoom(float ox, float oy, float crtZoom, float nextZoom)
	{
	}

	public void ZoomBy(float ox, float oy, float ratio, float minZoom, float maxZoom)
	{
	}

	public void MoveWith(float dx, float dy)
	{
	}

	public void ResetScalePos()
	{
	}

	public void Focus(Vector3 posWS, float newZoom = -1f)
	{
	}

	public void FocusIsland(ref int idxIsland)
	{
	}

	public void FocusMarker(float zoom)
	{
	}

	public void FocusOther(ref int idxOther, float zoom)
	{
	}

	private Vector3 ConvertToWS(float scrX, float scrY, float raycastRad = -1f)
	{
		return default(Vector3);
	}

	private Vector3 ConvertToWS(Vector3 posWS, float scrDeltaX, float scrDeltaY, float raycastRad = -1f)
	{
		return default(Vector3);
	}

	private Vector3 IntersectEnviro(Vector3 posWS, float raycastRad)
	{
		return default(Vector3);
	}

	private void RefreshCompass()
	{
	}

	public void RefreshMarker(bool visible, float scrX = float.MinValue, float scrY = float.MinValue)
	{
	}

	public bool RefreshLanding(bool set, float scrX = float.MinValue, float scrY = float.MinValue)
	{
		return false;
	}

	public bool RefreshCP(int idxCP, int rem0Set1Mov2, float scrX = float.MinValue, float scrY = float.MinValue)
	{
		return false;
	}

	private bool ValidCPLocation(Vector3 loc, Transform transCP = null)
	{
		return false;
	}

	public void RefreshCrtCPHighlight(int idxCP)
	{
	}
}
