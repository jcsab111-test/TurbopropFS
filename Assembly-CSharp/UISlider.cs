using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Slider")]
public class UISlider : IgnoreTimeScale
{
	public enum Direction
	{
		Horizontal = 0,
		Vertical = 1
	}

	public delegate void OnValueChange(float val);

	public static UISlider current;

	public Transform foreground;

	public Transform thumb;

	public Direction direction;

	public GameObject eventReceiver;

	public string functionName;

	public OnValueChange onValueChange;

	public int numberOfSteps;

	public bool preventStepZero;

	[SerializeField]
	[HideInInspector]
	private float rawValue;

	private BoxCollider mCol;

	private Transform mTrans;

	private Transform mFGTrans;

	private UIWidget mFGWidget;

	private UISprite mFGFilled;

	private bool mInitDone;

	private Vector2 mSize;

	private Vector2 mCenter;

	public float sliderValue
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector2 fullSize
	{
		get
		{
			return default(Vector2);
		}
		set
		{
		}
	}

	private void Init()
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	protected override void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnThumbEnableDisable(bool enable)
	{
	}

	private void OnPress(bool pressed)
	{
	}

	private void OnDrag(Vector2 delta)
	{
	}

	private void OnPressThumb(GameObject go, bool pressed)
	{
	}

	private void OnDragThumb(GameObject go, Vector2 delta)
	{
	}

	private void OnKey(KeyCode key)
	{
	}

	private void UpdateDrag()
	{
	}

	private void Set(float input, bool force)
	{
	}

	public void ForceUpdate()
	{
	}
}
