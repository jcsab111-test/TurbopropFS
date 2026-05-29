using UnityEngine;

public class DrawerShelf : MonoBehaviour
{
	public UITweener Tweener;

	[Range(0f, 1f)]
	public int TweenFactorWhenExtended;

	[Range(0f, 1f)]
	public int TweenFactorWhenRetracted;

	[Space(5f)]
	public Transform[] Arrows;

	public float ForwardAnimArrowAngle;

	public float BackwardAnimArrowAngle;

	private static bool allowSoundEffect;

	public bool IsExtended => false;

	public bool IsRetracted => false;

	public void ResetThis(bool retracted)
	{
	}

	public void Toggle()
	{
	}

	public void ExtendRetract(bool extend, bool allowSound = true)
	{
	}

	private void OnTweenComplete()
	{
	}

	public void OnExtendRetract()
	{
	}
}
