using UnityEngine;

public class ButtonGeneric : MonoBehaviour
{
	public UILabel Label;

	public UIWidget[] Sprites;

	public int IdxFirstFrontSprite;

	public UIButtonMessage BttnMessage;

	public BoxCollider BttnCollider;

	public Vector3 BttnSize => default(Vector3);

	public void EnableDisableButton(bool enable)
	{
	}

	public void EnableDisableFrontSprites(bool enable)
	{
	}

	public void EnableDisableSpecificSprite(int idxSprite, bool enable)
	{
	}

	public bool AreFrontSpritesEnabled()
	{
		return false;
	}

	public bool IsSpecificSpriteEnabled(int idxSprite)
	{
		return false;
	}

	public void SetFrontTextValue(string text)
	{
	}

	public void SetInteraction(GameObject target, string funcMame = "", string title = "")
	{
	}

	public void SetDepths(int backDepth)
	{
	}

	public void SetNewPosAndHeight(float xPos, float yPos, float height)
	{
	}

	public void HighlightWithCommonLight(int idxReferenceSprite, UISprite commonLight, Color color)
	{
	}

	public bool IsThisHighlighted(int idxReferenceSprite, UISprite commonLight)
	{
		return false;
	}

	public static void HighlightWithCommonLight(UIWidget statusWidget, UISprite commonLight, Color color)
	{
	}

	public static bool IsThisHighlighted(UIWidget statusWidget, UISprite commonLight)
	{
		return false;
	}
}
