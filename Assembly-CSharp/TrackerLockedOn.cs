using UnityEngine;

public struct TrackerLockedOn
{
	public enum Kind
	{
		None = 0,
		Decoys = 1,
		LostTrack = 2,
		Jammer = 5,
		DIRCM = 6,
		Notch = 10,
		LaunchData = 50,
		DespawnData = 100
	}

	public Kind UsageKind;

	public Vector3 PosCont;

	public Vector3 Velocity;

	public float TimeLockedOn;

	public float TimeRefreshLock;

	public uint Seed;

	public static TrackerLockedOn Empty;

	public bool IsEmpty => false;

	public float Velo { get; private set; }

	public TrackerLockedOn(float emptyParamNegative1)
	{
		UsageKind = default(Kind);
		PosCont = default(Vector3);
		Velocity = default(Vector3);
		TimeLockedOn = 0f;
		TimeRefreshLock = 0f;
		Seed = 0u;
		Velo = 0f;
	}

	public TrackerLockedOn(Kind kind, Vector3 posWS, Vector3 velocity, float timeNow, float timeUntilRefresh, uint seed = 0u)
	{
		UsageKind = default(Kind);
		PosCont = default(Vector3);
		Velocity = default(Vector3);
		TimeLockedOn = 0f;
		TimeRefreshLock = 0f;
		Seed = 0u;
		Velo = 0f;
	}

	public void RefreshLocation(Vector3 posWS, Vector3 velocity, float timeNow, float timeUntilNextRefresh)
	{
	}

	public void SetLocation(Vector3 posWS)
	{
	}

	private static Vector3 LocationCont(Vector3 posWS)
	{
		return default(Vector3);
	}

	public Vector3 GetLocation()
	{
		return default(Vector3);
	}

	public Vector3 GetLocationNow(float timeNow)
	{
		return default(Vector3);
	}
}
