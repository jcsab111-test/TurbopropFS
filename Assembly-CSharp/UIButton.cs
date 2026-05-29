using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Button")]
public class UIButton : UIButtonColor
{
	public UIWidget iconOrLabel;

	public Color disabledColor;

	public bool startsDisabled;

	private Collider ownCollider;

	private Color iconOrLabelDefaultColor;

	public Collider OwnCollider => null;

	public bool isEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected override void OnEnable()
	{
	}

	public override void OnHover(bool isOver)
	{
	}

	public override void OnPress(bool isPressed)
	{
	}

	protected override void Init()
	{
	}

	public void UpdateColor(bool shouldBeEnabled, bool immediate)
	{
	}
}
