using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

public static class Useful
{
	public enum MajorComponents
	{
		None = 0,
		FollowCams = 1,
		WorldContainer = 2,
		TimeWeatherMng = 3,
		HeightGrid = 4,
		UIManager = 5
	}

	public delegate void SimpleEventHandler();

	public struct DualDataInt
	{
		public int Data1;

		public int Data2;

		public DualDataInt(int data1, int data2)
		{
			Data1 = 0;
			Data2 = 0;
		}
	}

	public struct TripleDataInt
	{
		public int Data1;

		public int Data2;

		public int Data3;

		public TripleDataInt(int data1, int data2, int data3)
		{
			Data1 = 0;
			Data2 = 0;
			Data3 = 0;
		}
	}

	public struct QuadDataFloat
	{
		public float Data1;

		public float Data2;

		public float Data3;

		public float Data4;
	}

	[Serializable]
	public sealed class Averager
	{
		public float CrtAverage;

		public int CrtNumDataPoints;

		public void Reset()
		{
		}

		public void Reset(float startValue)
		{
		}

		public void AddDataPoint(float dataPoint)
		{
		}

		public void AddDataPoint(float dataPoint, int limitDataPoints)
		{
		}
	}

	[Serializable]
	public sealed class AveragerVector3
	{
		public Vector3 CrtAverage;

		public int CrtNumDataPoints;

		public void Reset()
		{
		}

		public void Reset(Vector3 startValue)
		{
		}

		public void AddDataPoint(Vector3 dataPoint)
		{
		}

		public void AddDataPoint(Vector3 dataPoint, int limitDataPoints)
		{
		}
	}

	[Serializable]
	public sealed class Area
	{
		public Transform CenterTrans;

		public Vector3 Extents;

		public bool CheckInside(Vector3 worldPos)
		{
			return false;
		}

		public bool CheckInsidePlanar(Vector3 worldPos)
		{
			return false;
		}

		public QuadDataFloat ComputeMinMax()
		{
			return default(QuadDataFloat);
		}
	}

	public enum ElemName
	{
		X = 0,
		Y = 1,
		Z = 2,
		XY = 3,
		XZ = 4,
		YZ = 5,
		XYZ = 6
	}

	[Serializable]
	public struct EventReceivers
	{
		public GameObject ReceiverObject;

		public string CallbackFunction;

		public bool IsInactive => false;

		public void SetObjectAndFunc(GameObject receiver, string function)
		{
		}

		public void SendMessage(object value, GameObject senderObject = null)
		{
		}
	}

	public enum UnitsStandard
	{
		Metric = 0,
		Aviation = 1,
		Imperial = 2,
		None = 99
	}

	public enum ColorElemName
	{
		A = 0,
		R = 1,
		G = 2,
		B = 3,
		RGB = 4
	}

	public enum MobileControlMethod
	{
		Joystick = 0,
		Tilt = 1,
		TiltAndJoystick = 1,
		Circular = 2,
		TiltAndCircular = 3,
		Angle = 2,
		AngSpeed = 3,
		Elevation = 4
	}

	private class CrashMarker
	{
		public string Name;

		public int Branch;

		public int Iteration;
	}

	public static FollowCams UseFollowCams;

	public static WorldContainer UseWorldContainer;

	public static TimeWeatherManager UseTimeWeatherMng;

	public static HeightGrid UseHeightGrid;

	public static UIManager UseUIManager;

	public static PanelGame UseGamePanel;

	public static MissionsManager UseMissionsMng;

	public static PathsManager UsePathsManager;

	public static TrafficManager UseTrafficManager;

	public static CommonSFXManager UseSFXManager;

	public static CommonMatManager UseMatManager;

	public static FuelingManager UseFuelingManager;

	public static CargoManager UseCargoManager;

	public static WarManager UseWarManager;

	public static AmmoTargetsManager UseAmmoTargetsMng;

	public static DamagedPartsManager UseDamagedPartsMng;

	public static float UseScreenAspect;

	public static float UseUIScreenHeight;

	public static float UseUIMaxSidesOffset;

	public static float UseUISidesOffset;

	public static float UseUIBottomOffsetMenu;

