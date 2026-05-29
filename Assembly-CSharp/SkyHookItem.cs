using UnityEngine;

public class SkyHookItem : MonoBehaviour
{
	public enum Kind
	{
		Undefined = 0,
		Person = 1,
		CargoBox = 2,
		AmmoBox = 3
	}

	public Kind ItemKind;

	[Space(4f)]
	public CargoItem CargoItem;

	[Space(4f)]
	public SkyHook.ItemPhase Phase;

	[Space(4f)]
	public float OffsetYCheckClearUp;

	public float RadiusCheckClearUp;

	[Space(4f)]
	public string SkyHookKitPrefabName;

	[HideInInspector]
	public SkyHookKit Kit;

	public Vector3 SkyHookKitLocalPos;

	[Space(4f)]
	public MovableBaseTrafficItem MovableTrafficItem;

	public string SfxParams;

	[HideInInspector]
	public int ChosenInScanSessionNumber;

	private SkyHook skyHookCaught;

	private float retractFlag;

	private byte ropePrepForReel;

	public const string NameSkyHookRopeTriggers = "SHR";

	private const float TimeWaitBeforeRetracting = 0.5f;

	private const float HighConformAngularSpeed = 180f;

	private const float PersonConformAngularSpeed = 30f;

	private const float CargoHeightAboveFloor = 0f;

	private const float PersonHeightAboveFloor = 0.2f;

	private const float PersonCamPivotDevForward = 0.4f;

	private const float PersonTimeTiltDownward = 3f;

	public string ItemName => null;

	public bool CanBeChosen => false;

	public bool RopePrepForReel
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsBalloonGone => false;

	public int UniqueId => 0;

	public PersonUserInput Person => null;

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	public void SetToDeploy(int scanSessionNumber)
	{
	}

	public void SetToCancel(SkyHook skyHook)
	{
	}

	public void SetCaught(SkyHook skyHook)
	{
	}

	private void SetTowed()
	{
	}

	public void SetToReel()
	{
	}

	public void SetToSettle()
	{
	}

	public void SetToStore()
	{
	}

	public void SetCut(Vector3 posCutter, bool wrongAlignment = true, bool balloonHit = false)
	{
	}

	public void SetDropped(bool dueToGear = false)
	{
	}

	private void SetGoneWhenStoring()
	{
	}

	private void ResetPhaseToNoneAndClearSkyHook()
	{
	}

	private void EnableDisableItemPhys(SkyHook.ItemPhase forPhase)
	{
	}

	private void TowReelUpdate(float dt, Transform ropeSectionItemJoint, bool dropOnGearLowered = true, bool forceHigherAngularSpeed = false)
	{
	}

	private Vector3 ItemLocationUpdate(float dt, Transform ropeSectionItemJoint, bool forceHigherAngularSpeed = false)
	{
		return default(Vector3);
	}

	private void TryDeployDroppedItemParachute()
	{
	}

	public bool CheckClearOfObstructionsAbove()
	{
		return false;
	}

	public bool CheckCaughtByAnother(SkyHook skyHook)
	{
		return false;
	}

	public bool VerifyBalloonTrigger(Collider trigger)
	{
		return false;
	}

	private void CreateKit()
	{
	}

	private void DestroyKit()
	{
	}
}
