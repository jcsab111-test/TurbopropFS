using UnityEngine;

public class ModuleCommonUI : ModuleGameUI
{
	[Space(5f)]
	public HUDScreensDisplay ScreensDisplay;

	[Space(5f)]
	public UIButtonMessage InPersonBttn;

	[Space(5f)]
	public ModeParams[] ModesParams;

	[Space(5f)]
	public MultiDrawerShelves MultipurposeDrawer;

	public Vector3 LocMechanical;

	public Vector3 LocPerson;

	[Space(5f)]
	public UILabel[] ToChooseForRemoteNameLabel;

	public UILabel[] ToChooseForRemoteInfoLabel;

	public ButtonGeneric ControlByRemoteBttn;

	public int RemoteRollerIncrementSize;

	[Space(3f)]
	public GameObject RemoteInUseContainer;

	public UILabel RemoteInUseLabel;

	private PhysSystem crtPhysSystem;

	private PhysSystem directPhysSystem;

	private int chosenForRemoteIdxArray;

	private ArrayR<PhysSystem> chooseForRemote;

	private float rollerDyPile;

	public bool IsRemoteInUse => false;

	public PhysSystem GetDirectCtrlPhys => null;

	public override void OneTimeInit(PanelGame gamePanel)
	{
	}

	public override void AfterLinkToMission()
	{
	}

	public override void LinkTo(MonoBehaviour mechanism, bool missionOver = false)
	{
	}

	public void ExitRemote(bool onlyIfReturnsToPerson = false)
	{
	}

	private void ConfigureMultipurposeDrawer(bool populate, ModeParams modePrms = null)
	{
	}

	private void RefreshRemoteList()
	{
	}

	private void OnExtendRetractRemoteShelf(GameObject sender)
	{
	}

	private void OnChooseToControlByRemote(AxSimpleDrag.DragData dragData)
	{
	}

	private void OnTakeControlByRemote()
	{
	}

	private void OnExitRemote(GameObject sender)
	{
	}

	private void UseRemote(PhysSystem physSystemToControl)
	{
	}

	private void OnViewDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
