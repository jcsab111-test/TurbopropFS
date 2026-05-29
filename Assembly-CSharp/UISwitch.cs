using UnityEngine;

[ExecuteInEditMode]
public class UISwitch : MonoBehaviour
{
	public string LeftText;

	public string RightText;

	public bool State;

	public UILabel LabelLeft;

	public UILabel LabelRight;

	public UIWidget Thumb;

	public Useful.EventReceivers EventReceiver;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnClick()
	{
	}

	public void SetState(bool state, bool notify = true)
	{
	}
}
