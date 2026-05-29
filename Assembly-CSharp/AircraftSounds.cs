using UnityEngine;

public class AircraftSounds : ExplicitInitBehaviour
{
	public AudioClip EngineClip;

	[Range(0f, 1f)]
	public float EngineVolume;

	public float EngineVolumeMinDist;

	public float EngineVolumeMaxDist;

	public float EngineMinThrottlePitch;

	public float EngineMaxThrottlePitch;

	public float EngineIdleVolumeFraction;

	[Space(6f)]
	public AudioClip EngineClip2;

	[Range(0f, 1f)]
	public float EngineVolume2;

	public float EngineVolumeMinDist2;

	public float EngineVolumeMaxDist2;

	public float EngineMinThrottlePitch2;

	public float EngineMaxThrottlePitch2;

	public float EngineIdleVolumeFraction2;

	[Space(6f)]
	public AudioClip GearClip;

	[Range(0f, 1f)]
	public float GearVolume;

	[Space(6f)]
	public AudioClip TireSkidClip;

	[Range(0f, 1f)]
	public float TireSkidVolume;

	public float TireSkidPitch;

	[Space(6f)]
	public AudioClip GroundRollClip;

	[Range(0f, 1f)]
	public float GroundRollVolume;

	[Space(6f)]
	public float GeneralVolumeMinDist;

	public float GeneralVolumeMaxDist;

	protected AircraftPhysics aircraft;

	private AudioSource engineSoundSource;

	private AudioSource engineSoundSource2;

	private AudioSource gearSoundSource;

	private AudioSource groundRollSoundSource;

	private bool fadeGroundRollSound;

	private int dopplerEnabled;

	private float dopplerEnableDistSq;

	private float dopplerDisableDistSq;

	private const float DopplerLevelEngines = 0.5f;

	private const float DopplerMaxDist = 1500f;

	public override void ExplicitInit()
	{
	}

	protected virtual void Awake()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	private void Update()
	{
	}

	protected virtual AudioSource GetSoundParams(int idxSound, ref float vol, ref float min, ref float max, ref float frac)
	{
		return null;
	}

	public void EnableDisableDoppler(bool enable)
	{
	}

	private void SetDoppler(bool on)
	{
	}

	private void UpdateDoppler()
	{
	}

	private void PlayGearSound()
	{
	}

	private void PlayTireSkidSound(GameObject parentObj)
	{
	}

	private void ToggleGroundRollSound(int numWheelsOnGround)
	{
	}
}
