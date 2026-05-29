using UnityEngine;

public class PanelMenus : MenuBase
{
	[Space(5f)]
	public Transform[] ItemsLeftAnchor;

	public Transform[] ItemsRightAnchor;

	[Space(5f)]
	public Transform[] ItemsBottomAnchor;

	private float[] xPosItemsLeftAnchor;

	private float[] xPosItemsRightAnchor;

	public void OneTimeInit()
	{
	}

	public void AdjustAnchors(float newSidesOffset)
	{
	}

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}
}
