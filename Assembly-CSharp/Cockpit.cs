using System;
using UnityEngine;

public abstract class Cockpit : ExplicitInitBehaviour
{
	public enum HUDPivot
	{
		None = 0,
		Captain = 1,
		Copilot = 2,
		OtherInterior = 3,
		Outside = 4
	}

	[Serializable]
	public sealed class ScreensPreset
	{
		public HUDPivot PivotType;

		public int[] Indices;

		public bool InUse;
	}

	[Serializable]
	public sealed class SlotCockpitScreen
	{
		public Transform Pivot;

		private int crtIndexPrefab;

		public int CrtIndexPrefab => 0;

		public void CreateScreen(PhysSystem physSystem, int indexPrefab, string[] screensPrefabsNames)
		{
		}

		public void DestroyScreen()
		{
		}
	}

	[Serializable]
	public sealed class SlotHUD
	{
		public HUDPivot TypePivot;

		public Transform Pivot;

		[HideInInspector]
		public float DeployedAngleX;

		public float RetractedAngleX;

		public string AnimRetractClipName;

		public int AnimClipIdx;

		[HideInInspector]
		public int CrtState;

		private float crtAngleX;

		private AnimationState animState;

		public bool IsDeployed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsTransitioning => false;

		public void Init(Animation animation)
		{
		}

		public bool UpdateDeployRetract(float deltaAngle)
		{
			return false;
		}

		public void Toggle(Animation animation)
		{
		}
	}

	public enum LeverMotion
	{
		AngularX = 0,
		LinearZ = 1
	}

	[Space(8f)]
	public Transform CockpitTransform;

	public GameObject VariousButtons;

	[Space(8f)]
	public string NamePrepPrmsUseScrPresets;

	public bool ScreensShutOff;

	public SlotCockpitScreen[] SlotsCockpitScreens;

	public string[] ScreensPrefabsNames;

	public string UIScreenDMGPrefabName;

	public string UIScreenDTCPrefabName;

	protected bool isInside;

	protected HUDPivot crtPivotType;

	protected PhysSystem physSystem;

	protected FuelSystem fuelSystem;

	public bool IsInside => false;

	public virtual bool HasHUD => false;

	public virtual int HUDCrtState => 0;

	public override void ExplicitInit()
	{
	}

	protected abstract void Update();

	public void UseScreensPreset(bool next = false)
	{
	}

	public void GetUsedScreensPreset(out int crt, out int total)
	{
		crt = default(int);
		total = default(int);
	}

	public ScreensPreset GetUsedScreensPreset()
	{
		return null;
	}

	public virtual void SwitchHUDAndScreens(HUDPivot pivotType)
	{
	}

	public virtual void PrepareForInsideView(bool inside)
	{
	}

	private void OnViewDamageEffect(Damageable.DamageData dmgData)
	{
	}

	protected virtual void OnToggleHUD()
	{
	}
}
