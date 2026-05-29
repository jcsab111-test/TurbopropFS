using UnityEngine;

public class EnemyUnit : ExplicitInitBehaviour
{
	[Space(3f)]
	public Damageable Dmgable;

	[Space(3f)]
	public int LocGroupId;

	public int MissionObjectUniqueId => 0;

	public bool IsMostlyDestroyed => false;

	protected WarManager WarManager => null;

	protected EnemiesConfig EnemiesConfig => null;

	protected TrafficManager TrafficMng => null;

	protected WorldContainer World => null;

	protected float TimeNow => 0f;

	public override void ExplicitInit()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public virtual void SetConfigString(string configString)
	{
	}
}