	public static float UseUIBottomOffsetGame;

	public static readonly string TagUntagged;

	public static readonly string TagWreckNoDamageableCollisions;

	public static readonly string TagWreckMassColliderPrefix;

	public static readonly string TagStartsOff;

	public static readonly string TagStartsOnlyOne;

	public static readonly string TagLadder;

	public static readonly string DefaultLayerName;

	public const int IgnoreRaycastLayer = 2;

	public const int PathsLayer = 17;

	private static int terrainLayer;

	public static readonly string TerrainsLayerName;

	private static int waterLayer;

	public static readonly string WaterLayerName;

	private static int runwayLayer;

	public static readonly string RunwayLayerName;

	private static int structuresLayer;

	public static readonly string StructuresLayerName;

	private static int aircraftLayer;

	public static readonly string AircraftLayerName;

	private static int vehiclesLayer;

	public static readonly string VehiclesLayerName;

	private static int personsLayer;

	public static readonly string PersonsLayerName;

	private static int proxyCollidersLayer;

	public static readonly string ProxyCollidersLayerName;

	private static int proxyCollPersOnlyLayer;

	public static readonly string ProxyCollPersOnlyLayerName;

	private static int cargoItemsLayer;

	public static readonly string CargoItemsLayerName;

	private static int wrecksLayer;

	public static readonly string WrecksLayerName;

	private static int nearRenderLayer;

	private static int farRenderLayer;

	private static int ignoreAllOthersLayer;

	public static readonly string IgnoreAllOthersLayerName;

	private static int ignoreCtrlLayer;

	public static readonly string IgnoreCtrlLayerName;

	private static int maskEnviro;

	private static int maskProxyFullPerson;

	private static int maskFullPersonAndCargo;

	private static int maskMovableItems;

	public static float Gravity;

	public static UnitsStandard UnitsMeasureStandard;

	public static float CollisionWarnTime;

	public static bool BlobSahdows;

	public static bool TerrainBump;

	public static bool IsRenderingInTexture;

	public static float FlickerAnim;

	public static bool FlickerOn;

	public static bool BreakpointTestFlag;

	public const float SmallNumber = 1E-06f;

	public static readonly CultureInfo CInfo;

	public static readonly char[] SeparatorDash;

	public static readonly char[] SeparatorSpace;

	public static readonly char[] SeparatorSlash;

	public static readonly char[] SeparatorSemicolon;

	public static readonly char[] SeparatorSpaceAndSlash;

	public static readonly char[] SeparatorChars;

	public static StringBuilder StrBuilder;

	public const float SecondsToMinutes = 1f / 60f;

	private static RealDTUpdate realDtUpdate;

	private static bool isAppQuiting;

	public const float PIp2 = (float)Math.PI / 2f;

	public static int PressAndReleaseIdBrakes;

	public static int PressAndReleaseIdBrakesVeh;

	public static int PressAndReleaseIdDecoys;

	public static int PressAndReleaseIdJATOL;

	public static int PressAndReleaseIdFire;

	private static float TimeRollerLastSoundPlayed;

	public const float Not2DSound = -99f;

	public const float Not3DSound = 99f;

	public const float MItoM = 1609.3f;

	public const float NMItoM = 1852f;

	public const float MStoKMH = 3.6f;

	public const float MStoMPH = 2.23694f;

	public const float MStoKN = 1.94384f;

	public const float MtoFT = 3.28084f;

	public const float MtoKM = 0.001f;

	public const float MtoMI = 0.00062138814f;

	public const float MtoNMI = 0.0005399568f;

	public const float KMtoMI = 0.62138814f;

	public const float KMtoNMI = 0.5399568f;

	public const float KMHtoMS = 5f / 18f;

	public const float KMHtoMPH = 0.6213722f;

	public const float KMHtoKN = 0.5399556f;

	public const float RPMtoDegS = 6f;

	public const float Dist1Km = 1000f;

	public const float Dist2Km = 2000f;

	public const float Dist3Km = 3000f;

	public const float Dist4Km = 4000f;

	public const float Dist5Km = 5000f;

	public const float Dist10Km = 10000f;

	public const float Dist1KmSq = 1000000f;

