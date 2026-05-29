using UnityEngine;

public class TrailerCoupling : MonoBehaviour, IDamageReceiver
{
	public Transform PivotCoupling;

	public VehiclePhysics Vehicle;

	public float SearchTrailerRad;

	public float ToleranceSquared;

	private TrailerPhysics trailer;

	public TrailerPhysics Trailer => null;

	public int ExecuteCoupling()
	{
		return 0;
	}

	public void Detach()
	{
	}

	public void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
