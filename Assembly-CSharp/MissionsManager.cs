using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MissionsManager : MonoBehaviour
{
	[Serializable]
	public enum PrefabType : byte
	{
		Misc = 0,
		Aircraft = 1,
		Person = 2,
		Vehicle = 3,
		Path = 4,
		CargoItem = 5,
		Mod = 100,
		Existing = 160
	}

	[Serializable]
	public struct PrefabData
	{
		public string Name;

		public string AssetName;

		public PrefabType TypePrefab;

		public int IdxKeptPrefabPlusOne;

		public static PrefabData Empty;

		public bool IsEmpty => false;

		public GameObject LoadResourcesPrefab()
		{
			return null;
		}
	}

	[Serializable]
	public sealed class KeptPrefab
	{
		public GameObject Prefab;

		public int IdxRelatedPrefabData;

		public bool UsedInThisMission;

		public KeptPrefab(GameObject prefab, int idxRelatedPrefabData)
		{
		}
	}

	[Serializable]
	public sealed class VehiclePrepPrms
	{
		public enum InfoType
		{
			Length = 0,
			Width = 1,
			Height = 2,
			Weight = 3,
			MaxSpeed = 4,
			MaxAccOrTW = 5,
			NormRange = 6,
			Speed80Percent = 7,
			MinTakeoffDist = 8,
			MinLandingDist = 9,
			NormTakeoffSpeed = 10,
			NormLandingSpeed = 11,
			StallSpeed = 12,
			NeverExceedSpeed = 13,
			GLoadLimitPositive = 14,
			GLoadLimitNegative = 15,
			TWRatioVTOL = 16
		}

		public string NamePrefabData;

		public PrefabType TypePrefab;

		public string Description;

		public float Length;

		public float PivotAboveGnd;

		public float EulerXOnGnd;

		public string SetInMotionParams;

		public Vector3 PivotPersonLocal;

		public Vector3 PivotCargoLocal;

		public float CargoMaxLongitude;

		public float CargoMinLongitude;

		public float CargoHeightLimit;

		public int OtherDoorOpenInitially;

		public float[] Info;

		public string[] Liveries;

		public string[] Interiors;

		public Cockpit.ScreensPreset[] ScreensPresets;

		public float CargoSpace => 0f;

		public bool IsCargoVehicle => false;

		public Cockpit.ScreensPreset GetCockpitScreensPreset(Cockpit.HUDPivot pivotType, bool next = false)
		{
			return null;
		}

		public void GetUsedCockpitScreensPreset(Cockpit.HUDPivot pivotType, out int crt, out int total)
		{
			crt = default(int);
			total = default(int);
		}

		public Cockpit.ScreensPreset GetUsedCockpitScreensPreset(Cockpit.HUDPivot pivotType)
		{
			return null;
		}

		public int VerifyRoomInsideCargoBay(VehiclePrepPrms vehiclePrepPrms, float vehicleAddedHeight = 0f, ArrayR<VehiclePrepPrms> otherStoredVehiclesPrepPrms = null, bool otherStoredStuff = false)
		{
			return 0;
		}
	}

	[HideInInspector]
	public delegate void DelegateOnCheckpoints(Checkpoint cp, ArrayR<Checkpoint> nextCps);

	[CompilerGenerated]
	private sealed class _003CStartNewMission_003Ed__110 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MissionsManager _003C_003E4__this;

		public string newMissionCode;

		private float _003CwaitForFixedUpdate_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CStartNewMission_003Ed__110(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public int DefaultStartFunds;

	public int SkipMissionFee;

	[Space(6f)]
	public bool ResetFunds;

	public bool ResetMissionsStats;

	public string ResetMissionStats;

	public bool AllMissionsUnlocked;

	public bool ResetSavedUnlocks;

	[Space(6f)]
	public bool EditorShowMissionParams;

	public bool EditorShowMissionObjects;

	[Space(6f)]
	public Mission[] Missions;

	[Space(3f)]
	public int IdxFirstMainTutorial;

	public int IdxLastMainTutorial;

	[Space(6f)]
	public UnlockAcquisition[] Unlocks;

	[Space(3f)]
	public string InPersonUnlockId;

	[Space(6f)]
	public PrefabData[] Prefabs;

	[Space(4f)]
	public List<KeptPrefab> KeptPrefabs;

	[Space(6f)]
	public VehiclePrepPrms[] VehiclesPrep;

	[Space(6f)]
	public GameObject PrefabCheckpointNormal;

	public GameObject PrefabCheckpointLanding;

	public GameObject PrefabCheckpointTrigger;

	public GameObject PrefabCheckpointDamage;

	public GameObject PrefabCheckpointFree;

	public GameObject PrefabCheckpointFlag;

	[Space(3f)]
	public GameObject PrefabRouteStop;

	public GameObject PrefabRouteFinishNormal;

	public GameObject PrefabRouteFinishLandingStop;

	public GameObject PrefabRouteFinishLandingSlow;

	public GameObject PrefabRouteStall;

	[Space(3f)]
	public GameObject CpHighlight;

	[Space(6f)]
	public int FreeFlightWeatherPresetId;

	[Space(6f)]
	public UIManager UIMng;

	public FollowCams Cams;

	[Space(6f)]
	public CheckpointTrigger MarkerCP;

	[Space(6f)]
	public GameObject TempMissionObject;

	[HideInInspector]
	public string NameTempMissionObject;

	public Transform LocatorHelper;

	[HideInInspector]
	public Mission CrtMission;

	[HideInInspector]
	public int[] LatestEarnings;

	private float scaleCpHighlight;

	private int valCurenta;

	private int valTotala;

	private int valCumparata;

	private const int ValAditiva = 317692;

	private static string[] ProgressInfoStrings;

	[HideInInspector]
	public bool InGame;

	public int MissionOver { get; private set; }

	public float TimerMission { get; private set; }

	public int NumCheckpointsReached { get; private set; }

	public int NumCheckpointsMissed { get; private set; }

	public float DistanceFlown { get; private set; }

	public float Param01Mission { get; set; }

	public float Param02Mission { get; set; }

	public int LatestEarningsTotal => 0;

	public bool IsCrtMissionMainTutorial => false;

	[HideInInspector]
	public event DelegateOnCheckpoints OnCheckpointsEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	public void OneTimeInit()
	{
	}

	public void ResetInitialW(int cW, int tW, int pW)
	{
	}

	public int GetCrtNumW()
	{
		return 0;
	}

	public int GetTotNumW()
	{
		return 0;
	}

	public int GetPurNumW()
	{
		return 0;
	}

	public void ResetToPurW(int pW)
	{
	}

	public int AddW(int w, bool p = false)
	{
		return 0;
	}

	public int RemW(int w)
	{
		return 0;
	}

	public int GetSkipMissionFeeW()
	{
		return 0;
	}

	public int EncodeExternalW(int uncodedW)
	{
		return 0;
	}

	public int DecodeExternalW(int codedW)
	{
		return 0;
	}

	public UnlockAcquisition FindUnlock(string uniqueId)
	{
		return null;
	}

	public UnlockAcquisition FindUnlock(string uniqueId, out int cost)
	{
		cost = default(int);
		return null;
	}

	public int FindUnlockGetCost(string uniqueId)
	{
		return 0;
	}

	public byte[] EncodeMissionsStats()
	{
		return null;
	}

	public void DecodeMissionsStats(byte[] missionsStats)
	{
	}

	public int ChangeMissionLockStatus(Mission mission, int user0Passed1Next2)
	{
		return 0;
	}

	public ActionUnlock ChangeUnlockStatus(string unlockId, bool useCost = true)
	{
		return default(ActionUnlock);
	}

	public ActionUnlock CheckSavedUnlockStatus(string unlockId, bool unlockNow)
	{
		return default(ActionUnlock);
	}

	public ActionUnlock CheckSavedUnlockStatus(string unlockId, bool unlockNow, out UnlockAcquisition unlock)
	{
		unlock = null;
		return default(ActionUnlock);
	}

	public int FindPrefabIdx(string namePrefabData)
	{
		return 0;
	}

	public VehiclePrepPrms FindVehiclePrep(string nameVehicle)
	{
		return null;
	}

	public GameObject LoadGetPrefab(int prefabIdx)
	{
		return null;
	}

	public Mission FindMission(string missionCode, bool fullCode = true)
	{
		return null;
	}

	public int FindMissionIdx(Mission mission = null)
	{
		return 0;
	}

	[IteratorStateMachine(typeof(_003CStartNewMission_003Ed__110))]
	public IEnumerator StartNewMission(string newMissionCode)
	{
		return null;
	}

	private void CleanupAfterPrevMission()
	{
	}

	private void CleanupForNewMission()
	{
	}

	public void UpdateMissionStatus()
	{
	}

	public string[] GetMissionProgressInfo(int textType)
	{
		return null;
	}

	public void SetCheckpointHighlight(Checkpoint cp, bool enable = true)
	{
	}

	public void OnCheckpoint(Checkpoint cp, ArrayR<Checkpoint> nextCps, bool addMarkers = true, bool react = true)
	{
	}

	public void OnEnteringExclusionZone(Vector3 center, float sqRadiusWarn, float sqRadiusStop)
	{
	}

	public void OnMissionOver(bool success, string msg, bool playSound = false, bool directToMenu = false)
	{
	}
}
