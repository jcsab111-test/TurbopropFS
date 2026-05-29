using UnityEngine;

[RequireComponent(typeof(MapDisplay))]
public class MapInteract : MonoBehaviour
{
	[Space(5f)]
	public MapDisplay Map;

	public float MinZoom;

	public float MaxZoom;

	public float FocusZoom;

	public float ZoomRate;

	[Space(5f)]
	public UILabel FocusPlayerLabel;

	public UIButton FocusMarkerBttn;

	public UIButton FocusOtherBttn;

	[Space(5f)]
	public UIButton RemMarkerBttn;

	public UIButton SetLndgRunwayBttn;

	public UIButton RemLndgRunwayBttn;

	public UIButton AddPointBttn;

	public UIButton RemCrtPointBttn;

	public UIButton PrevCrtPointBttn;

	public UIButton NextCrtPointBttn;

	public UILabel CrtPointLabel;

	public UILabel MoveCrtPointInfoLabel;

	private Mission mission;

	private int setItem;

	private int crtIdxCP;

	private int idxFocusIsland;

	private int idxFocusOther;

	private static readonly string FocusOn;

	private static readonly string FocusAircraft;

	private static readonly string FocusVehicle;

	private static readonly string FocusPerson;

	public void ResetThis(Mission mission, int numOther)
	{
	}

	public void UpdateMouseZoom()
	{
	}

	private void OnFocusControllable()
	{
	}

	private void OnFocusIsland()
	{
	}

	private void OnFocusMarker()
	{
	}

	private void OnFocusOther()
	{
	}

	private void OnSetMarker(int val)
	{
	}

	private void OnRemoveMarker()
	{
	}

	private void OnSetLandingRunway(int val)
	{
	}

	private void OnRemoveLandingRunway()
	{
	}

	private void OnAddPoint(int val)
	{
	}

	private void OnRemoveCrtPoint()
	{
	}

	private void OnPrevCrtPoint()
	{
	}

	private void OnNextCrtPoint()
	{
	}

	private void OnCrtPointPaning(AxSimpleDrag.DragData dragData)
	{
	}

	private void RefreshCrtPointElements(bool reset = false)
	{
	}

	private void OnPaning(AxSimpleDrag.DragData dragData)
	{
	}
}
