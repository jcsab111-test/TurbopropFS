using System;
using System.Collections.Generic;
using UnityEngine;

public class IslandGrid : MonoBehaviour
{
	[Serializable]
	public sealed class GridObject
	{
		public string Params;

		public GameObject[] LODVersions;

		public Vector3 CenterLocalPos;

		private int activeLODIdx;

		private float[] sqDistances;

		private ObjectDetail objDetail;

		public float LastSqDist { get; private set; }

		public Vector3 Init(Transform gridTransform)
		{
			return default(Vector3);
		}

		public string ExtractName()
		{
			return null;
		}

		public void UseLOD(int levelLOD, IslandGrid island)
		{
		}

		public void Hide()
		{
		}

		public bool CheckInside(Transform gridTransform, Vector3 posWS)
		{
			return false;
		}

		public float EditorGetGizmoPrms(Transform gridTransform, int levelLOD, ref Vector3 center)
		{
			return 0f;
		}
	}

	[Serializable]
	public sealed class GridCell
	{
		public int Ix;

		public int Iz;

		public Vector3 LocalCenter;

		public List<GridObject> GridObjects;

		private int updateMarker;

		private int crtLevelLOD;

		public GridCell(int ix, int iz, float size)
		{
		}

		public void UseLOD(int levelLOD, int updateMarker, IslandGrid island)
		{
		}
	}

	private struct CoordsCell
	{
		public int Ix0;

		public int Iz0;

		public int Ix1;

		public int Iz1;

		public int Ix2;

		public int Iz2;

		public CoordsCell(int ix0, int iz0, int ix1, int iz1, int ix2, int iz2)
		{
			Ix0 = 0;
			Iz0 = 0;
			Ix1 = 0;
			Iz1 = 0;
			Ix2 = 0;
			Iz2 = 0;
		}

		public static bool operator ==(CoordsCell c1, CoordsCell c2)
		{
			return false;
		}

		public static bool operator !=(CoordsCell c1, CoordsCell c2)
		{
			return false;
		}
	}

	public string UnlockId;

	public string DefaultAirportUnlockId;

	[Space(3f)]
	public string NameForUI;

	[Space(5f)]
	public float SizeGridCell;

	public int NumDivGrid;

	[HideInInspector]
	public double SizeGridCellInv;

	[HideInInspector]
	public int NumDivGridOver2;

	[Range(0.1f, 0.45f)]
	public float AreaFactor;

	public float DistForceUpdateLowAlt;

	public float DistForceUpdateHighAlt;

	[Space(5f)]
	public float LOD0BelowAltitude;

	public float LOD1BelowAltitude;

	[Space(5f)]
	public Vector3 CentroidOffset;

	public float ApproxTotalRadius;

	[Space(5f)]
	public Camera MainCamera;

	[Space(5f)]
	public GridObject[] GridObjects;

	[Space(5f)]
	public string NameBaseTerrainMaterial;

	public GameObject[] TerrainObjects;

	[Range(0f, 3f)]
	[Space(8f)]
	public int EditorShowDistSpheres;

	private GridCell[] gridCells;

	private int numGridCells;

	private CoordsCell crtCoordsCell;

	private int crtLODAltitude;

	private float crtDistPile;

	private float crtTimePile;

	private int crtUpdateMarker;

	private bool isShown;

	private float sqRadiusForHide;

	private float sqRadiusForShow;

	private float sqRadiusExclStop;

	private float sqRadiusExclWarn;

	private int toSetNumSplats;

	private bool toSetBump;

	private int toSetSeason;

	private static readonly string ObjectDetailStrMarker;

	private static readonly string BumpSuffix;

	private static readonly string DiffuseSuffix;

	public Vector3 Centroid => default(Vector3);

	public bool HasExclusionZone => false;

	public bool IsInitialized => false;

	public Vector3 LocalCamPos { get; private set; }

	public float DistCoefSqLOD { get; private set; }

	public bool IsDistForceUpdated { get; private set; }

	private void Awake()
	{
	}

	private void OneTimeInit()
	{
	}

	public void InitOnMissionStart()
	{
	}

	private void Update()
	{
	}

	private void CheckInsideExclusionZone(float sqDist)
	{
	}

	private int GetGridCellIndex(Vector3 localPos)
	{
		return 0;
	}

	private int GetGridCellIndex(int ix, int iz)
	{
		return 0;
	}

	private void GetRelativeCoords(Vector3 localPos, out int ix, out int iz)
	{
		ix = default(int);
		iz = default(int);
	}

	private CoordsCell GetRelativeCoords(Vector3 localPos)
	{
		return default(CoordsCell);
	}

	private bool AreRelativeCoordsValid(int ix, int iz)
	{
		return false;
	}

	private bool IsCellIndexValid(int cellIdx)
	{
		return false;
	}

	public void SetMaterialsQuality(bool bump, int numSplats, int season)
	{
	}

	public GridObject FindGridObject(string nameGridObj)
	{
		return null;
	}

	public bool CheckInsideGridObj(GridObject gridObj, Vector3 posWS)
	{
		return false;
	}
}
