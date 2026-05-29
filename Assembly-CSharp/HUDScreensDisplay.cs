using UnityEngine;

public class HUDScreensDisplay : MonoBehaviour
{
	[Space(5f)]
	public string[] AircraftScreensPrefabsNames;

	[Space(4f)]
	public string[] VehicleScreensPrefabsNames;

	[Space(4f)]
	public string[] PersonScreensPrefabsNames;

	[Space(5f)]
	public Transform Pivot;

	[Space(5f)]
	public UIWidget[] ScreensMarkers;

	public int ScreensDragIncrementSize;

	private ScreenCockpit[] screens;

	private int numScreens;

	private readonly int[] crtScreensIndices;

	private int prevScreenIdx;

	private float timerSwitch;

	private int crtPhysSystemIdx;

	private float dragDxPile;

	public ScreenCockpit CrtScreen => null;

	private int CrtScreenIdx
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public void LinkToPhysSystem(PhysSystem physSystem, PanelGame gamePanel)
	{
	}

	public void PrepSwitchToScreen(int idx)
	{
	}

	private void SwitchToScreen(int idx)
	{
	}

	public void SwitchToScreen<T>(float time = 0f) where T : ScreenCockpit
	{
	}

	public T FindScreen<T>() where T : ScreenCockpit
	{
		return null;
	}

	private void Update()
	{
	}

	private void OnChooseScreen(AxSimpleDrag.DragData dragData)
	{
	}
}