	public const float Dist2KmSq = 4000000f;

	public const float Dist3KmSq = 9000000f;

	public const float Dist4KmSq = 16000000f;

	public const float Dist5KmSq = 25000000f;

	public const float Dist10KmSq = 100000000f;

	public const float ColorByteToFloat = 0.003921569f;

	public static readonly Color ColorEmpty;

	public static MobileControlMethod RollInputType;

	public static MobileControlMethod RollOutputType;

	public static float RollSmoothness;

	public static float RollSensitivity;

	public static Vector2[] RollInputOutput;

	private const float RollMedInputFactor = 0.4f;

	public const float RollAngleMaxInput = 90f;

	public const float RollMedOutput = 90f;

	public const float RollMaxOutput = 150f;

	public static MobileControlMethod PitchInputType;

	public static MobileControlMethod PitchOutputType;

	public static bool PitchInvert;

	public static float PitchSmoothness;

	public static float PitchSensitivity;

	public static Vector2[] PitchInputOutput;

	private const float PitchMedInputFactor = 0.2f;

	public const float PitchAngleMaxInput = 90f;

	public const float PitchMaxOutput = 90f;

	public static MobileControlMethod SteerInputType;

	public static bool SteerDependsOnSpeed;

	public static bool SteerSmooth;

	public static float SteerSensitivity;

	public const float MinSteeringWheelAngle = 45f;

	public const float MaxSteeringWheelAngle = 135f;

	public static float MoveSensitivity;

	public static float RotateSensitivity;

	public static bool AutoCalibrate;

	private static Matrix4x4 tiltCalibrationMatrix;

	private static float averageElevationInput;

	private static List<CrashMarker> crashMarkers;

	public static bool CrashMonitoringEnabled;

	public static bool IsDesktopApp { get; private set; }

	public static bool UseTouchControls { get; set; }

	public static GameObject UseTempMissionObject => null;

	public static Transform UseTempMissionTransform => null;

	public static Mission UseCrtMission => null;

	public static Controllable UseCrtControllable => null;

	public static MarkersDisplay UseMarkDisplay => null;

	public static WarningsDisplay UseWarnDisplay => null;

	public static float UseOriginY => 0f;

	public static Vector3 UseOrigin => default(Vector3);

	public static Transform UseWorldTransform => null;

	public static float UseMaxViewingDistance => 0f;

	public static float UseDistCoefLOD => 0f;

	public static float UseDistCoefSqLOD => 0f;

	public static Color UseColorSelectedStandard => default(Color);

	public static Color UseColorWarningStandard => default(Color);

	public static Color UseColorBadStandard => default(Color);

	public static int TerrainsLayer => 0;

	public static int WaterLayer => 0;

	public static int RunwayLayer => 0;

	public static int StructuresLayer => 0;

	public static int AircraftLayer => 0;

	public static int VehiclesLayer => 0;

	public static int PersonsLayer => 0;

	public static int ProxyCollidersLayer => 0;

	public static int ProxyCollPersOnlyLayer => 0;

	public static int CargoItemsLayer => 0;

	public static int WrecksLayer => 0;

	public static int NearRenderLayer => 0;

	public static int FarRenderLayer => 0;

	public static int IgnoreAllOthersLayer => 0;

	public static int IgnoreCtrlLayer => 0;

	public static int MaskEnviro => 0;

	public static int MaskProxyFullPerson => 0;

	public static int MaskFullPersonAndCargo => 0;

	public static int MaskMovableItems => 0;

	public static float RealDT => 0f;

	public static bool IsApplicationQuitting => false;

	public static float SoundMasterVolume { get; private set; }

	public static float MusicMasterVolume { get; private set; }

	public static bool IsTiltCalibrated { get; set; }

	public static MonoBehaviour GetMajorComponent(MajorComponents comp)
	{
		return null;
	}

	public static void UseWarningMessage(WarningsDisplay.WarnType warnType)
	{
	}

	public static bool UseCustomItem(FFParamType itemType, GameObject gameObjReference = null)
	{
		return false;
	}

	public static void UseTrafficItemVisibleOnMap(MonoBehaviour monoBehaviour, float timeRemainVisible)
	{
	}

