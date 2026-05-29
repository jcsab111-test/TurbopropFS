using UnityEngine;

public class AimPoint : MonoBehaviour
{
	public enum TypeAim
	{
		View = 0,
		Weapon01 = 1,
		Weapon02 = 2,
		Weapon03 = 3,
		Weapon04 = 4,
		Weapon05 = 5,
		Orbit = 6
	}

	public TypeAim TypeAimPoint;

	[HideInInspector]
	public int MarkerUniqueId;

	public void AddMarker(MarkersDisplay markersDisplay)
	{
	}

	public void RemMarker(MarkersDisplay markersDisplay)
	{
	}
}
