using UnityEngine;

public class CargoItemDamageable : CargoItem
{
	[Space(5f)]
	public Damageable Damageable;

	public override bool IsFullyDestroyed => false;
}
