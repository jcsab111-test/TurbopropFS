using UnityEngine;

public class MenuInfo : MenuBase
{
	[Space(5f)]
	public UISprite LogoSprite;

	public string NameProfileLogo;

	public string NameProfilePic;

	[Space(5f)]
	public GameObject[] InfoSections;

	public UICheckbox FirstSectionCheckbox;

	[Space(8f)]
	public UIManager ManagerForEditor;

	public UITable FAQTableForEditor;

	public GameObject PrefabFAQItemForEditor;

	[Range(0f, 30f)]
	public int IdxInsertFAQItem;

	public float DistBetweenFAQItems;

	private byte menuActivatedAlready;

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}

	public override void SetActive(bool value)
	{
	}

	private void OnNamePress()
	{
	}

	private void OnInfoHowTo(bool check)
	{
	}

	private void OnInfoWhatsNew(bool check)
	{
	}

	private void OnInfoHotTopics(bool check)
	{
	}

	private void ActivateInfoSection(int idxSection)
	{
	}
}
