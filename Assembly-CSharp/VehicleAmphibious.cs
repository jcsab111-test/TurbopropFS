using UnityEngine;

public class VehicleAmphibious : VehicleFloatable
{
	[Space(5f)]
	public float ViscousEffect;

	[Space(5f)]
	public float RudderMaxAngle;

	public float PropMinRPM;

	public float PropMaxRPM;

	[Space(5f)]
	public Vector3 ThrusterLocalPos;

	public WaterDevice[] WaterDevices;

	[Space(5f)]
	public string AnimEnterWaterClipName;

	private float propulsionSum;

	private float propulsionCoef;

	private float originalAngularDrag;

	private float radiusApplyForce;

	private float crtRudderAngle;

	private AnimationState animState;

	private bool dangerEngineStop;

	protected override void Awake()
	{
	}

	private void Start()
	{
	}

	protected override void InWaterFixedUpdate()
	{
	}

	private void ExecuteInWaterAnimation(float sign)
	{
	}

	public override void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
