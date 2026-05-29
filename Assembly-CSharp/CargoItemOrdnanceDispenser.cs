using System;
using UnityEngine;

public class CargoItemOrdnanceDispenser : CargoItemDispenser
{
	[Serializable]
	public sealed class Rack
	{
		public Transform Trans;

		public Transform ArmTrans;

		public Transform ModelTrans;

		public Transform FlapModelTrans;

		public Transform ColliderTrans;

		public int NumOrdnance;

		private CargoItemOrdnanceDispenser dispenser;

		private int idxFirstOrdnanceVisible;

		private float fDeployRetract;

		public bool IsReadyToLaunch => false;

		public bool IsOrdnanceLoaded { get; private set; }

		private OrdnanceData FirstOrdnance => null;

		public bool IsFullyRetracted => false;

		public void Init(CargoItemOrdnanceDispenser dispenser, int idxFirstOrdnanceVisible)
		{
		}

		private void SpawnOrdnance(int i)
		{
		}

		private void StoreOrdnanceFirstTime()
		{
		}

		public void LoadOrdnance()
		{
		}

		public bool RefreshDeployForLaunch(float dt)
		{
			return false;
		}

		public bool RefreshRetract(float dt)
		{
			return false;
		}

		private void RefreshFlap()
		{
		}

		public WeaponsConfig.FiringState LaunchOrdnance()
		{
			return default(WeaponsConfig.FiringState);
		}

		private void PromoteAndStoreOrdnance()
		{
		}

		public void DespawnOrdnance()
		{
		}

		public void OccludeOrdnance(OrdnanceData ordnance, bool removeOcc = false)
		{
		}

		public void OccludeOrdnance()
		{
		}

		public void ExecuteWhenMostlyDestroyed()
		{
		}
	}

	public sealed class OrdnanceData
	{
		public IOrdnance Ord;

		public Transform Trans;

		public MatIllumOcc Occ;

		public OrdnanceData(Mission.MsObj msObj)
		{
		}
	}

	public float DistDeployMinusRampLength;

	[Space(5f)]
	public WeaponsConfig.Kind OrdnanceKind;

	public int NumOrdnanceVisiblePerRack;

	public float StrideOrdnanceInPack;

	public Rack[] Racks;

	[Space(5f)]
	public float TimeDeployRetractRacks;

	public string DeployRetractSFXName;

	[Space(5f)]
	public float AngleClosedFlaps;

	public Interior.DelayClosing FlatDoorClosingDelay;

	private OrdnanceData[] ordnanceVisible;

	private bool refreshUsableInCargoBay;

	private float distDeployedRack;

	private float timeDeployRetractRacksInv;

	private float fractionOpenFlaps;

	private bool isMostlyDestroyed;

	private CargoBay.AirdropConfig latestConfig;

	private AudioSource audioSource;

	private float occlusionOnOrdnance;

	private const float OwnOcclusionOnOrdnance = -100f;

	public override CargoBay InsideCargoBay
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override bool IsFullyDestroyed => false;

	public override int NumSubItemsAvailable => 0;

	public override bool ReadyToDropSubItem => false;

	public override CargoBay.AirdropConfig AirdropConfig => default(CargoBay.AirdropConfig);

	public WarManager WarManager => null;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	public override bool DropOneSubItem(bool showWarning)
	{
		return false;
	}

	private bool RefreshOcclusionOnChildren()
	{
		return false;
	}

	public override bool NotifiedCargoBayMostlyDestroyed(CargoBay cargoBay)
	{
		return false;
	}
}
