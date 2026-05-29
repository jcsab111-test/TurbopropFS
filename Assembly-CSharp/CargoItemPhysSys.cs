using UnityEngine;

public class CargoItemPhysSys : CargoItem
{
	[Space(5f)]
	public PhysSystem PhysSystem;

	public override bool IsFullyDestroyed => false;
}
