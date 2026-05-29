using UnityEngine;

public class CargoItemParachute : CargoItem
{
	[Space(5f)]
	public Parachute Parachute;

	public override bool DroppedOut
	{
		set
		{
		}
	}

	protected void FixedUpdate()
	{
	}
}
