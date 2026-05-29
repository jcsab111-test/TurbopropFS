using System;
using UnityEngine;

public sealed class PathSegment : PathItem
{
	public enum ParamKind
	{
		Street = 0,
		Taxiway = 16,
		Runway = 20,
		StartTakeOff = 28,
		Flight = 30,
		FinalApproach = 36,
		EntryApproach = 40,
		SpeedLimit = 100,
		StopBeforeTaxiing = 107,
		StopBeforeApron = 108,
		StopBeforeRunway = 109,
		ForwardReverse = 110,
		BackOut = 111,
		CrossRoadFlavour = 120,
		MarkerStartApproach = 129,
		Marker = 130,
		NoCollisionCheck = 181,
		ReachedCheckpoint = 180,
		ChangePathLoc = 199,
		ChangePath = 200,
		ExtendPath = 201,
		ResumePath = 208,
		RemovePath = 209,
		RestrictToAgent = 210,
		DontChooseAtStart = 250,
		DontIntersAtStart = 251,
		None = 255
	}

	[Serializable]
	public struct Param
	{
		public ParamKind Kind;

		public string Value;

		public Param(ParamKind kind, string val = "")
		{
			Kind = default(ParamKind);
			Value = null;
		}

		public int ParseValueInt()
		{
			return 0;
		}

		public float ParseValueFloat()
		{
			return 0f;
		}

		public string[] SplitValue()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}

	public int SegmentId;

	public PathPoint PointStart;

	public PathPoint PointEnd;

	[Range(0.05f, 0.45f)]
	public float StartRelLength;

	[Range(0.05f, 0.45f)]
	public float EndRelLength;

	[Space(6f)]
	public Param[] Params;

	[HideInInspector]
	[SerializeField]
	private float totalLength;

	[HideInInspector]
	[SerializeField]
	private float startLength;

	[SerializeField]
	[HideInInspector]
	private float endLength;

	[HideInInspector]
	[SerializeField]
	private float midLengthHalf;

	public const float CurvedFlag = -1f;

	public const float StraightFlag = 0f;

	public const float DefaultCurveRelLengths = 0.25f;

	public const float DefaultCurveRelLengthsEditor = 0.31f;

	public const float DefaultStraightRelLengths = 0.05f;

	public const float DefaultMinStraightLengthsEditor = 10f;

	public static float DefaultHighLengthsEditor;

	public const float ExtremitiesMinLen = 0.1f;

	public const float ExtremitiesMinLen2 = 0.2f;

	public const float TurnRadiusLarge = 1000000f;

	public const float SpeedLimitLarge = 100000f;

	public const float TaxiwaySpeedLimitMS = 22.222223f;

	public const float TaxiwaySpeedTurnMS = 8.333334f;

	public const float ApproachSpeedLimitMS = 111.111115f;

	private const float AngleRad179Deg = (float)Math.PI * 179f / 180f;

	private const float AngleRad170Deg = 2.9670596f;

	private static readonly Color C1;

	private static readonly Color C2;

	private const float GizmoDim = 1.2f;

	private static Vector3 GizmoSize;

	public override Path PathParent => null;

	public override int PathItemId => 0;

	public float TotalLength => 0f;

	public float StartLength => 0f;

	public float EndLength => 0f;

	public float MidLength => 0f;

	public float MidLengthHalf => 0f;

	public float MidRelLength => 0f;

	public float TurnRadStart { get; private set; }

	public float TurnRadEnd { get; private set; }

	public float TurnSignStart { get; private set; }

	public float TurnSignEnd { get; private set; }

	protected override Color SelectedGizmoColor => default(Color);

	protected override Color NormalGizmoColor => default(Color);

	private void Awake()
	{
	}

	public void ComputeGeometry(float lengthStart = -1f, float lengthEnd = -1f)
	{
	}

	public void ComputeGeometrySidesLengths()
	{
	}

	public void SetParams(params Param[] prms)
	{
	}

	public void CopyParamsFrom(PathSegment otherSegment)
	{
	}

