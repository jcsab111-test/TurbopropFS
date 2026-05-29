using System;
using UnityEngine;

public class BaseLODTrafficItem : BaseTrafficItem
{
	[Serializable]
	public sealed class LevelDetail
	{
		public GameObject DetailObj;

		public float ShowDistSq;

		public LevelDetail(GameObject detailObj, float showDist)
		{
		}

		public void Init()
		{
		}

		public void Spawn(string namePrefab, Transform parent)
		{
		}

		public void Despawn()
		{
		}
	}

	public LevelDetail[] LevelsOfDetail;

	[Space(4f)]
	public Transform LocatorUsedForLODs;

	protected int numLODs;

	protected int activeLODIdx;

	protected float farDistLOD;

	protected float farDistLODSq;

	protected float crtFarDistPileLOD;

	protected float lastTimeRefreshLOD;

	protected bool forceUseFirstLevelOfDetail;

	public static Vector3 RfrCamPos;

	public static float RfrDeltaDist;

	public static float RfrDistCoefSq;

	public static float RfrDistPileCoef;

	public static float RfrTimeNow;

	public static readonly string FolderTrafficPrefabs;

	public const int NoLODActive = 100;

	public int ActiveLODIdx => 0;

	public bool CrtLODIsFarthest => false;

	public bool CrtLODIsHigherThanFarthest => false;

	public bool CrtLODIsSecondToFarthest => false;

	protected Vector3 PosForLODs => default(Vector3);

	public override bool IsImmaterial => false;

	public override void ExplicitInit()
	{
	}

	public void SetForceUseFirstLevelOfDetail(bool forceUse)
	{
	}

	public virtual void ForceFirstLevelOfDetailAndDisable()
	{
	}

	public override void Reset()
	{
	}

	public override void RefreshLOD()
	{
	}

	public void ComplyWithPastLOD(int pastActiveLODIdx)
	{
	}

	public override void HideLOD()
	{
	}

	protected virtual void SwitchActiveLOD(int newActiveLODIdx, float distSq)
	{
	}

	protected virtual void OnActiveLODChanged(int prevActiveLODIdx)
	{
	}
}
