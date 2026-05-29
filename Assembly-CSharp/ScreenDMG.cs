using System;
using UnityEngine;

public class ScreenDMG : ScreenCockpit
{
	[Serializable]
	public struct ViewDamagedPart
	{
		public Damageable.DamageType DmgType;

		public UIWidget PartWidget;
	}

	[Space(5f)]
	public ViewDamagedPart[] ViewParts;

	public Color HealthyColor;

	private AircraftPhysics aircraft;

	private Damageable damageable;

	private float timeRefreshViewOfDamage;

	private Color DamagedColor => default(Color);

	private Color DestroyedColor => default(Color);

	private float TimeNow => 0f;

	public override void ExplicitInit(PhysSystem physSystem)
	{
	}

	private void Update()
	{
	}

	public void SetViewOfDamage(Damageable.DamageData dmgData)
	{
	}

	private void RefreshViewOfDamagedParts()
	{
	}
}
