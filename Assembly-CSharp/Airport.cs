using System;
using System.Collections.Generic;
using UnityEngine;

public class Airport : Venue
{
	public enum SpecialLocType
	{
		RunwayMainDir = 0,
		RunwayBackDir = 1,
		CloseApproachMainDir = 2,
		CloseApproachBackDir = 3,
		BestApproachMainDir = 4,
		BestApproachBackDir = 5,
		FarApproachMainDir = 6,
		FarApproachBackDir = 7,
		Apron_A = 10,
		Apron_B = 11,
		Apron_C = 12,
		Apron_D = 13,
		Apron_E = 14,
		Apron_F = 15,
		Terminal_A = 20,
		Terminal_B = 21,
		Terminal_C = 22,
		Terminal_D = 23,
		Terminal_E = 24,
		Terminal_F = 25,
		Stands = 29,
		Hangar_A = 30,
		Hangar_B = 31,
		Hangar_C = 32,
		Hangar_D = 33,
		Hangar_E = 34,
		Hangar_F = 35,
		FuelStation = 50,
		FireStation = 60,
		ParkApron = 80,
		ParkLot = 90
	}

	[Serializable]
	public sealed class SpecialLocAssign
	{
		public SpecialLocType LocType;

		public int[] LocIndices;

		public int FindLocIndexInArray(int idxStand)
		{
			return 0;
		}

		public string GetLocName(int index)
		{
			return null;
		}
	}

	public enum TrafficType
	{
		Parked = 0,
		Taxiing = 1,
		Outbound = 2,
		Inbound = 3,
		None = 255
	}

	public sealed class ScheduledTraffic
	{
		public Airport Airport;

		public TrafficManager.RouteMovableItem Route;

		public float StartTime;

		public float EndTime;

		public ScheduledTraffic Pair;

		public bool InProgress { get; set; }

		public bool IsInbound => false;

		public bool IsOutbound => false;

		public float Duration => 0f;

		public float TotalDelay { get; private set; }

		public bool IsDelayedPastItsExpectedEnd => false;

		public int AircraftId { get; set; }

		public int AircraftType { get; private set; }

		public ScheduledTraffic(Airport airport, TrafficManager.RouteMovableItem route, float startTime, float endTime, int aircraftType)
		{
		}

		public void Delay(float delayTime)
		{
		}
	}

	[Space(5f)]
	public Airport BackupAirport;

	[Space(5f)]
	public Runway[] Runways;

	[Space(5f)]
	public Vector3 PosLightTower;

	[Space(5f)]
	public float LightsRange;

	[Space(5f)]
	public Vector3[] LocAircraftStandsXZRotY;

	[Space(5f)]
	public Vector3 LocVehiclesStandsXZRotY;

	[Space(5f)]
	public SpecialLocAssign[] LocAssignments;

	[HideInInspector]
	public List<Path> AllTaxiwayPaths;

	[HideInInspector]
	public List<TransitionPoint> TaxiwaysTransPoints;

	[Space(5f)]
	public byte FlagTrafficRoutes;

	public float TimeAddedTaxiTraffic;

	[HideInInspector]
	public LinkedList<ScheduledTraffic> TrafficSchedule;

	[Space(5f)]
	public Useful.Area[] Perimeter;

	[Space(5f)]
	public Useful.Area[] Obstacles;

	[Space(5f)]
	public bool EditorShowAreas;

	private float maxExtent;

	private float lightsRangeSq;

	private IslandGrid island;

	private IslandGrid.GridObject gridObj;

	private int useIdxLocAircraftStands;

	private bool[] usedSpecialLocationsStatus;

	private const float SizeTowerLights = 4f;

	private static readonly Color ColorTowerLights;

	public float LightsCloseFactor => 0f;

	public float TarmacHeight => 0f;

	public bool IsAccessible => false;

	public int TotalNumTaxiwayPoints { get; private set; }

	public bool HasTrafficRoutes => false;

	public bool HasLocalTrafficRoutes => false;

	public bool HasLongerTrafficRoutes => false;

	public float XMinCont { get; private set; }

	public float XMaxCont { get; private set; }

	public float ZMinCont { get; private set; }

	public float ZMaxCont { get; private set; }

	public int NumScheduledTraffic => 0;

	private void Start()
	{
	}

	public void Reset()
	{
	}

	public void RefreshLights(WorldContainer world)
	{
	}

	public bool CheckInRange(float range)
	{
		return false;
	}

	public int GetTotalNumLights()
	{
		return 0;
	}

	public int IsOwnRunway(Path path)
	{
		return 0;
	}

	public int IsOwnRunway(Path path, out int dir)
	{
		dir = default(int);
		return 0;
	}

