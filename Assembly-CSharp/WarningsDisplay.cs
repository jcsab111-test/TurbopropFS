using System;
using System.Collections.Generic;
using UnityEngine;

public class WarningsDisplay : MonoBehaviour
{
	public enum WarnType
	{
		None = 0,
		Warning = 1,
		Stall = 2,
		Terrain = 3,
		PullUp = 4,
		TerrainPullUp = 5,
		SpeedCritical = 6,
		SinkRate = 7,
		BankAngle = 8,
		SystemsDamaged = 10,
		Malfunction = 11,
		Inoperable = 12,
		GearOnGround = 19,
		GearSpeedExceeded = 20,
		GearSlowDown = 21,
		GearDeploying = 22,
		GearRetracting = 23,
		GearInoperable = 24,
		NoReversers = 25,
		ReversersInoperable = 26,
		SpoilersInoperable = 27,
		WheelBrakesInoperable = 28,
		SpoilersBrakesInoperable = 29,
		EngineStarting = 30,
		EngineShuttingDown = 31,
		EngineDefective = 32,
		OutOfFuel = 38,
		FlapsSpeedExceeded = 40,
		FlapsSlowDown = 41,
		FlapsInoperable = 42,
		AutoBrakesOff = 50,
		AutoBrakesThrottleDown = 51,
		AutoPilotNotOnGround = 60,
		AutoPilotNotOnFinal = 61,
		AutoPilotNotWhenLanding = 62,
		AutoPilotCantFindPath = 63,
		AutoPilotNoParkingSpot = 64,
		AutoPilotObstructed = 65,
		AutoPilotTooFarOffTaxiway = 66,
		AutoPilotNotInPerimeter = 67,
		TiltEnginesNoReversers = 80,
		SkyhookWarnTooFast = 81,
		SkyhookWarnGearDown = 82,
		SkyhookCantStoreNoSpace = 83,
		SkyhookCantStoreVehicles = 84,
		JatoSwitchingOnOff = 88,
		JatoCantUseNow = 89,
		DoorOverSpeed = 90,
		RampOverSpeed = 91,
		IncomingMissile = 100,
		ExclusionZone = 104,
		PersonSkyhookCaught = 120,
		PersonSkyhookNotCaught = 121,
		PersonSkyhookDropped = 122,
		CantCoupleNoTrailer = 170,
		CantCoupleNotClose = 171,
		CantDecoupleHere = 172,
		CantUseRemoteVehInCargo = 178,
		CantUseRemoteFalling = 179,
		CantDrive = 180,
		CantExitCargoBay = 181,
		CantLeaveVehicleHere = 182,
		CantLeaveVehicleSpeed = 183,
		CantTransferFlatClosed = 184,
		CantTransferNotAligned = 185,
		CantTransferNoSpace = 186,
		CantTransferNoOther = 187,
		CantTransferNothing = 188,
		CantUseCargoOpOther = 190,
		CantAirdropOnGround = 191,
		CantAirdropNotFlat = 192,
		CantAirdropObstruct = 193,
		NoFuelSupplierNear = 196,
		NothingToRefuelNear = 197,
		NoNeedToRefuel = 198,
		NotEnoughFuel = 199,
		CantRefuelInMotion = 200,
		CantRefuelInThisState = 201,
		CantRefuelTooClose = 202,
		CantRefuelInFlight = 203,
		CantDeployHookLanded = 205,
		CantDeployHookCargoBay = 206,
		NoItemToHookToNear = 207,
		CantUseHoistNow = 210,
		CantUseDecoysLanded = 212,
		CantFireBadTilt = 219,
		CheckpointReached = 220,
		CheckpointMissed = 221,
		Success = 230,
		Failure = 231,
		Minimums10 = 240,
		Minimums20 = 241,
		Minimums30 = 242,
		Minimums40 = 243,
		Minimums50 = 244,
		Minimums100 = 245,
		Minimums200 = 246,
		Minimums300 = 247,
		Minimums400 = 248,
		Minimums500 = 249
	}

	[Serializable]
	public class MsgInstance
	{
		public UILabel MessageLabel;

		public UISprite FrameSprite;

		[HideInInspector]
		public WarnType Warning;

		[HideInInspector]
		public float Timer;

		[HideInInspector]
		public float TimerCanRepeatSound;

		[HideInInspector]
		public int NumLines;

		public void Reset()
		{
		}
	}

	public UILabel[] MessageLabels;

	public UISprite[] FrameSprites;

	public float TimeLingerMessage;

	public float TimeFadeOutMessage;

	public float TimeLingerAlarm;

	public float TimeCanRepeatSound;

	public float TimeCanRepeatCheckpointSound;

	public float DefaultYPosition;

	public float InsideYPosOffset;

	public float LerpToPosition;

	public float HeightOneLine;

	public float Spacing;

	public float FrameAddedHeight;

	[Space(5f)]
	public UISprite LandingGearLights;

	[Space(5f)]
	public int IdxMissileAlarm;

	public AudioClip[] AlarmsClips;

	[Range(0f, 1f)]
	public float[] AlarmsVolumes;

	public float[] AlarmsPitches;

	public float AlarmStallPitch;

	[Range(0f, 1f)]
	[Space(5f)]
	public float VoicesVolume;

	public AudioClip WarningClip;

	public AudioClip StallClip;

	public AudioClip TerrainClip;

	public AudioClip PullUpClip;

	public AudioClip SpeedClip;

	public AudioClip SinkRateClip;

	public AudioClip BankAngleClip;

	public AudioClip DamageClip;

	public AudioClip MalfunctionClip;

	public AudioClip IncomingMissileClip;

	public AudioClip[] Minimums;

	[Space(5f)]
	public AudioClip DeniedClip;

	[Range(0f, 1f)]
	public float DeniedVolume;

	public float DeniedPitch;

	[Space(5f)]
	public AudioClip CheckpointCollectedClip;

	[Range(0f, 1f)]
	public float VolumeCheckpointCollected;

	public AudioClip CheckpointMissedClip;

	[Range(0f, 1f)]
	public float VolumeCheckpointMissed;

	private LinkedList<MsgInstance> MsgInstances;

	private float[] alarmsSoundTimers;

	private float landingGearTimer;

	private float warningAnim;

	private AudioSource[] alarmsSoundSources;

	private AudioSource warningSoundSource;

	private AudioSource stallSoundSource;

	private AudioSource terrainSoundSource;

	private AudioSource pullUpSoundSource;

	private AudioSource speedSoundSource;

	private AudioSource sinkRateSoundSource;

	private AudioSource bankAngleSoundSource;

	private AudioSource damageSoundSource;

	private AudioSource malfunctionSoundSource;

	private AudioSource incomingMissileSoundSource;

	private AudioSource checkCollectedSoundSource;

	private AudioSource checkMissedSoundSource;

	public float MasterWarningsVolume { get; private set; }

	public float CustomYOffset { get; set; }

	private float CrtYOffset => 0f;

	public void OneTimeInit()
	{
	}

	private void OnDestroy()
	{
	}

	public void SetMasterWarningsVolume(float newVolume)
	{
	}

	public void LinkToWarningsSource(Useful.EventReceivers[] warningEventReceivers, bool reset = false)
	{
	}

	public void OnDisplayWarning(WarnType warnType)
	{
	}

	public void PlayMissileAlarm(float timeLingerAlarm)
	{
	}

	private void PlayAlarm(int playAlarmIdx, float timeLingerAlarm, float pitchAlarmIdx0 = 1f)
	{
	}

	private void Update()
	{
	}
}
