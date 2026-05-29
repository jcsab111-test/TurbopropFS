using System;
using System.Collections.Generic;
using UnityEngine;

public class FuelingManager : MonoBehaviour
{
	[Serializable]
	public sealed class AirTankerData
	{
		public AircraftTanker AirTanker;

		public int MsObjUniqueId;

		public int MsObjUsableUniqueId;

		public int MarkerUniqueId;

		public bool Assigned;

		public void CreateTanker(FuelingManager manager, Vector3 tankerPos, Vector3 tankerDir)
		{
		}

		public void AssignTanker(bool addMarker = true)
		{
		}

		public void DestroyTanker()
		{
		}

		public void UnAssignTanker()
		{
		}

		public void Clear()
		{
		}

		private void Unmark()
		{
		}
	}

	[Serializable]
	public sealed class SpecificHosePrefab
	{
		public GameObject Prefab;

		public string[] IdentifierNames;
	}

	public FuelStation[] FuelStations;

	[Space(5f)]
	public string NamePrefabAirTanker;

	public string NamePrepPrmsAirTanker;

	public float SpeedAirTankerKMH;

	public float AverageDistFlownWhenRefueling;

	public AirTankerData[] AirTankers;

	public Airport[] AirportsTankerGoesTo;

	[Space(5f)]
	public GameObject HoseCurvedPrefab;

	public GameObject HoseCurvedTwist18Prefab;

	[Space(3f)]
	public SpecificHosePrefab[] HosePrefabs;

	[Space(3f)]
	public GameObject HoseProceduralPrefab;

	public Transform HoseProceduralSection;

	private float dtPile;

	private List<ArrayR<GameObject>> hoses;

	private Vector3[] VertsSectionProceduralHose;

	private readonly Vector2 UVsProceduralHose;

	private static readonly string ProceduralSectionName;

	private void Awake()
	{
	}

	public void Clear()
	{
	}

	private void Update()
	{
	}

	public AirTankerData AssignOrSpawnAirTanker(AircraftPhysics aircraftToRefuel)
	{
		return null;
	}

	public void UnAssignAirTanker(FuelSupplier airTanker)
	{
	}

	public void ConstructHose(FuelStation supplier, FuelSystem receiver)
	{
	}

	private GameObject InstantiateHoseSegment(GameObject prefab, Transform parent, Transform connection, Vector3 dirNorm = default(Vector3))
	{
		return null;
	}

	private void FillMeshProceduralHoseSegment(GameObject hoseProcedural, FuelStation supplier, Transform connectionTo)
	{
	}

	public void DestroyHose(FuelStation supplier, bool alsoResetParts = true)
	{
	}

	private void DestroyHoseSections(ArrayR<GameObject> hoseAssembly)
	{
	}
}
