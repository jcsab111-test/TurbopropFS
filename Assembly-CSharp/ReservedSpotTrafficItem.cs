using UnityEngine;

public class ReservedSpotTrafficItem : BaseTrafficItem
{
	private GameObject owner;

	private PhysTypeSystem physType;

	public override PhysTypeSystem PhysTypeSys => default(PhysTypeSystem);

	public override GameObject Owner => null;

	public void SetOwnerAndData(GameObject owner, float radius, PhysTypeSystem physType)
	{
	}
}
