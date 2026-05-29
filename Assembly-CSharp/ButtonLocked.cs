using UnityEngine;

public class ButtonLocked : MonoBehaviour
{
	public GameObject Lock;

	[Space(4f)]
	public UIWidget StatusLight;

	public UILabel StatusLabel;

	public static readonly string UnlockForText;

	public static readonly string FutureUpdateText;

	public static readonly Color RegularStatusColor;

	public static readonly Color FutureStatusColor;

	public const float NormalLockAlpha = 0.8235294f;

	public const float FutureLockAlpha = 44f / 85f;

	public bool IsUnlocked => false;

	public bool IsUsed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public void SetActive(bool active)
	{
	}

	public void SetParentActive(bool active)
	{
	}

	public void EnableDisableUIButton(bool enable)
	{
	}

	public void EnableDisableUIBttnMessage(bool enable)
	{
	}

	public void LockUnlock(bool unlock, bool futureUpdate)
	{
	}

	public void ShowStatusCost(int cost)
	{
	}

	public void ShowStatusText(string text)
	{
	}

	public void HighlightWithCommonLight(UISprite commonLight, Color color)
	{
	}

	public bool IsThisHighlighted(UISprite commonLight)
	{
		return false;
	}
}