	public static void UseScreenSafeArea(float maxBottomOffsetMenu = 12f, float maxBottomOffsetGame = 28f)
	{
	}

	public static void UseDebugLabel(float debugValue)
	{
	}

	public static void UseDebugLabel(string debugString)
	{
	}

	public static float ExtractMassFromCollidersTag(Collider coll)
	{
		return 0f;
	}

	public static void SetTagToObjAndAllItsChildren(GameObject obj, string tag)
	{
	}

	public static int GetLayerBitwiseMask(int layer)
	{
		return 0;
	}

	public static bool CheckLayerAgainstMask(int layer, int mask)
	{
		return false;
	}

	public static void ClearStrBuilder()
	{
	}

	public static string TimeString(float timeInMinutes)
	{
		return null;
	}

	public static string TimeStringSec(float timeInSeconds)
	{
		return null;
	}

	public static void SetRealDTUpdate(RealDTUpdate rdtu)
	{
	}

	public static void SetApplicationQuitting()
	{
	}

	static Useful()
	{
	}

	public static void SetThreadCulture()
	{
	}

	public static bool IsOdd(int number)
	{
		return false;
	}

	public static int Sign(int number)
	{
		return 0;
	}

	public static int Sign(float number)
	{
		return 0;
	}

	public static float TryParseFloat(string str)
	{
		return 0f;
	}

	public static int TryParseInt(string str)
	{
		return 0;
	}

	public static Vector3 Normalize2D(Vector2 v, out float len)
	{
		len = default(float);
		return default(Vector3);
	}

	public static Vector3 Normalize3D(Vector3 v, out float len)
	{
		len = default(float);
		return default(Vector3);
	}

	public static float Length2D(Vector2 v)
	{
		return 0f;
	}

	public static float Length2DSq(Vector2 v)
	{
		return 0f;
	}

	public static float LengthPlanar(Vector3 v)
	{
		return 0f;
	}

	public static float LengthPlanarSq(Vector3 v)
	{
		return 0f;
	}

	public static float DotPlanar(Vector3 v1, Vector3 v2)
	{
		return 0f;
	}

	public static float Cross2D(Vector2 lhs, Vector2 rhs)
	{
		return 0f;
	}

	public static float CrossPlanar(Vector3 lhs, Vector3 rhs)
	{
		return 0f;
	}

	public static float TanAnglePlanarVectors(Vector3 v1, Vector3 v2)
	{
		return 0f;
	}

	public static Vector2 GetPlanarVector2D(Vector3 vector, bool normalize = false)
	{
		return default(Vector2);
	}

	public static Vector3 GetPlanarVector(Vector3 vector)
	{
		return default(Vector3);
	}

	public static Vector3 GetPlanarVector(Vector3 vector, bool normalize)
	{
		return default(Vector3);
	}

	public static float GetVectorHeading(Vector3 vector)
	{
		return 0f;
	}

	public static Vector3 RotateVectorInPlane90(Vector3 vector, float signTurn)
	{
		return default(Vector3);
	}

	public static Vector3 RotateVectorInPlane(Vector3 vector, float angle)
	{
		return default(Vector3);
	}

	public static Vector2 RotateVector2D(Vector2 vector, float angle)
	{
		return default(Vector2);
	}

	public static float ClampAngle(float angle, float lowerLimit = -360f)
	{
		return 0f;
	}

	public static float ClampAngle180(float angle)
	{
		return 0f;
	}

	public static float ClampAngle(float angle, float min, float max)
	{
		return 0f;
	}

	public static int ChooseRandomFromArray(float[] arrayProbabilities, float sum = -1f)
	{
		return 0;
	}

	public static string HeadingString(float angle)
	{
		return null;
	}

	public static float GetOutputFromGraph(float xInput, Vector2[] graph)
	{
		return 0f;
	}

	public static float GetOutputFromUniformGraph(float xInput, Vector2[] graph)
	{
		return 0f;
	}

	public static Vector2 SolveTwoEquationsTwoUnknowns(float ax, float ay, float ac, float bx, float by, float bc)
	{
		return default(Vector2);
	}

