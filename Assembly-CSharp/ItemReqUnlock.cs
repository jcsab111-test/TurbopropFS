using UnityEngine;

public class ItemReqUnlock : MonoBehaviour
{
	public UISprite Frame;

	public UILabel ReqLabel;

	public UISprite LineVertical;

	public UILabel WingsCostLabel;

	public GameObject Checked;

	private const float ZOffset = -1f;

	private static readonly Color LockedColor;

	private static readonly Color UnlockedColor;

	public float Init(Transform parent, UnlockAcquisition unlock, int costUnlock, float yPos)
	{
		return 0f;
	}
}
