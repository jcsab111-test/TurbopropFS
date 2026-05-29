using UnityEngine;

public class ItemReward : MonoBehaviour
{
	public Transform Frame;

	public UILabel ConditionsLabel;

	public UILabel WingsRewardLabel;

	public UILabel OtherRewardsLabel;

	public GameObject LineHorizontal;

	public GameObject Checked;

	public BoxCollider Box;

	private const float DefaultHeight = 60f;

	private const float AddedHeightForOtherRewards = 10f;

	private const float ZOffset = -1f;

	private const float ColliderBorder = 10f;

	public float Init(Transform parent, Mission.Reward reward, float yPos)
	{
		return 0f;
	}
}