	public static Vector2 SolveTwoEquationsTwoUnknownsDouble(float ax, float ay, float ac, float bx, float by, float bc)
	{
		return default(Vector2);
	}

	public static float SmoothBetweenTwo(float v1, float v2, float t)
	{
		return 0f;
	}

	public static float PlayAnimation(Animation animation, AnimationState animState, bool playForward = true)
	{
		return 0f;
	}

	public static float PlayAnimation(Animation animation, string animClipName, int animLayer, bool playForward = true)
	{
		return 0f;
	}

	public static float GetTraverseAngle(Transform pivot, Transform pivotParent = null)
	{
		return 0f;
	}

	public static float GetElevationAngle(Transform pivot, Transform pivotParent = null)
	{
		return 0f;
	}

	public static bool IntersectRays(out Vector3 posInters, Vector3 pos1, Vector3 dir1, Vector3 pos2, Vector3 dir2)
	{
		posInters = default(Vector3);
		return false;
	}

	public static bool IntersectPlanarRays(out Vector3 posInters, Vector3 pos1, Vector3 dirPlanar1, Vector3 pos2, Vector3 dirPlanar2)
	{
		posInters = default(Vector3);
		return false;
	}

	public static float IntersectPlane(Vector3 pos, Vector3 dir, Vector3 planeOrigin, Vector3 planeNorm)
	{
		return 0f;
	}

	public static float IntersectPlane(Vector3 pos, Vector3 dir, Transform planeTr, Vector4 extents)
	{
		return 0f;
	}

	public static float TangentCirclePlanar(Vector3 pos, Vector3 dir, Vector3 posLine, Vector3 dirLine, ref float distApexToTangent)
	{
		return 0f;
	}

	public static float TangentCirclePlanar(Vector3 pos, Vector3 dir, Vector3 posLine, Vector3 dirLine, ref float distApexToTangent, ref Vector3 circleParam)
	{
		return 0f;
	}

	public static float TangentCirclePlanar(Vector3 pos, Vector3 dir, Vector3 posLine, Vector3 dirLine, ref float distApexToTangent, ref Vector3 circleCenter, ref Vector3 circlePosTangentLineOrApex, int fill = 2)
	{
		return 0f;
	}

	public static bool TangentsTwoCirclesPlanar(ref Vector3 val1, ref Vector3 val2, int sens1, int sens2, float radius)
	{
		return false;
	}

	public static Vector3 ComputeInterceptionPos(out bool interceptPossible, Vector3 ownPos, float ownSpeed, Vector3 targetPos, Vector3 targetVelocity, float targetSpeed = -1f)
	{
		interceptPossible = default(bool);
		return default(Vector3);
	}

	public static Vector3 ComputeInterceptionPos(out bool interceptPossible, Vector3 ownPos, float ownSpeed, Transform target, Vector3 targetPos = default(Vector3))
	{
		interceptPossible = default(bool);
		return default(Vector3);
	}

	public static Vector3 ComputePointOnBezier(Vector3 pStart, Vector3 pMid, Vector3 pEnd, float t)
	{
		return default(Vector3);
	}

	public static void SetChildToParentCentered(Transform child, Transform parent)
	{
	}

	public static void SetChildToParent(Transform child, Transform parent, Vector3 localPos, Quaternion localRot)
	{
	}

	public static Transform FindChildRecursive(Transform parent, string childName, int depthLimit = 10)
	{
		return null;
	}

	public static void ChangeTransformPos(Transform transform, ElemName elemName, params float[] vals)
	{
	}

	public static void ChangeTransformLocalPos(Transform transform, ElemName elemName, params float[] vals)
	{
	}

	public static void ChangeTransformForward(Transform transform, ElemName elemName, params float[] vals)
	{
	}

	public static void ChangeTransformEulers(Transform transform, ElemName elemName, params float[] vals)
	{
	}

	public static void ChangeTransformLocalEulers(Transform transform, ElemName elemName, params float[] vals)
	{
	}

	public static void ChangeTransformLocalScale(Transform transform, ElemName elemName, params float[] vals)
	{
	}

	public static void ChangeTransformLocalScaleNoZero(Transform transform, ElemName elemName, params float[] vals)
	{
	}

