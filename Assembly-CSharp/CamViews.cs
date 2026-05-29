using UnityEngine;

public class CamViews : MonoBehaviour
{
	[Space(4f)]
	public CamPivot[] Pivots;

	[Space(4f)]
	public Cockpit Cockpit;

	public Interior Interior;

	public PhysSystem PhysSystem;

	[Space(4f)]
	public GameObject[] NearSetObjects;

	public int IdxLastNearUseChildren;

	[Space(4f)]
	public bool IsSeatingCloseToEnv;

	private bool isUnloaded;

	private void Awake()
	{
	}

	public CamPivot FindCamPivotByFlavour(CamPivot.Flavour flavour)
	{
		return null;
	}

	public int FindCamPivotIdxInGroup(CamPivot.Flavour flavour, CamPivot.Grouping group)
	{
		return 0;
	}

	public int GetNumPivotsFromGroup(CamPivot.Grouping group)
	{
		return 0;
	}

	public void UnloadCamViews(FollowCams cams)
	{
	}

	public void PrepareSwitchToNewCamPivot(CamPivot nextPivot, CamPivot prevPivot, FollowCams cams)
	{
	}

	public void ChangeNearObjects(bool setToNear, bool onlyInterior = false)
	{
	}

	private bool ChangeHUDs(CamPivot nextPivot, GameObject[] uiHUDs)
	{
		return false;
	}

	public void TrySetSoundAttenForSearchCam()
	{
	}
}
