using UnityEngine;

public class AircraftSoundsPlus : AircraftSounds
{
	public enum EffectSource
	{
		ThurstAbove90 = 10,
		BladesExtended = 20
	}

	[Space(8f)]
	public AudioClip EngineClip3;

	[Range(0f, 1f)]
	public float EngineVolume3;

	public float EngineMinThrottlePitch3;

	public float EngineMaxThrottlePitch3;

	public float EngineIdleVolumeFraction3;

	public EffectSource SourceOfEffect;

	private AudioSource engineSoundSource3;

	private float coefEngineVolume3;

	public override void ExplicitInit()
	{
	}

	protected override void Awake()
	{
	}

	protected override void OnDestroy()
	{
	}

	protected override AudioSource GetSoundParams(int idxSound, ref float vol, ref float min, ref float max, ref float frac)
	{
		return null;
	}

	private void OnBladesLengthChanged(float normalizedBladesLength)
	{
	}
}