	public void AppendModifyParams(Param prm, bool allowAppend = true)
	{
	}

	public void PrmsCopyFromOther(PathSegment srcSegment)
	{
	}

	public bool PrmsIsFirstOfKind(ParamKind paramKind)
	{
		return false;
	}

	public bool PrmsIsOfKind(ParamKind paramKind)
	{
		return false;
	}

	public bool PrmsIsOfKinds(ParamKind paramKind1, ParamKind paramKind2)
	{
		return false;
	}

	public int PrmsIdxOfKind(ParamKind paramKind)
	{
		return 0;
	}

	public int PrmsIntValue(ParamKind paramKind)
	{
		return 0;
	}

	public float PrmsFloatValue(ParamKind paramKind)
	{
		return 0f;
	}

	public float PrmsSpeedLimitMS(float relLocation)
	{
		return 0f;
	}

	public int PrmsForwardReverse()
	{
		return 0;
	}

	public ParamKind PrmsConditionalStop(ref float paramValue)
	{
		return default(ParamKind);
	}

	public bool PrmsStartTakeOff(float relLocation)
	{
		return false;
	}

	public bool PrmsLandingApproach()
	{
		return false;
	}

	public bool PrmsFinalApproachLanding(float relLocation)
	{
		return false;
	}

	public int PrmsChangePathId()
	{
		return 0;
	}

	public int PrmsChangePathId(ref int segId, ref float relLoc)
	{
		return 0;
	}

	public float PrmsExtendableDist()
	{
		return 0f;
	}

	public bool PrmsCanChooseAtStart(Path.AgentType agentType)
	{
		return false;
	}

	public bool PrmsCanIntersAtStart(Path.AgentType agentType)
	{
		return false;
	}

	public bool PrmsCanChoose(Path.AgentType agentType)
	{
		return false;
	}

	public float PrmsAstarCostMultiplier()
	{
		return 0f;
	}

	public bool PrmsHasCrossRoadFlavour(string flavour)
	{
		return false;
	}

	public float ConvertRelLocationToDist(float relLocation)
	{
		return 0f;
	}

	public float ConvertDistToRelLocation(float dist)
	{
		return 0f;
	}

	private Vector3 GetMidPoint(float sideSign)
	{
		return default(Vector3);
	}

	public Vector3 GetNormalDirection(float relLocation)
	{
		return default(Vector3);
	}

	public Vector3 GetApproxNormalDirection(float relLocation)
	{
		return default(Vector3);
	}

	public Vector3 GetApproxEulers(float relLocation)
	{
		return default(Vector3);
	}

	public float GetTurnRadius(float relLocation)
	{
		return 0f;
	}

	public float GetTurnRadius(float relLocation, out float turnSign)
	{
		turnSign = default(float);
		return 0f;
	}

	public Vector3 GetPosition(float relLocation)
	{
		return default(Vector3);
	}

	public Vector3 GetPositionByDist(float dist)
	{
		return default(Vector3);
	}

	public Vector3 MovePosition(ref float relLocation, ref float moveDistance, bool snapToEnd = false)
	{
		return default(Vector3);
	}

	public SegProj FindPointProjection(Vector3 point)
	{
		return null;
	}

	public SegProj FindPlanarApproxIntersection(Vector3 point, Vector3 dirNormPlanar, bool returnClosestDeviation = false)
	{
		return null;
	}

	public static void RefreshGizmosScale(float scaleXZ, float scaleY = 1f)
	{
	}

	public static void SetEndsHighLength(bool forFlight)
	{
	}

	public override bool CanLinkTo(PathItem other)
	{
		return false;
	}

	public void ResetName()
	{
	}

	public static PathSegment Create(PathPoint pointStart, PathPoint pointEnd, float endsLength, PathsManager manager)
	{
		return null;
	}

	public void EditorSubDivide(int divisions, PathsManager manager)
	{
	}

	public void EditorAppendParam(ParamKind prmKind)
	{
	}

	public void EditorRemParam(int idxPrm)
	{
	}

	public void PrepareDestroy()
	{
	}
}
