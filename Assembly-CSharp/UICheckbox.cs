using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Checkbox")]
public class UICheckbox : MonoBehaviour
{
	public delegate void OnStateChange(bool state);

	public static UICheckbox current;

	public UISprite checkSprite;

	public Animation checkAnimation;

	public bool instantTween;

	public bool startsChecked;

	public Transform radioButtonRoot;

	public bool optionCanBeNone;

	public GameObject eventReceiver;

	public string functionName;

	public bool detectSenderCheckbox;

	public bool detectClicked;

	[HideInInspector]
	public bool isClicked;

	public OnStateChange onStateChange;

	[HideInInspector]
	[SerializeField]
	private bool option;

	private bool mChecked;

	private bool mStarted;

	private Transform mTrans;

	public bool isChecked
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsCheckedByClick => false;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void ForceAwakeAndStart()
	{
	}

	private void OnClick()
	{
	}

	private void Set(bool state)
	{
	}
}
