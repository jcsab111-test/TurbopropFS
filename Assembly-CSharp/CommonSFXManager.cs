using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class CommonSFXManager : MonoBehaviour
{
	[Serializable]
	public sealed class SFX
	{
		public AudioClip Clip;

		public float Volume;

		public float Pitch;

		public float MinDist;

		public float MaxDist;
	}

	private sealed class SoundData
	{
		public AudioSource Source;

		public float VolumeSelf;

		public bool IsMusic;

		public SoundData(AudioSource source, float volumeSelf, bool isMusic = false)
		{
		}
	}

	private sealed class TimedSoundData
	{
		public SoundData SndData;

		public float TimeStart;

		public float TimeStopAndRemove;

		public TimedSoundData(SoundData sndData, float timeUntilStart, float timeUntilStopAndRemove)
		{
		}

		public float Refresh(float timeNow)
		{
			return 0f;
		}
	}

	public SFX[] SoundEffects;

	[Space(5f)]
	public SFX[] LoopedSoundEffects;

	[Space(8f)]
	public AudioMixer InsideAttenuationMixer;

	public float InsideLowPassFreq;

	[Space(8f)]
	public int DebugNumSoundDataInst;

	public int DebugNumTimedSoundDataInst;

	private List<SoundData> soundData;

	private List<TimedSoundData> timedSoundData;

	private float timeNextTimedSound;

	private AudioMixerGroup insideMixerGroup;

	private float crtLerpInsideFreq;

	private float nextLerpInsideFreq;

	private float nextChangePerSecond;

	private const float RegularFreq = 22000f;

	public AudioMixerGroup InsideMixerGroup => null;

	public float SoundMasterVolume => 0f;

	public float MusicMasterVolume => 0f;

	private void Awake()
	{
	}

	public void Clear()
	{
	}

	public void RefreshAudio()
	{
	}

	public void PlaySoundEffect(string sfxParams, GameObject parentObj = null, Vector3 localPos = default(Vector3))
	{
	}

	public AudioSource PlayLoopedSoundEffect(string sfxParams, GameObject owner)
	{
		return null;
	}

	public AudioSource AddLoopedSoundEffect(string sfxLoopedClipName, GameObject owner)
	{
		return null;
	}

	public void PlayOneSoundEffect(AudioClip clip, GameObject parentObj, Vector3 localPos, float volumeSelf, float pitch = 1f, float pan2D = -99f, float dopplerLevel = 99f, float minDist = 1f, float maxDist = 500f, float delay = 0f)
	{
	}

	public AudioSource AddSoundEffect(GameObject owner, AudioClip clip, bool loop, float startVolumeSelf = 1f, float startPitch = 1f, bool playOnAwake = false, float pan2D = -99f, float dopplerLevel = 99f, float minDist = 1f, float maxDist = 500f)
	{
		return null;
	}

	public AudioSource AddTimedSoundEffect(GameObject owner, AudioClip clip, bool loop, float startVolumeSelf = 1f, float startPitch = 1f, float timeUntilStart = 0f, float timeUntilStopAndRemove = 0f, float pan2D = -99f, float dopplerLevel = 99f, float minDist = 1f, float maxDist = 500f)
	{
		return null;
	}

	public AudioSource AddMusicSource(GameObject owner, AudioClip clip, float startVolumeSelf)
	{
		return null;
	}

	private SoundData AddSoundSource(AudioSource audioSrc, float volumeSelf, bool isMusic = false)
	{
		return null;
	}

	private void RemoveSoundSource(int indexSndData)
	{
	}

	public void RemoveSoundSource(AudioSource audioSrc = null, AudioClip clip = null)
	{
	}

	public AudioSource FindSoundSourceByClip(AudioClip clip)
	{
		return null;
	}

	public AudioSource SetSoundSourceForOneShotClips(GameObject owner, bool is3D, float pitch = 1f, float minDist = 1f, float maxDist = 500f)
	{
		return null;
	}

	public void RegisterSoundSource(AudioSource audioSrc)
	{
	}

	public void UnregisterSoundSource(AudioSource audioSrc)
	{
	}

	public float GetSoundSourceVolumeSelf(AudioSource audioSrc)
	{
		return 0f;
	}

	public void ChangeSoundSourceVolumeSelf(AudioSource audioSrc, float volumeSelf)
	{
	}

	public void ChangeSoundSourceVolumeSelf(AudioClip clip, float volumeSelf)
	{
	}

	public void FadeOutSoundSourceVolumeSelf(AudioSource audioSrc, float lerp)
	{
	}

	public void ChangeAllSoundSourcesMasterVolume(float masterVolume, bool isMusic = false)
	{
	}

	private void RefreshTimedSounds()
	{
	}

	public void TrySetInsideAttenuation(float lerpInside, float changePerSecond = 0f)
	{
	}

	public void TrySetInsideAttenuation(bool isInside)
	{
	}

	private void RefreshInsideAttenuation()
	{
	}
}
