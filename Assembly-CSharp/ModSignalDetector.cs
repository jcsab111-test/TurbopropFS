using UnityEngine;

public class ModSignalDetector : ModMission
{
	public float TimeCheckRange;

	public float TimeCheckRangeClose;

	public float CloseRange;

	public float FoundRange;

	public float FoundAltitude;

	[Space(5f)]
	public GameObject PrefabDetectorUI;

	public string NameRangeLabel;

	public string NameBeepSprite;

	[Space(5f)]
	public AudioClip BeepClip;

	[Range(0f, 1f)]
	public float BeepVolume;

	[Range(0f, 0.7f)]
	public float BeepPitchVariation;

	private Mission mission;

	private AircraftPhysics aircraft;

	private Transform targetSignal;

	private PanelGame gamePanel;

	private GameObject detectorUI;

	private UILabel rangeLabel;

	private UISprite beepSprite;

	private AudioSource beepSource;

	private float lastDist;

	private float checkTimer;

	private float beepTimer;

	public override void PrepareBeforeMission(Mission mission, Mission.MsObj mo)
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}
}