	public static Vector2 ChangeVector2(Vector2 p, ElemName elemName, params float[] vals)
	{
		return default(Vector2);
	}

	public static Vector3 ChangeVector3(Vector3 p, ElemName elemName, params float[] vals)
	{
		return default(Vector3);
	}

	public static Vector3 ChangeVector3NoZero(Vector3 p, ElemName elemName, params float[] vals)
	{
		return default(Vector3);
	}

	private static float EnsureNotZero(float val)
	{
		return 0f;
	}

	public static void CreateAxisSystem(Quaternion rot, out Vector3 axisFwd, out Vector3 axisUp, out Vector3 axisRight)
	{
		axisFwd = default(Vector3);
		axisUp = default(Vector3);
		axisRight = default(Vector3);
	}

	public static Vector3 TransformIntoAxisSystem(Vector3 posWS, Vector3 originWS, Vector3 axisFwd, Vector3 axisUp, Vector3 axisRight)
	{
		return default(Vector3);
	}

	public static Vector3 TransformIntoQuaternionSystem(Vector3 posWS, Vector3 originWS, Quaternion rot)
	{
		return default(Vector3);
	}

	public static Vector3 TransformOutOfQuaternionSystem(Vector3 posLocal, Vector3 originWS, Quaternion rot)
	{
		return default(Vector3);
	}

	public static int FindReceiverByFunctionName(EventReceivers[] evReceivers, string funcNameSearch)
	{
		return 0;
	}

	public static int FindAndSetReceiver(EventReceivers[] evReceivers, string funcNameSearch, GameObject newReceiver, string newFunc)
	{
		return 0;
	}

	public static void PlayClickButtonSound()
	{
	}

	public static void PlayRollerSound()
	{
	}

	public static void PlayRollerSoundLimited()
	{
	}

	public static void PlayOneSoundEffect(AudioClip clip, GameObject parentObj, Vector3 localPos, float volumeSelf, float pitch = 1f, float pan2D = -99f, float dopplerLevel = 99f, float minDist = 1f, float maxDist = 500f, float delay = 0f)
	{
	}

	public static AudioSource AddSoundEffect(GameObject owner, AudioClip clip, bool loop, float startVolumeSelf = 1f, float startPitch = 1f, bool playOnAwake = false, float pan2D = -99f, float dopplerLevel = 99f, float minDist = 1f, float maxDist = 500f)
	{
		return null;
	}

	public static AudioSource AddMusicSource(GameObject owner, AudioClip clip, float startVolumeSelf)
	{
		return null;
	}

	public static void RemoveSoundSource(AudioSource audioSrc = null, AudioClip clip = null)
	{
	}

	public static AudioSource FindSoundSourceByClip(AudioClip clip)
	{
		return null;
	}

	public static AudioSource SetSoundSourceForOneShotClips(GameObject owner, bool is3D, float pitch = 1f, float minDist = 1f, float maxDist = 500f)
	{
		return null;
	}

	public static float GetSoundSourceVolumeSelf(AudioSource audioSrc)
	{
		return 0f;
	}

	public static void ChangeSoundSourceVolumeSelf(AudioSource audioSrc, float volumeSelf)
	{
	}

	public static void ChangeSoundSourceVolumeSelf(AudioClip clip, float volumeSelf)
	{
	}

	public static void FadeOutSoundSourceVolumeSelf(AudioSource audioSrc, float lerp)
	{
	}

	public static void ChangeSoundMasterVolume(float volume)
	{
	}

	public static void ChangeMusicMasterVolume(float volume)
	{
	}

	public static float GetSpeedConversion()
	{
		return 0f;
	}

	public static float GetSpeedConversion(UnitsStandard units)
	{
		return 0f;
	}

	public static float GetSpeedConversionFromKMH()
	{
		return 0f;
	}

	public static float GetSpeedConversionFromKMH(UnitsStandard units)
	{
		return 0f;
	}

	public static float GetAltitudeConversion()
	{
		return 0f;
	}

	public static float GetAltitudeConversion(UnitsStandard units)
	{
		return 0f;
	}

	public static float GetDistanceConversion(bool close = false)
	{
		return 0f;
	}

