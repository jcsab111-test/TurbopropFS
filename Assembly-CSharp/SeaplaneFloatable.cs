using UnityEngine;

public class SeaplaneFloatable : AircraftFloatable
{
	[Space(5f)]
	public WaterDevice Rudder;

	public float MaxAngleRudder;

	public float MinAccForceRudder;

	public float MaxAccForceRudder;

	public float MaxAccForceRudderAtSpeed;

	[Space(5f)]
	public int IdxFloaterLiftHull;

	public float FloaterLiftedHullY;

	public float StartLiftHullAtSpeed;

	public float FullyLiftedHullAtSpeed;

	private float crtRudderAngle;

	private float originalFloaterLiftedHullY;

	protected override void Awake()
	{
	}

	protected override void FixedUpdate()
	{
	}

	public override void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
