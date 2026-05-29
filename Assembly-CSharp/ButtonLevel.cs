using UnityEngine;

public class ButtonLevel : MonoBehaviour
{
	public Mission Mission;

	[Space(5f)]
	public UILabel TitleLabel;

	[Space(5f)]
	public UILabel RewardLabel;

	public UISprite WingsRewardBack;

	public UISprite WingsRewardFront;

	[Space(5f)]
	public GameObject Lock;

	public UISprite WingsUnlock;

	public UILabel CostUnlockLabel;

	[Space(5f)]
	public UISprite[] Arrows;

	private UIButton bttn;

	private const float EnabledAlpha = 1f;

	private const float EnabledArrowAlpha = 0.999f;

	private const float DisabledAlpha = 20f / 51f;

	public void RefreshStatus(MenuBaseMissions menu, bool resetArrows = false)
	{
	}
}