	public static float GetDistanceConversionFromKM()
	{
		return 0f;
	}

	public static string GetSpeedUnitString(UnitsStandard units = UnitsStandard.None)
	{
		return null;
	}

	public static string GetSpeedUnitStringUpper(UnitsStandard units = UnitsStandard.None)
	{
		return null;
	}

	public static string GetAltitudeUnitString()
	{
		return null;
	}

	public static string GetAltitudeUnitStringUpper()
	{
		return null;
	}

	public static string GetDistanceUnitString(bool close = false, UnitsStandard units = UnitsStandard.None)
	{
		return null;
	}

	public static string GetDistanceUnitStringUpper(bool close = false, UnitsStandard units = UnitsStandard.None)
	{
		return null;
	}

	public static string ReplaceSpeedAndFarDist(string text)
	{
		return null;
	}

	public static Color ColorFromInt(int r, int g, int b)
	{
		return default(Color);
	}

	public static Color ColorFromInt(int r, int g, int b, int a)
	{
		return default(Color);
	}

	public static Color ChangeColorElements(Color color, ColorElemName elemName, params float[] vals)
	{
		return default(Color);
	}

	public static Color ChangeColorElements(Color color, ColorElemName elemName, params int[] vals)
	{
		return default(Color);
	}

	public static Color MultiplyColorRGB(Color color, float factor)
	{
		return default(Color);
	}

	public static Color MultiplyColorRGB(Color color, Color factor)
	{
		return default(Color);
	}

	public static Color HSLToRGB(float h, float s, float l)
	{
		return default(Color);
	}

	private static float HueTransform(float p, float q, float t)
	{
		return 0f;
	}

	public static Color HSLToRGB2(float h, float s, float l)
	{
		return default(Color);
	}

	private static float HSLFunc(float k, float a, float l)
	{
		return 0f;
	}

	public static ParticleSystem.MainModule ParticleCustomSimSpace(ParticleSystem particleSys, Transform customSimSpace = null)
	{
		return default(ParticleSystem.MainModule);
	}

	public static ParticleSystem ParticleGetChildSystem(ParticleSystem parentParticleSys, int idxChild)
	{
		return null;
	}

	public static void ParticleAdjustColor(ParticleSystem particleSys, Color color)
	{
	}

	public static void ParticleAdjustToLight(ParticleSystem particleSys, bool isSmokeAfterFlame = false)
	{
	}

	public static void ParticleFlameSmokeAdjustToLight(ParticleSystem particleSys, bool isSmokeParent)
	{
	}

	public static Vector3[] CreateProceduralRopeMesh(MeshFilter meshFilter, int numSections, int numVertsPerSection, float radius, Vector2 uv, Vector3[] vertsNormsSection)
	{
		return null;
	}

	public static void DestroyProceduralRopeMesh(MeshFilter meshFilter)
	{
	}

	public static void UpdateProceduralRopeMesh(MeshFilter meshFilter, Transform[] LocatorsSections, int numVertsPerSection, Vector3[] vertsNormsSection, bool updateFirstSection = false, byte boundsSame0Code1Auto2 = 1)
	{
	}

	public static float GetRollOutput(float input)
	{
		return 0f;
	}

	public static float GetPitchOutput(float input)
	{
		return 0f;
	}

	public static float GetAverageElevationInput(float elevationInput, float lerp)
	{
		return 0f;
	}

	public static void ResetAverageElevationInput()
	{
	}

	public static void GenerateRollCurves()
	{
	}

	public static void GeneratePitchCurves()
	{
	}

	public static float GetSteerOutput(float input, bool fromTilt = false)
	{
		return 0f;
	}

	public static float GetMaxSteeringWheelAngle()
	{
		return 0f;
	}

	public static void InitiateGyro()
	{
	}

	public static void CalibrateTiltControl()
	{
	}

	public static Vector3 GetCalibratedTilt(ref bool getGyro)
	{
		return default(Vector3);
	}

	public static void ResetAllCrashMarkersIterations()
	{
	}

	public static void SetCrashMarker(string name, int branch, bool printHere = false)
	{
	}

	public static void PrintCrashMarkersInfo()
	{
	}
}
