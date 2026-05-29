using System;
using System.Collections.Generic;
using UnityEngine;

public class MovableTrafficItem : MovableBaseTrafficItem
{
	public enum TypePieceLink
	{
		WreckOnly = 0,
		ActiveStateOnly = 1,
		LocalRotation = 2,
		WorldRotation = 3,
		LocalPosition = 4,
		WorldPosition = 5,
		LocalRotPos = 6,
		WorldRotPos = 7
	}

	[Serializable]
	public sealed class PieceLinks
	{
		public string Name;

		public GameObject PieceMain;

		public GameObject PieceLOD1;

		public GameObject PieceLOD2;

		public GameObject PieceLOD3;

		[Space(3f)]
		public TypePieceLink TypeLink;

		[Space(3f)]
		public float TimeTransOp;

		[Space(3f)]
		public float SizeForWreck;

		private int maxActiveLodIdx;

		private bool prevActiveState;

		private float crtTimePile;

		private const int DurationRefreshEveryUpdate = 3;

		public int NumLODs => 0;

		public void Init()
		{
		}

		public void DeactivateAllLODs()
		{
		}

		public void Refresh(int activeLODIdx, bool forceRefresh = false)
		{
		}

		public GameObject GetPiece(int activeLODIdx)
		{
			return null;
		}

		private void RefreshTrans(GameObject piece)
		{
		}

		private bool CheckChangedAndRefreshTrans(GameObject piece)
		{
			return false;
		}
	}

	[Space(5f)]
	public List<PieceLinks> PiecesLinks;

	protected bool refreshedAlreadyInThisUpdate;

	protected float[] lodRatioShowDistToSize;

	protected static float[] OutputLODDistances;

	private static readonly float[] StandardWreckPartLODDistances;

	public override void ExplicitInit()
	{
	}

	public override void FinalRefreshBeforeRender()
	{
	}

	protected override void OnActiveLODChanged(int prevActiveLODIdx)
	{
	}

	protected virtual bool RefreshPiecesLinks(bool forceRefresh = false)
	{
		return false;
	}

	protected PieceLinks FindPieceLinks(GameObject obj)
	{
		return null;
	}

	protected void ComputeWreckPartLODDistancesEx(PieceLinks pieceLinks, int partNumLODs, int partNumLODsWithMeshes)
	{
	}

	private void FillOutputLODDistance(int idx, float partSize, int idxData, float multiplier = 1f)
	{
	}
}
