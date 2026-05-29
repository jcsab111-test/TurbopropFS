using UnityEngine;

public class SubModuleSignalDetector : SubModuleUI
{
	public GameObject DetectorUI;

	[Space(4f)]
	public UILabel RangeLabel;

	public UISprite BeepSprite;

	[Space(4f)]
	public UILabel[] SignalsNumLabel;

	public UILabel[] SignalsNameLabel;

	[Space(4f)]
	public UILabel ChosenSignalTypeLabel;

	public UILabel ChosenSignalLocLabel;

	public UISprite ChosenSignalFrameSprite;

	[Space(4f)]
	public int RollerIncrementSize;

	[Space(6f)]
	public float TimeCheckRange;

	public float TimeCheckRangeClose;

	public float CloseRange;

	public float FoundRange;

	public float FoundHeightDif;

	[Space(6f)]
	public AudioClip BeepClip;

	[Range(0f, 1f)]
	public float BeepVolume;

	[Range(0f, 0.7f)]
	public float BeepPitchVariation;

	private TrafficManager trafficMng;

	private ModuleAircraftCommonUI moduleAircraft;

	private SignalDetector detector;

	private int chosenSignalIdxArray;

	private TrafficManager.SignalEmitter chosenSignal;

	private TrafficManager.SignalEmitter[] arrayEmitters;

	private float rollerDyPile;

	private AudioSource beepSource;

	private float lastDist;

	private float checkTimer;

	private float beepTimer;

	public override void SubLinkTo(ModuleGameUI module, bool enable = true)
	{
	}

	public override void UpdateUI()
	{
	}

	private void ActivateDeactivateDetector(bool activate)
	{
	}

	private void MarkUnmarkSignal(bool mark)
	{
	}

	private void ChangeIndicators(string text, int typeColor = 0, float beepPitch = 0f)
	{
	}

	private void RefreshSignalsInTheList(bool chosenOnly = false)
	{
	}

	private void OnToggleSignalDetector()
	{
	}

	private void OnCloseSignalDetector()
	{
	}

	private void OnChooseSignal(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnResetSignal()
	{
	}
}
