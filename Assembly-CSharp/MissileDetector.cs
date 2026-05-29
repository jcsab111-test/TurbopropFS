using System.Collections.Generic;
using UnityEngine;

public class MissileDetector : MonoBehaviour, IComparer<MissilePhysics>
{
	public enum AutoCameraTrack
	{
		AUTO = 0,
		IDLE = 1,
		ON = 2
	}

	public AircraftPhysics Aircraft;

	public AircraftCockpit Cockpit;

	public FlaresChaffs FlaresChaffs;

	[Space(4f)]
	public int MaxMissilesToDisplay;

	private bool isCrtControllable;

	private bool isDisplaying;

	private bool hasDisplayedOnce;

	private float timeRefreshData;

	private float timeLingerAutoDecoy;

	private float timeCockpitScreenDTC;

	private MissilePhysics missileLockedOn;

	private MissilePhysics[] missilesToDisplay;

	public static bool AutoMissileCamera;

	public static AutoCameraTrack AutoCameraTrackState;

	private static bool AutoCameraRefreshed;

	private const float TimeUpdateFull = 0.5f;

	private const float TimeLingerAutoDecoy = 1.5f;

	private const float MaxDistVouchForSq = 225000000f;

	private const float AutoDecoyMinETA = 2f;

	private const float AutoDecoyMaxETA = 6f;

	public bool IsDisplaying
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int NumMissilesToDisplay { get; private set; }

	public MissilePhysics MissileLockedOn => null;

	private WarManager WarManager => null;

	private ModuleAircraftCommonUI ModuleAircraft => null;

	private HUDScreensDisplay ScreensDisplay => null;

	private float TimeNow => 0f;

	private static bool AllowedAutoMissileCamera => false;

	public static bool AutoCameraHasBeenRefreshed()
	{
		return false;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void UpdateGetMissilesArray()
	{
	}

	private void UpdateCrtMissilesArray()
	{
	}

	private bool SetLockedOnMissile(MissilePhysics missile)
	{
		return false;
	}

	private void UpdateScreensDisplay()
	{
	}

	private void UpdateAutoMissileCamera(MissilePhysics prevMissileLockedOn)
	{
	}

	private void SetMissileCameraTrack()
	{
	}

	private void ResetMissileCameraTrack()
	{
	}

	private void UpdateGetLockedOnMissile()
	{
	}

	private void UpdateAutoDecoyLockedOnMissile()
	{
	}

	public int Compare(MissilePhysics left, MissilePhysics right)
	{
		return 0;
	}

	private void SortInsertAt(int idx, MissilePhysics missile)
	{
	}

	public MissilePhysics GetNextMissileToDisplay(ref int idx)
	{
		return null;
	}
}
