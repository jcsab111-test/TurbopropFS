using System;
using UnityEngine;

public abstract class ModuleGameUI : MonoBehaviour
{
	[Serializable]
	public sealed class ModeParams
	{
		public PanelGame.UIMechanism UIMechanism;

		public bool ShowInPersonButton;

		public MultiDrawerShelves.ShelfType[] HideShelfTypes;

		public bool CanShowShelfType(MultiDrawerShelves.ShelfType shelfType)
		{
			return false;
		}
	}

	public GameObject[] UIContainers;

	protected PanelGame gamePanel;

	public virtual void OneTimeInit(PanelGame gamePanel)
	{
	}

	public virtual void EnableDisableInput(bool enable, bool inMainMenu)
	{
	}

	public virtual void AfterLinkToMission()
	{
	}

	public abstract void LinkTo(MonoBehaviour mechanism, bool missionOver = false);

	public void SetCurrentUIMechanism(PanelGame.UIMechanism uiMechanism, bool useSpecialCamViews = false)
	{
	}

	public bool IsCurrentUIMechanism(PanelGame.UIMechanism uiMechanism)
	{
		return false;
	}

	public virtual void UpdateUI()
	{
	}

	public void SubModuleResetCamViews(CamPivot.Flavour flavour = CamPivot.Flavour.Invalid, CamPivot.Grouping group = CamPivot.Grouping.Any)
	{
	}

	public virtual void ResetOnLinkOrCamChanged()
	{
	}

	public FollowCams GetCams()
	{
		return null;
	}

	public Color GetColorNormal()
	{
		return default(Color);
	}

	public Color GetColorSelected()
	{
		return default(Color);
	}

	public Color GetColorWarning()
	{
		return default(Color);
	}

	public Color GetColorBad()
	{
		return default(Color);
	}

	public void DisplayWarning(WarningsDisplay.WarnType warning)
	{
	}
}
