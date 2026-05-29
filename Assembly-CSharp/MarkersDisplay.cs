using System;
using UnityEngine;

public class MarkersDisplay : MonoBehaviour
{
	public enum Relation
	{
		Neutral = 0,
		Enemy = 1,
		Ally = 2,
		Own = 3,
		Undefined = 10
	}

	public enum TargetType
	{
		Checkpoint = 0,
		Aircraft = 1,
		Missile = 2,
		Vehicle = 3,
		Person = 4,
		Runway = 7,
		CargoItem = 9,
		AimPoint = 10,
		Signal = 15,
		MapMarker = 20
	}

	[Serializable]
	public sealed class TargetTypeData
	{
		public TargetType TargetType;

		public GameObject[] Prefabs;

		[Space(4f)]
		public int IdxScaleFactors;
	}

	[Flags]
	public enum VisualType : ushort
	{
		ShowArrow = 1,
		ShowTarget = 2,
		ShowAllBasic = 3,
		ShowLabel = 4,
		AdjustLabelPos = 8,
		KeepVertical = 0x10,
		ScaleAtDistance = 0x20,
		ScaleWhenTilted = 0x40,
		DrawWhenOutside = 0x80,
		Spin = 0x100
	}

	[Serializable]
	public sealed class Marker
	{
		public int UniqueId;

		public MonoBehaviour Target;

		public TargetTypeData TargetData;

		public Transform FocalTrans;

		public Relation Relation;

		public GameObject InstArrow;

		public GameObject InstTarget;

		public UILabel Label;

		public VisualType Visual;

		private bool isFirstUpdateToCome;

		public TargetType TargetType => default(TargetType);

		public int IdxScaleFactors => 0;

		public float YScaleCoef { get; set; }

		public GameObject GetPrefab(int variant = 0)
		{
			return null;
		}

		public bool GetVisualFlag(VisualType visualFlag)
		{
			return false;
		}

		public void SetVisualFlag(VisualType visualFlag, bool on = true, bool alterUIItems = false)
		{
		}

		public void AlterUIItemsForFirstUpdate()
		{
		}

		public void HideUIItemsBeforeFirstUpdate()
		{
		}

		public void DestroyInstances()
		{
		}
	}

	public Transform ParentMarkers;

	[Space(5f)]
	public GameObject PrefabArrow;

	public TargetTypeData[] TargetTypesData;

	[Space(5f)]
	public Vector2 LabelOffset;

	public Vector4[] ScaleFactors;

	[Space(5f)]
	public Color[] ColorsRelation;

	private ArrayR<Marker> markers;

	private int nextUniqueId;

	private Camera cam;

	private float aspect;

	private float hOver2;

	private float wOver2;

	public void OneTimeInit()
	{
	}

	private void OnDestroy()
	{
	}

	public int AddMarker(MonoBehaviour target, int variant = 0, Relation relation = Relation.Own)
	{
		return 0;
	}

	public bool RemoveMarker(MonoBehaviour target)
	{
		return false;
	}

	public bool RemoveMarker(int uniqueId)
	{
		return false;
	}

	public void RemoveAllMarkersOfType(TargetType targetType)
	{
	}

	public void RemoveAllMarkers()
	{
	}

	private TargetTypeData GetTargetTypeData(TargetType targetType)
	{
		return null;
	}

	public Marker GetMarker(int uniqueId)
	{
		return null;
	}

	public void RefreshMarkerVisual(MonoBehaviour target, VisualType visualFlag, bool flagOn)
	{
	}

	public bool RefreshExternalIndicator(Transform indicator, Vector3 worldPoint, Vector3 worldRightDir, float lerp = 0.3f)
	{
		return false;
	}

	private void UpdateOnCamMoved(FollowCams followCams)
	{
	}

	private bool ClipIndicatorInsideScreen(Transform indicator, Vector3 viewportPoint, bool drawWhenOutside, bool rotate)
	{
		return false;
	}
}
