using System;
using System.Collections.Generic;
using UnityEngine;

public class ComplexTrafficItem : MovableTrafficItem, IDamageReceiver
{
	[Serializable]
	public sealed class CombinedSeparated
	{
		public List<GameObject> Combined;

		public List<GameObject> Separated;

		[Space(3f)]
		public List<SwitchPieces> Switches;

		public bool IsEmpty { get; private set; }

		public void Init(ComplexTrafficItem parent)
		{
		}

		public void Clear()
		{
		}

		public void SwitchTo(bool enableCombined)
		{
		}
	}

	[Serializable]
	public sealed class SwitchPieces
	{
		public GameObject PieceMain;

		[Space(3f)]
		public int idxLOD;

		public GameObject PieceCombined;

		public GameObject PieceSeparated;

		private PieceLinks pieceLinks;

		public void Init(ComplexTrafficItem parent)
		{
		}

		public void SwitchTo(bool enableCombined)
		{
		}
	}

	[Serializable]
	public sealed class PieceMultiLinks
	{
		public Transform PiecesContainer;

		public Transform PieceMain;

		[Space(5f)]
		public Transform[] PiecesLOD1;

		[Space(5f)]
		public bool TranslationMotion;

		public void Refresh()
		{
		}
	}

	[Serializable]
	public struct LoadtimeAssoc
	{
		public string NameObject;

		public Transform Parent;
	}

	[Space(5f)]
	public List<PieceMultiLinks> PiecesMultiLinks;

	[Space(5f)]
	public Interior Interior;

	public MeshFilter[] WindowsMeshFilters;

	public float WindowsFullTransparency;

	public float WindowsTranspDistSq;

	public float WindowsOpaqueDistSq;

	[Space(5f)]
	public CombinedSeparated CombSepForInterior;

	public CombinedSeparated CombSepForDamage;

	[Space(5f)]
	public string[] LiveryPrefabNamePairs;

	public List<LoadtimeAssoc> LoadtimeAssociations;

	[Space(8f)]
	public Transform EditorMatchAndReplaceRef;

	public Transform TestCreateOnlyThisWreckPart;

	private int numWindowsMeshesAssigned;

	private float prevWindowsTransp;

	private const float DisabledWindowsTransparency = -100f;

	private static ArrayR<Transform> BufferChildren;

	private static int NumDirectBufferChildren;

	public override bool IsMostlyDestroyed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override float ForwardSpeed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public override float Velo
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public override void ExplicitInit()
	{
	}

	protected override void Start()
	{
	}

	public void SetupLoadtimeAssociations(string liveryName)
	{
	}

	protected override void OnDestroy()
	{
	}

	public override void ForceFirstLevelOfDetailAndDisable()
	{
	}

	public override void FinalRefreshBeforeRender()
	{
	}

	private void RefreshWindowsTransparency(float newWindowsTransp)
	{
	}

	protected override bool RefreshPiecesLinks(bool forceRefresh = false)
	{
		return false;
	}

	private int FindPieceMultiLinksIndex(Transform container)
	{
		return 0;
	}

	private void CreateWreckPartTrafficItem(Transform part)
	{
	}

	private void FillBufferChildern(Transform parent)
	{
	}

	private void Step2FillBufferChildernRecursive(Transform parent)
	{
	}

	private bool CheckActiveUnderLODContainer(Transform child, Transform lodContainer)
	{
		return false;
	}

	private void ReparentChildMeshCollider(Transform child, Transform parent)
	{
	}

	private void OnInteriorVisibilityChanged(bool visible)
	{
	}

	public void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
