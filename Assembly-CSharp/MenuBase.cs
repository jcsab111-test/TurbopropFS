using UnityEngine;

public abstract class MenuBase : MonoBehaviour
{
	public bool ActiveSelf => false;

	public virtual void SetActive(bool value)
	{
	}

	public abstract UICheckbox GetMenuCheckbox();
}
