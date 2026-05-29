using System;
using System.Collections.Generic;
using UnityEngine;

public class CargoManager : MonoBehaviour
{
	[Serializable]
	public sealed class CargoTransferMatching
	{
		public string[] PrefabNamesPhys1;

		public string[] PrefabNamesPhys2;

		public float[] ParamsChangePhys1;

		public float[] ParamsChangePhys2;

		[HideInInspector]
		public bool ResultFlipped;

		public int MatchedPrefabName(string prefabName, bool check1 = true, bool check2 = true)
		{
			return 0;
		}
	}

	public enum GlobalCargoKind
	{
		CargoPackage = 0
	}

	[Serializable]
	public sealed class GlobalCargoItemPrms
	{
		public string Descr;

		public GlobalCargoKind Kind;

		public Vector3 Position;

		public Vector3 Eulers;

		public WorldContainer.IslandsEnum Island;

		public string GetDescription(CargoManager manager)
		{
			return null;
		}
	}

	public sealed class CargoTransferInst
	{
		private WheelCollider[] wheelsFrom;

		private WheelCollider[] wheelsTo;

		private float[] changeTgtPositionFrom;

		private float[] changeTgtPositionTo;

		private float[] savedTgtPositionFrom;

		private float[] savedTgtPositionTo;

		private float timeLimit;

		public bool CanMatch
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public CargoTransferInst(CargoTransferMatching ctm, CargoBay fromCargoBay, CargoBay toCargoBay)
		{
		}

		public bool UpdateMatching(float dt, bool restore = false)
		{
			return false;
		}
	}

	public CargoTransferMatching[] TransferMatches;

	[Space(8f)]
	public string[] CargoItemsPrefabNames;

	[Space(2f)]
	public List<GlobalCargoItemPrms> GlobalCargoItemsParams;

	[Space(8f)]
	public Transform EditorLocator;

	public WorldContainer EditorWorld;

	[HideInInspector]
	public int EditorIdxCargoItemPrms;

	public bool ToPopulateGlobalCargoItems { get; set; }

	private void Awake()
	{
	}

	public void Clear()
	{
	}

	public CargoTransferMatching GetTransferMatch(CargoBay fromCargoBay, CargoBay toCargoBay)
	{
		return null;
	}

	public void EditorAddNewGlobalCargoItemPrms()
	{
	}
}
