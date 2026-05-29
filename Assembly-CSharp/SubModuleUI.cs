using UnityEngine;

public abstract class SubModuleUI : MonoBehaviour
{
	public virtual void EnableDisableGameplay(bool enable)
	{
	}

	public abstract void SubLinkTo(ModuleGameUI module, bool enable = true);

	public virtual void UpdateUI()
	{
	}
}
