using UnityEngine;

public class ButtonTableItem : MonoBehaviour
{
	public UILabel Label;

	public UISprite Image;

	public UIButtonMessage BttnMessage;

	[Space(5f)]
	public UIButtonTween BttnTween;

	public Transform Expandable;

	[Space(5f)]
	public UIDragPanelContents Drag;

	[HideInInspector]
	public MonoBehaviour Attachement;

	public void Init(string name, MonoBehaviour attachement, Transform parent, GameObject targetMessage = null, string funcName = null)
	{
	}

	public void SetLocalPosition(ref Vector2 pos, Vector2 size, ref int idxInRow, int numPerRow)
	{
	}

	public void SetImage(string spriteName, bool pixelPerfect = true)
	{
	}
}
