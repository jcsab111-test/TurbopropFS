using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CargoBay : ExplicitInitBehaviour
{
	public enum Entrance
	{
		Front = 0,
		Back = 1,
		Both = 2
	}

	public enum TransferMode
	{
		Unplanned = 0,
		UnplannedNow = 1,
		CargoDirector = 10
	}

	public enum AirdropConfig
	{
		NA = 0,
		OK = 1,
		TooLow = 2,
		TooHigh = 3,
		NotOpen = 4,
		OnHold = 5
	}

	public enum Hold
	{
		ForNone = 0,
		ForTransfer = 1,
		ForAirdrop = 2,
		ForSkyHook = 3,
		ForHook = 4
	}

	[CompilerGenerated]
	private sealed class _003CExecuteUnplannedTransfer_003Ed__68 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CargoBay _003C_003E4__this;

		public CargoBay otherCargoBay;

		private Controllable _003CthisControllable_003E5__2;

		private Controllable _003CotherControllable_003E5__3;

		private Interior.DoorOperation _003CdoorOpThis_003E5__4;

		private Interior.DoorOperation _003CdoorOpOther_003E5__5;

		private CargoBay _003CfromCargoBay_003E5__6;

		private CargoBay _003CtoCargoBay_003E5__7;

		private CargoManager.CargoTransferInst _003CtransferInst_003E5__8;

		private List<CargoItem> _003CtransferItems_003E5__9;

		private float _003CcenteredOffset_003E5__10;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CExecuteUnplannedTransfer_003Ed__68(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CExecuteUnplannedTransfer_003Ed__69 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CargoBay _003C_003E4__this;

		public CargoItem newCargoItem;

		public float destLongitude;

		public float destLatitude;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CExecuteUnplannedTransfer_003Ed__69(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public Transform Pivot;

	[Space(5f)]
	public float DistFront;

	public float DistBack;

	public float Width;

	public float LengthRamp;

	public float LengthFlat;

	public Entrance Entry;

	[Space(5f)]
	public TransferMode HandleTransfer;

	public Hold HoldMode;

	[Space(5f)]
	public PhysSystem PhysSystem;

	public Interior Interior;

	public MatIllumOcc MatIllumOcclusion;

	[Space(5f)]
	public List<CargoItem> Items;

	private int cleanRigidParams;

	private bool transferOrder;

	private int numItemsToDrop;

	private float timeHold;

	private Transform rampBumperPivot;

	public const float DistEntranceOverlap = 1f;

	public const float SpeedTransfer = 3f;

	private const int FlagUnknownRowDrop = 10;

	private const float DelayBetweenDrops = 0.4f;

	public float DistTotal => 0f;

	public string RouteFlag => null;

	public Vector3 DropOutFullVelocity => default(Vector3);

	public int NumItemsToDrop => 0;

	public CargoItemDispenser HasSubItemsDispenser => null;

	public WarningsDisplay.WarnType ExternallyDenied { get; set; }

	public bool IsTransferOrdered => false;

	private float TimeNow => 0f;

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	private void LateUpdate()
	{
	}

	private void SetCargoItemInside(CargoItem item, float longitude, float latitude, bool asChild)
	{
	}

	public void AddCargoItem(CargoItem item, float longitude, float latitude, float rotation = -1f)
	{
	}

	public void AddCargoItem(CargoItemVehicle item)
	{
	}

	public void RemoveCargoItem(CargoItem item)
	{
	}

	public Vector3 GetInsideBayPositionLocal(float longitude, float latitude)
	{
		return default(Vector3);
	}

	public Vector3 GetInsideBayDirectionLocal(CargoItem item)
	{
		return default(Vector3);
	}

	public Vector3 GetInsideBayPositionWS(float longitude, float latitude)
	{
		return default(Vector3);
	}

	public Vector3 GetInsideBayDirection(CargoItem item)
	{
		return default(Vector3);
	}

	public float GetDropOutDistance(CargoItem item)
	{
		return 0f;
	}

	public float GetTotalItemsLength()
	{
		return 0f;
	}

	public float GetItemsCenteredOffset()
	{
		return 0f;
	}

	public Interior.DoorOperation GetFlatDoorStatus()
	{
		return null;
	}

	public Interior.DoorOperation GetRampDoorStatus()
	{
		return null;
	}

	public Interior.DoorOperation GetHookDoorStatus()
	{
		return null;
	}

	public bool IsRampOrFlatDoorOpen(bool includeOpeningNow, bool checkRamp = true, bool checkFlat = true, bool includeRemovedDoor = false)
	{
		return false;
	}

	public void SetFlatDoorClosingDelay(Interior.DelayClosing closingDelay)
	{
	}

	public bool CheckObstructingEntrance(PhysSystem physSystem)
	{
		return false;
	}

	private void OnReceiveCargoTransferOrder()
	{
	}

	public void StorePickedUpCargoItem(CargoItem newCargoItem, float longitude, float latitude)
	{
	}

	public bool StorePickedUpCargoItem(CargoItem newCargoItem, bool showWarnigs = true)
	{
		return false;
	}

	public bool CheckSpaceForPickedUpCargoItem(out float longitude, out float latitude, bool showWarnings = true)
	{
		longitude = default(float);
		latitude = default(float);
		return false;
	}

	[IteratorStateMachine(typeof(_003CExecuteUnplannedTransfer_003Ed__68))]
	private IEnumerator ExecuteUnplannedTransfer(CargoBay otherCargoBay)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CExecuteUnplannedTransfer_003Ed__69))]
	private IEnumerator ExecuteUnplannedTransfer(CargoItem newCargoItem, float destLongitude, float destLatitude)
	{
		return null;
	}

	private Controllable GetRelatedControllable()
	{
		return null;
	}

	private void TweakRampBumper(float stateBumper)
	{
	}

	public bool CheckAlignedWith(CargoBay otherCargoBay, float deviationLimit = 1f, float separationTolerance = 0.2f)
	{
		return false;
	}

	public AirdropConfig IsConfiguredForAirdrop(float minGroundDist = 2f, float maxGroundDist = 100000f)
	{
		return default(AirdropConfig);
	}

	public void RefreshNumItemsCanDrop(int preferredNumItems = int.MinValue)
	{
	}

	public bool BeginCargoDrop(CargoItem specificItem = null)
	{
		return false;
	}

	public bool CanItemBeDroppedNow(CargoItem itemToDrop)
	{
		return false;
	}

	public bool OnAirdrop(FollowCams camsFollowItemDrop = null)
	{
		return false;
	}

	public bool VerifyNotHoldForAnother(Hold holdForThis, bool showWarning)
	{
		return false;
	}

	public Hold VerifyHoldForAnotherOp(Hold holdForThis, bool showWarning)
	{
		return default(Hold);
	}

	public Hold HoldForOperation(Hold holdForThis, float duration = 0.5f, bool showWarning = false)
	{
		return default(Hold);
	}

	public bool ClearHoldForOperation(Hold onlyWhenHoldForThis)
	{
		return false;
	}

	public void ClearHoldForOperation()
	{
	}
}
