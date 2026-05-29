using UnityEngine;

public abstract class ModMission : MonoBehaviour
{
	public abstract void PrepareBeforeMission(Mission mission, Mission.MsObj mo);

	protected Transform CreateCustomMissionUI(GameObject prefabUI, PanelGame gamePanel = null)
	{
		return null;
	}

	public virtual void AdjustAnchors()
	{
	}
}
