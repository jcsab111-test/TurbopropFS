using UnityEngine;

public class ButtonMission : MonoBehaviour
{
	public Mission Mission;

	[Space(5f)]
	public UILabel CodeLabel;

	public UILabel TitleLabel;

	[Space(5f)]
	public UILabel AircraftLabel;

	public UISprite AircraftIcon;

	[Space(5f)]
	public UILabel RewardLabel;

	public UISprite WingsRewardIcon;

	[Space(5f)]
	public GameObject Lock;

	public UISprite WingUnlock;

	public UILabel CostUnlockLabel;

	[Space(5f)]
	public UISprite[] Arrows;

	private UIButton bttn;

	private static Color EnabledColor;

	private static Color DisabledColor;

	private static Color IncompleteColor;

	private const float EnabledAlpha = 1f;

	private const float DisabledAlpha = 24f / 85f;

	private const float DimXTextNormal = 19f;

	private const float DimXTextShrink = 16f;

	private const float WidthIconAircraft = 60f;

	public void RefreshStatus()
	{
	}
}
