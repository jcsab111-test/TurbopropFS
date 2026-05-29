using System;
using UnityEngine;

public sealed class WeaponsConfig : MonoBehaviour
{
	public enum Kind
	{
		None = 0,
		SAMHeatSeeking = 1,
		SAMRadarGuided = 2,
		AAHeatSeeking = 3,
		AARadarGuided = 4,
		FreefallBomb = 21,
		GlideBomb = 22,
		RollingBomb = 23
	}

	public enum TrackingQuality
	{
		Poor = 0,
		Fair = 1,
		Good = 2,
		Best = 3,
		Num = 4
	}

	public enum FiringState
	{
		NA = 0,
		OK = 1,
		NotPrep = 2,
		BadTilt = 3
	}

	[Serializable]
	public sealed class WeaponSpawnData
	{
		public Kind Kind;

		public string PrefabName;
	}

	public WeaponSpawnData[] WeaponsSpawnData;

	public static void GetGuidanceType(Kind weaponKind, out int heat1Radar2)
	{
		heat1Radar2 = default(int);
	}
}
