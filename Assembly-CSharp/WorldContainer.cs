using System;
using UnityEngine;

public class WorldContainer : MonoBehaviour
{
	public enum IslandsEnum
	{
		MainIsland = 0,
		Archipelago = 1
	}

	[Serializable]
	public sealed class Lake
	{
		public float WaterLevel;

		public RectSrl[] SubAreas;

		[HideInInspector]
		public RectSrl FullArea;

		public void Init()
		{
		}

		public bool IsInside(Vector2 pos2D)
		{
			return false;
		}
	}

	[Space(5f)]
	public IslandGrid[] Islands;

	[Space(5f)]
	public Airport[] Airports;

	[Space(5f)]
	public Lake[] Lakes;

	[Space(5f)]
	public ExplicitInitBehaviour[] ItemsInitOnMissionStart;

	[Space(5f)]
	public float HighestPeak;

	[Space(5f)]
	public ParticleSystem SignalLights;

	private int crtSeason;

	private Airport litAirport;

	private float changingParticles;

	private int idxFirstParticle;

	private int crtIdxParticle;

	private ParticleSystem.Particle[] bufferParticles;

	private const float TimeTryRefreshParticles = 2f;

	public Vector3 Origin => default(Vector3);

	public Vector4 Origin4 => default(Vector4);

	public float OriginY => 0f;

	public float SafePeakY => 0f;

	public float TimeNow => 0f;

	private void Awake()
	{
	}

	public void Clear()
	{
	}

	private void Update()
	{
	}

	public void SetIslandsMaterialsQuality(bool bump, int numSplats = 3)
	{
	}

	public void InitItemsOnMissionStart(TimeWeatherManager.Season season)
	{
	}

	public Vector3 ConvertToWorldCont(Vector3 pointWorldSpace)
	{
		return default(Vector3);
	}

	public Vector3 ConvertToWorldSpace(Vector3 pointWorldCont)
	{
		return default(Vector3);
	}

	public void AddSignalLight(Vector3 contLocation, float size, Color color)
	{
	}

	public float GetWaterY(Vector3 pointWorldSpace)
	{
		return 0f;
	}

	public Airport GetClosestAirport(PhysSystem phys, float secondsAhead = 4f, bool accessibleOnly = true)
	{
		return null;
	}

	public Airport GetClosestAirport(Vector3 pos, bool accessibleOnly = true, byte flagTrafficRoutesOnly = 0)
	{
		return null;
	}
}
