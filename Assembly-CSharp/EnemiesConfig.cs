using System;
using UnityEngine;

public sealed class EnemiesConfig : MonoBehaviour
{
	[Serializable]
	public class EnemySAMLocation
	{
		public string Name;

		public WorldContainer.IslandsEnum Island;

		public Vector3[] PosContAndEulers;

		[HideInInspector]
		public bool MarkUsed;

		public int NumUnits => 0;

		public bool GetUnitLocation(int idxUnit, out Vector3 posCont, out Vector3 eulers)
		{
			posCont = default(Vector3);
			eulers = default(Vector3);
			return false;
		}
	}

	public enum EnemyTargetType
	{
		AllUser = 0,
		OnlyUserMil = 1,
		OnlyUserCM = 2
	}

	public enum EnemyActivation
	{
		FromStart = 0,
		WhenClose = 1,
		WhenCloseUserNear = 2
	}

	public enum EnemyDeactivation
	{
		RemainActive = 0,
		AfterIdleTime = 1,
		AfterIdleTimeUserNear = 2
	}

	public enum EnemyMissileTracking
	{
		Poor = 0,
		Fair = 1,
		Good = 2,
		Best = 3,
		Num = 4
	}

	public EnemySAMLocation[] EnemiesSAMLocations;

	[Space(4f)]
	public string EnemySAMRadarPrefabName;

	public string EnemySAMLauncherPrefabName;

	[Space(6f)]
	public string[] EnemiesTargetTypes;

	public EnemyTargetType DefaultEnemyTargetType;

	public float[] EnemiesFiringRanges;

	public int DefaultEnemyFiringRangeIdx;

	[Space(4f)]
	public string[] EnemiesActivation;

	public EnemyActivation DefaultEnemyActivation;

	public float[] EnemiesActivationRanges;

	public int DefaultEnemyActivRangeIdx;

	[Space(4f)]
	public string[] EnemiesDeactivation;

	public EnemyDeactivation DefaultEnemyDeactivation;

	public float[] EnemiesIdleTimes;

	public int DefaultEnemyIdleTimeIdx;

	[Space(4f)]
	public string[] EnemiesMissilesTracking;

	public EnemyMissileTracking DefaultEnemyMsslTracking;

	public float[] EnemiesMissilesMixes;

	public int DefaultEnemyMsslMixIdx;

	[Space(8f)]
	public Transform LocatorHelper;

	[HideInInspector]
	public int IdxEnemyLocation;

	private int[] numLocationsPerIsland;

	public const int I_0_Island = 0;

	public const int I_1_Loctns = 1;

	public const int I_2_TgtTyp = 2;

	public const int I_3_FirRng = 3;

	public const int I_4_Activt = 4;

	public const int I_5_AcRang = 5;

	public const int I_6_Deactv = 6;

	public const int I_7_IdleTm = 7;

	public const int I_8_MsslTr = 8;

	public const int I_9_MsslMx = 9;

	public const int RandomLocationIdx = -1;

	private readonly Useful.DualDataInt[] MaxAndDefaultValues;

	private const float HalfLengthSAM = 5.65f;

	private const float HalfWidthSAM = 1.25f;

	private void Awake()
	{
	}

	public string GetEnemySAMPrefabName(int idxLocation, int idxUnit, out Vector3 posCont, out Vector3 eulers)
	{
		posCont = default(Vector3);
		eulers = default(Vector3);
		return null;
	}

	public int GetNumLocations(WorldContainer.IslandsEnum island)
	{
		return 0;
	}

	public int GetIdxLocation(WorldContainer.IslandsEnum island, int optionLocation)
	{
		return 0;
	}

	public int GetOptionLocation(WorldContainer.IslandsEnum island, int idxLocation)
	{
		return 0;
	}

	public int GetIdxLocationRandomMarkUsed(WorldContainer.IslandsEnum island)
	{
		return 0;
	}

	public void MarkUsedLocation(int idxLocation)
	{
	}

	public void UnmarkUsedAllLocations()
	{
	}

	public string EncodeConfig()
	{
		return null;
	}

	public string EncodeConfig(WorldContainer.IslandsEnum island, int idxLoc, EnemyTargetType tgtType, int idxFiringRange, EnemyActivation activation, int idxActivRange, EnemyDeactivation deactivation, int idxIdleTime, EnemyMissileTracking missileTracking, int idxMsslMix)
	{
		return null;
	}

	public string EncodeConfigSelective(string configString, int pairIdxFirstElem, int pairFirstValue, int pairSecondValue)
	{
		return null;
	}

	public void DecodeConfig(string configString, out WorldContainer.IslandsEnum island, out int idxLoc, out EnemyTargetType tgtType, out int idxFiringRange, out EnemyActivation activation, out int idxActivRange, out EnemyDeactivation deactivation, out int idxIdleTime, out EnemyMissileTracking missileTracking, out int idxMsslMix)
	{
		island = default(WorldContainer.IslandsEnum);
		idxLoc = default(int);
		tgtType = default(EnemyTargetType);
		idxFiringRange = default(int);
		activation = default(EnemyActivation);
		idxActivRange = default(int);
		deactivation = default(EnemyDeactivation);
		idxIdleTime = default(int);
		missileTracking = default(EnemyMissileTracking);
		idxMsslMix = default(int);
	}

	public void DecodeConfigSelective(string configString, int pairIdxFirstElem, out int pairFirstValue, out int pairSecondValue)
	{
		pairFirstValue = default(int);
		pairSecondValue = default(int);
	}

	private int ProcessDecodeSubString(string[] subStrings, int idxSubString)
	{
		return 0;
	}

	public int DecodeConfigIdxLocation(string configString)
	{
		return 0;
	}

	public void DecodeConfigSAMValues(string configString, out WorldContainer.IslandsEnum island, out int idxLoc, out EnemyTargetType tgtType, out float firingRange, out EnemyActivation activation, out float activationRange, out EnemyDeactivation deactivation, out float idleTime, out EnemyMissileTracking missileTracking, out float missileMix)
	{
		island = default(WorldContainer.IslandsEnum);
		idxLoc = default(int);
		tgtType = default(EnemyTargetType);
		firingRange = default(float);
		activation = default(EnemyActivation);
		activationRange = default(float);
		deactivation = default(EnemyDeactivation);
		idleTime = default(float);
		missileTracking = default(EnemyMissileTracking);
		missileMix = default(float);
	}

	public void ExtractConfigData(int pairIdxFirstElem, ref int pairFirstValue, ref int pairSecondValue, out string pairFirstText, out string pairSecondText, out int pairFirstNumOptions, out int pairSecondNumOptions)
	{
		pairFirstText = null;
		pairSecondText = null;
		pairFirstNumOptions = default(int);
		pairSecondNumOptions = default(int);
	}

	public void TryIncrementConfigOption(int pairIdxFirstElem, ref int pairFirstValue, ref int pairSecondValue, int first0Second1, int increment)
	{
	}
}
