using System;
using UnityEngine;

public sealed class FlaresChaffs : MonoBehaviour
{
	public enum ReleaseDir
	{
		Sideways = 0,
		FrontSideways = 1,
		FrontDownward = 2,
		MiddleSideways = 5,
		MiddleDownward = 6,
		BackSideways = 9,
		BackDownward = 10
	}

	public enum ReleaseMix
	{
		None = 0,
		Flares = 1,
		Chaffs = 2,
		Both = 3,
		Auto = 4,
		AutoFlares = 5,
		AutoChaffs = 6,
		AutoBoth = 7
	}

	[Serializable]
	public struct ReleaseProgram
	{
		public float TimeBetweenReleases;

		public bool SidewaysOnly;

		public bool ReleaseAll;
	}

	[Serializable]
	public sealed class Dispenser
	{
		public Transform Trans;

		public ReleaseDir Direction;

		public bool MirrorTwin;

		public bool IsSideways => false;

		public void Emit(ReleaseMix decoysToRelease, FlaresChaffs flaresChaffs, Vector3 inheritedVelocity)
		{
		}
	}

	public AircraftPhysics Aircraft;

	public MissileDetector MissileDetector;

	[Space(4f)]
	public ParticleSystem FlaresParticleSys;

	public ParticleSystem ChaffsParticleSys;

	[Space(4f)]
	public Dispenser[] Dispensers;

	[Space(4f)]
	public ReleaseProgram[] Programs;

	[Space(4f)]
	public ReleaseMix CrtReleaseMix;

	[Space(4f)]
	public float FractionInheritedVelocity;

	[Space(4f)]
	public AudioClip ReleaseAudioClip;

	private float startSpeedFlares;

	private float startSpeedChaffs;

	private int idxCrtProgram;

	private int userOperatedPriority;

	private float timeEmitNewParticles;

	private int idxEmitDispenser;

	private ReleaseMix alternatingDecoysRelease;

	private AudioSource releaseAudioSource;

	private ParticleSystem.Particle[] DecoysParticlesBuffer;

	private const int NumMaxDecoyParticles = 100;

	private const float PitchReleaseSound = 0.8f;

	private const float VolumeReleaseSoundSelf = 0.8f;

	private const float MinDistReleaseSound = 200f;

	private const float MaxDistReleaseSound = 1000f;

	public int IdxCrtProgram => 0;

	public float NormalizedCrtProgram => 0f;

	public bool HasMissileDetector => false;

	public bool CantReleaseLanded => false;

	public bool CantReleaseDestroyed => false;

	public bool IsUserReleasingDecoys => false;

	private Transform CustomSimSpace => null;

	private float TimeNow => 0f;

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}

	public string ChangeProgram(float normalizedProgram, int userOperatedPriority = 2, bool unchagedReturnNull = false)
	{
		return null;
	}

	public ReleaseMix ChangeReleaseMix()
	{
		return default(ReleaseMix);
	}

	public TrackerLockedOn TrackerTryLockOnDecoy(int heat1Radar2, Vector3 posTracker, Vector3 vecNormTracker, float veloTracker, float dotMin = 0f)
	{
		return default(TrackerLockedOn);
	}

	private Vector3 EvalDecoyParticle(ParticleSystem.Particle particle, Vector3 posTracker, float veloTracker, out float timeLeft)
	{
		timeLeft = default(float);
		return default(Vector3);
	}

	public bool RefreshLockedOnDecoy(int heat1Radar2, ref TrackerLockedOn decoyLockedOn)
	{
		return false;
	}
}
