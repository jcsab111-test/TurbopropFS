using UnityEngine;

public class DebugInGame : MonoBehaviour
{
	public UILabel IdxUIdValLabel;

	public UILabel NameValLabel;

	public UILabel ContPosValLabel;

	public UILabel RotValLabel;

	public UILabel[] FieldDescrLabels;

	public UILabel[] FieldValLabels;

	private int crtIdx;

	private GameObject crtGameObject;

	private Vector3 localVariable1;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void RefreshFields(bool onItemChanged = false)
	{
	}

	private bool RefreshFieldsMissile(bool onItemChanged = false)
	{
		return false;
	}

	private Vector3 GetLocationCont()
	{
		return default(Vector3);
	}

	private void OnDebugPrevItem()
	{
	}

	private void OnDebugNextItem()
	{
	}

	private void PopulateFields(Mission.MsObj msObj)
	{
	}

	private void ClearFields()
	{
	}

	private void OnDebugApplyBackDamage()
	{
	}

	private void OnCloseDebug()
	{
	}
}
