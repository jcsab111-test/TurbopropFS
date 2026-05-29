using UnityEngine;

public sealed class StaticPhysSystem : PhysSystem, IDamageReceiver
{
	public Vector3 SizePhysSystem;

	public Vector3 CenterOfMassLocalCoords;

	public override PhysTypeSystem PhysType => default(PhysTypeSystem);

	public override Vector3 Dimensions => default(Vector3);

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public override void ResetRigidbodyParams()
	{
	}

	public void ApplyDamage(Damageable.DamageData dmgData)
	{
	}

	public void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
