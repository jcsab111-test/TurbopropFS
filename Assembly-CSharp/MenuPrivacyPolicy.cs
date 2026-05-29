using UnityEngine;

public class MenuPrivacyPolicy : MenuBaseMain
{
	public UICheckbox MenuCheckbox;

	[Space(5f)]
	public Transform TextParent;

	public string NamePrivacyPolicyPrefab;

	private GameObject privacyPolicy;

	public override void SetActive(bool value)
	{
	}

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}
}
