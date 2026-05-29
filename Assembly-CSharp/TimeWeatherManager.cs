using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class TimeWeatherManager : MonoBehaviour
{
	[Serializable]
	public sealed class TimeOfDayPreset
	{
		public string Description;

		public int UniqueId;

		public string DomeTexName;

		public float DomeAndWaterRotation;

		public Color FogColor;

		public float FogLimit;

		public Color AmbientLightColor;

		public Color AmbientEquatorLightColor;

		public Color AmbientGroundLightColor;

		public float AmbientLightIntensity;

		public float LightContainerAzimuth;

		public float MainLightElevation;

		public Color MainLightColor;

		public float MainLightIntensity;

		public float MainLightShadow;

		public bool MainLightPerPixel;

		public Color WaterHorizonColor;

		public float WaterReflectiveRadius;

		public Color WaterShadowColor;

		public float WaterShadowIntensity;

		public TimeOfDayPreset()
		{
		}

		public TimeOfDayPreset(int uniqueId, string description)
		{
		}
	}

	[Serializable]
	public sealed class WeatherPreset
	{
		public string Description;

		public int UniqueId;

		public float FogDensity;

		public float Rain;

		public float Snow;

		public float Lightning;

		public Vector3 WindForce;

		public float FogDensityLerp
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public WeatherPreset()
		{
		}

		public WeatherPreset(int uniqueId, string description)
		{
		}

		public float GetWindHeading()
		{
			return 0f;
		}

		public float GetWindStrengthNormalized()
		{
			return 0f;
		}
	}

	public enum VisibilityDescr
	{
		Low = 0,
		Limited = 1,
		Moderate = 2,
		Optimal = 3
	}

	public enum TimeOfDayDescr
	{
		Sunrise = 0,
		Morning = 1,
		Noon = 2,
		Day = 3,
		Evening = 4,
		Sunset = 5,
		Night = 6
	}

	[Flags]
	public enum WeatherDescr
	{
		Clear = 0,
		Rain = 1,
		Snow = 2,
		Wind = 4,
		Lightning = 8,
		Light = 0x10,
		Heavy = 0x20,
		Mild = 0x40,
		Strong = 0x80
	}

	public enum Season
	{
		Summer = 0,
		Autumn = 1,
		Winter = 2,
		Spring = 3
	}

	[Serializable]
	public class ThunderSound
	{
		public AudioClip Clip;

		[Range(0f, 1f)]
		public float Volume;

		[Range(0f, 2f)]
		public float BuildupTime;

		[Range(-1f, 1f)]
		public int SideFactor;

		[Range(0f, 2f)]
		public int DistFactor;

		[HideInInspector]
		public int NumPlays;
	}

	public Light MainLight;

	public Transform LimitedLightDir;

	public MeshFilter DomeMesh;

	public MeshFilter WaterMesh;

	public Material WaterMaterial;

	public Material ShadowOnWaterMaterial;

	public GameObject EditorWaterCollider;

	public Transform Underwater;

	public float UnderwaterShowBelowHeight;

	public Material UnderwaterMaterial;

	public Material UnderwaterCapMaterial;

	public Color DefaultUnderwaterColor;

	public Transform Wind;

	public AudioClip WindySoundClip;

	public float WindySoundMaxVolume;

	public ParticleSystem Lightning;

	public float LgtnMinRange;

	public float LgtnMaxRange;

	public float LgtnMinTimespan;

	public float LgtnMaxTimespan;

	public float LgtnVarTimespan;

	public float LgtnPartLifetimeMin;

	public float LgtnPartLifetimeMax;

	public float LgtnPartSizeMin;

	public float LgtnPartSizeMax;

	public ThunderSound[] ThunderSounds;

	public GameObject ThunderPrefab;

	public float[] BaseTemperaturesPerSeason;

	[Space(5f)]
	public List<TimeOfDayPreset> TimeOfDayPresets;

	[Space(5f)]
	public List<WeatherPreset> WeatherPresets;

	[SerializeField]
	[HideInInspector]
	private TimeOfDayPreset crtTDPreset;

	[HideInInspector]
	[SerializeField]
	private WeatherPreset crtWPreset;

	[HideInInspector]
	[SerializeField]
	private Quaternion rotDivision;

	[HideInInspector]
	[SerializeField]
	private Vector3 dir45H;

	[HideInInspector]
	[SerializeField]
	private Vector3 dir45Up;

	private float coolOffLightningTimer;

	private float flashLightningTimer;

	private float angHalfRangeLightning;

	private static float MaxRadius;

	private const float WaterMinRadius = 2000f;

	private const float DownOffset = 100f;

	private const int NumDivisions = 36;

	private const int AngDivision = 10;

	private const float DirUVLengthFull = 0.495f;

	private const float DirUVLengthHalf = 0.2475f;

	private static readonly Vector4 TangentWater;

	private const float UnderwaterDepthMove = 50f;

	public const float MaxWindStrength = 9f;

	public const float MinFogDensity = 6E-05f;

	public const float MaxFogDensity = 0.002f;

	private static readonly string SubFolderDomeTextures;

	public float WindStrength => 0f;

	public float WindStrengthNormalized => 0f;

	public Vector3 WindDirection => default(Vector3);

	public Vector3 WindForceVector => default(Vector3);

	public float PerceivedLightIntens { get; private set; }

	public float ParticlesLightFactor { get; private set; }

	public Color ParticlesColorFactor { get; private set; }

	public bool IsNight { get; private set; }

	public bool IsFoggy { get; private set; }

	public bool LowLighting { get; private set; }

	public float FogLimit => 0f;

	public float AmbientTemperature { get; private set; }

	public int LightModificationCount { get; private set; }

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	public TimeOfDayPreset GetTimeOfDayPreset(int uniqueId)
	{
		return null;
	}

	public void ApplyTimeOfDayPreset(int uniqueId)
	{
	}

	private void SetLightParamsFromPreset(bool onApplyTimeOfDay, Texture2D domeTex = null)
	{
	}

	private void SetLightParamsForLightning(Vector3 lightNormal)
	{
	}

	public void EditorModifyTimeOfDayPreset(TimeOfDayPreset preset)
	{
	}

	public WeatherPreset GetWeatherPreset(int uniqueId)
	{
		return null;
	}

	public void ApplyWeatherPreset(int uniqueId, bool isMission = false)
	{
	}

	public void EditorModifyWeatherPreset(WeatherPreset preset)
	{
	}

	public void ApplyAmbientConditions(Season season)
	{
	}

	public TimeOfDayDescr GetTimeOfDayDescription(TimeOfDayPreset preset)
	{
		return default(TimeOfDayDescr);
	}

	public TimeOfDayDescr GetTimeOfDayDescription(int uniqueId)
	{
		return default(TimeOfDayDescr);
	}

	public VisibilityDescr GetVisibilityDescription(WeatherPreset preset)
	{
		return default(VisibilityDescr);
	}

	public VisibilityDescr GetVisibilityDescription(int uniqueId)
	{
		return default(VisibilityDescr);
	}

	public WeatherDescr GetWeatherDescription(WeatherPreset preset)
	{
		return default(WeatherDescr);
	}

	public WeatherDescr GetWeatherDescription(int uniqueId)
	{
		return default(WeatherDescr);
	}

	public Color GetAmbientLightColorScaled(float factor = 1f)
	{
		return default(Color);
	}

	private void Update()
	{
	}

	private void UpdateWaterWaves()
	{
	}

	private void UpdateLightning(float dt)
	{
	}

	private void OnWorldRepositioned(Vector3 deltaVector)
	{
	}

	private void OnCamMoved(FollowCams followCams)
	{
	}

	public void InstantDomeModification(float distFarClipPlane = 0f)
	{
	}

	private void ConstructMeshes()
	{
	}
}
