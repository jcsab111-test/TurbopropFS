using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Button Color")]
public class UIButtonColor : MonoBehaviour
{
	public GameObject tweenTarget;

	public Color regular;

	public Color hover;

	public Color pressed;

	public float duration;

	protected bool mStarted;

	protected bool mHighlighted;

	public Color defaultColor
	{
		get
		{
			return default(Color);
		}
		set
		{
		}
	}

	private void Start()
	{
	}

	protected virtual void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	protected virtual void Init()
	{
	}

	public virtual void OnPress(bool isPressed)
	{
	}

	public virtual void OnHover(bool isOver)
	{
	}
}
