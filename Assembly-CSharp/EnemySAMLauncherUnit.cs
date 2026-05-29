using System;
using UnityEngine;

public class EnemySAMLauncherUnit : EnemyUnit
{
	[Serializable]
	public sealed class CellMissile
	{
		public WeaponsConfig.Kind Kind;

		public Transform Rack;

		public string CellOpenAnimClipName;

		private MissilePhysics missilePhys;

		public bool HasMissileReady => false;

		public float PrepareToFire(EnemySAMLauncherUnit launcher, EnemiesConfig.EnemyMissileTracking trackingQuality, int animLayer)
		{
			return 0f;
		}

		public bool FireAtTarget(EnemySAMLauncherUnit launcher, TargetedUnit targetedUnit)
		{
			return false;
		}

		public void DespawnMissile(EnemySAMLauncherUnit launcher)
		{
		}
	}

	[Space(3f)]
	public Transform Launcher;

	public string LauncherAnimClipName;

	public string DeployRetractSFXName;

	[Space(3f)]
	public CellMissile[] Cells;

	private Animation ownAnimation;

	private AnimationState launcherAnimState;

	private float timerWaitForAnim;

	private TargetedUnit targetedUnit;

	private int idxCellEngagement;

	public const float MinEngagementDistance = 300f;

	public const float MinEngagementDistanceSq = 90000f;

	public int NumMissiles { get; private set; }

	public bool CanEnagageTargets => false;

	private void Awake()
	{
	}

	protected override void OnDestroy()
	{
	}

	public void SetupMissilesMix(float ratioRadarGuided)
	{
	}

	private void Update()
	{
	}

	public float DeployRetractLauncher(bool deploy)
	{
		return 0f;
	}

	public float EvalEngageTarget(Vector3 estimatedPosTarget)
	{
		return 0f;
	}

	public bool EngageTarget(TargetedUnit targetedUnit, EnemiesConfig.EnemyMissileTracking trackingQuality)
	{
		return false;
	}

	private void BeginTargetEngagement(TargetedUnit targetedUnit, int idxCell)
	{
	}

	private void EndTargetEngagement()
	{
	}

	private void EndTargetEngagementSimple()
	{
	}
}
