using System.Collections.Generic;
using UnityEngine;

public class PathsManager : MonoBehaviour
{
	public GameObject PathPrefab;

	public GameObject PathPointPrefab;

	public GameObject PathSegmentPrefab;

	[HideInInspector]
	public List<Path> Paths;

	[HideInInspector]
	public Transform TestPathStart;

	[HideInInspector]
	public Transform TestPathEndOrCenter;

	public const int MissionPathsBaseId = 4000;

	public const int CargoPathsBaseId = 6000;

	public const int TransitPathsBaseId = 8000;

	[HideInInspector]
	public bool InGame;

	[HideInInspector]
	public int GizmosScale;

	[HideInInspector]
	public int NextPathId;

	[HideInInspector]
	public bool PathsListExpanded;

	public static float SafeMaxSlopeUp => 0f;

	public static float SafeMaxSlopeDown => 0f;

	public static float ComputeDistToFlat(Vector3 startDir, float radius, float slopeCoef)
	{
		return 0f;
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public Path GetPathById(int pathId)
	{
		return null;
	}

	public Path CreateAndAddPath(int pathId, Vector3 position, Transform parent = null)
	{
		return null;
	}

	public void DestroyAndRemovePath(Path path = null, int pathId = -1)
	{
	}

	public void RegisterUnregisterPrefabPath(Path prefabPath, bool register)
	{
	}

	public Path GenerateTurnPath(int pathId, Vector3 startPos, Vector3 startDir, float endAltitude, Vector3 endDir, float radius, float distPrep, float slopeCoef, float distTotal = float.MaxValue, bool flight = true)
	{
		return null;
	}

	public Path GenerateGoToPath(int pathId, Vector3 startPos, Vector3 startDir, Vector3 endPos, Vector3 endDir, float radius, float distPrep, float slopeCoef, bool flight = true, bool canTransition = true)
	{
		return null;
	}

	public Path GenerateSpiralPath(int pathId, Vector3 startPos, Vector3 startDir, float endAltitude, float side, float radius, float distPrep, float slopeCoef)
	{
		return null;
	}

	private Path GeneratePath(int pathId, Vector3 startPos, Vector3 startDir, float endAltitude, Vector3 endPos, Vector3 endDir, float param, float radius, float distPrep, float slopeCoef, bool flight = true, bool append = false)
	{
		return null;
	}

	public Path GenerateOrbitPathEx(int pathId, Vector3 startPos, Vector3 startDir, Vector3 center, float radiusIn, float radiusOut, float heightIncreaseWithRad, float speedLimitKmh)
	{
		return null;
	}

	public Path GenerateOrbitPath(int pathId, Vector3 startPos, Vector3 startDir, Vector3 center, float radiusIn, float radiusOut, float speedLimitKmh)
	{
		return null;
	}

	public void RefreshGizmosScale()
	{
	}
}