	public int IsOwnRunway(int pathId)
	{
		return 0;
	}

	public int IsOwnRunway(int pathId, out int dir)
	{
		dir = default(int);
		return 0;
	}

	public Runway GetNearestRunway(Vector3 pos, bool dontCheckIfUniqueRunway = true)
	{
		return null;
	}

	public int GetSpecialLocation(out Vector3 pos, out Vector3 eulers, int counter)
	{
		pos = default(Vector3);
		eulers = default(Vector3);
		return 0;
	}

	public int GetSpecialLocation(SpecialLocType locType, out Vector3 pos, out Vector3 eulers, int idxLoc = -1)
	{
		pos = default(Vector3);
		eulers = default(Vector3);
		return 0;
	}

	public void ResetSpecialLocationsIndices()
	{
	}

	public bool CheckAvailableSpecialLocation(int parked0Runway1Appr2, int idxParent, int idxChild, int verify0Mark1Unmark2 = 0)
	{
		return false;
	}

	public bool GetAvailableSpecialLocation(int parked0Runway1Appr2, out int idxParent, out int idxChild)
	{
		idxParent = default(int);
		idxChild = default(int);
		return false;
	}

	public void ResetUsedSpecialLocationsStatus()
	{
	}

	public bool GetParkingSpotLocation(int idxParkingCateg, int idxParkingIdxInCateg, out Vector3 pos, out Vector3 eulers)
	{
		pos = default(Vector3);
		eulers = default(Vector3);
		return false;
	}

	public string GetParkingSpotName(int idxParkingCateg, int idxParkingIdxInCateg)
	{
		return null;
	}

	public string GetParkingSpotName(SpecialLocAssign parkingCateg, int idxParkingIdxInCateg)
	{
		return null;
	}

	public bool GetFreeParkingSpotLocation(out int idxParkingCateg, out int idxParkingIdxInCateg, ref Vector3 pos, ref Vector3 eulers, bool closestToRefPos = false)
	{
		idxParkingCateg = default(int);
		idxParkingIdxInCateg = default(int);
		return false;
	}

	public bool IsInsidePerimeter(Vector3 posWS)
	{
		return false;
	}

	public Useful.DualDataInt IsAircraftOnOrApproaching(AircraftPhysics aircraft, float distLimApproach = 8000f)
	{
		return default(Useful.DualDataInt);
	}

	public bool HasTrafficRoutesOfType(byte flagTrafficRoutes)
	{
		return false;
	}

	public ScheduledTraffic AddScheduledTraffic(TrafficManager.RouteMovableItem route, float startTime, float endTime, int aircraftType)
	{
		return null;
	}

	public void RemScheduledTraffic(ScheduledTraffic st)
	{
	}

	public void RemScheduledTraffic(int aircraftId, bool remPairAlso = false)
	{
	}

	public ScheduledTraffic HasScheduledTrafficFor(int aircraftId)
	{
		return null;
	}

	public float CanAddScheduledTraffic(float startTime, float endTime, float timeGap)
	{
		return 0f;
	}

	public void GetNumAircraftOfType(float timeNow, out int numType0, out int numType1)
	{
		numType0 = default(int);
		numType1 = default(int);
	}

	public int GetNumScheduledTraffic(float timeNow)
	{
		return 0;
	}

	public int GetNumScheduledTraffic(bool inbound, bool outbound)
	{
		return 0;
	}

	public ScheduledTraffic FindFirstTimeWindowInScheduledTraffic(ref float startTime, ref float timeWindow, out int departArriveScore)
	{
		departArriveScore = default(int);
		return null;
	}

	public Vector2 FindClosestTimeWindow(float startTime, float endTime, float timeGap, out int departArriveScore, out ScheduledTraffic stPrev)
	{
		departArriveScore = default(int);
		stPrev = null;
		return default(Vector2);
	}

	private int ScoreDepartArriveInTimeWindow(int before, int after)
	{
		return 0;
	}

	public bool ShouldSpawnAircraftToScheduledTraffic(ScheduledTraffic st, float timeNow)
	{
		return false;
	}

	public bool TryDelayScheduledTraffic(ScheduledTraffic st, float delayTime, bool delayPair = true)
	{
		return false;
	}

	public LinkedListNode<ScheduledTraffic> GetFirstScheduledTrafficNode()
	{
		return null;
	}

	public ScheduledTraffic GetFirstScheduledTraffic()
	{
		return null;
	}

	public ScheduledTraffic GetLastScheduledTraffic()
	{
		return null;
	}

	public float SeekTimeWindowBetweenScheduledTraffic(float timeNow, ref float timeWindow)
	{
		return 0f;
	}

	public void DebugLogTrafficSchedule(float timeNow)
	{
	}
}
