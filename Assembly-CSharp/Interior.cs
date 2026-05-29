using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PhysSystem), typeof(Animation))]
public class Interior : ExplicitInitBehaviour, IDamageReceiver
{
	public enum DoorState
	{
		Closed = 0,
		Closing = 1,
		Open = 10,
		Opening = 11,
		ToOpen = 12,
		JammedClosed = 20,
		JammedOpen = 21,
		Removed = 30
	}

	[Serializable]
	public sealed class DoorOperation
	{
		public string TextLabel;

		public int NumWordsSecondLine;

		public Transform Door;

		public Collider DoorCollider;

		[Space(4f)]
		public string AnimClipName;

		public bool AnimStartsOpen;

		public Transform[] AnimLimitCapsules;

		public int IdxTwinOperation;

		public int IdxReparenting;

		[Space(4f)]
		public int Removable;

		public float AddedDrag;

		public float SpeedLimit;

		public DelayClosing ClosingDelay;

		[Space(4f)]
		public float SoundPitch;

		public GameObject SoundParentObj;

		[HideInInspector]
		public AudioSource CrtAudioSource;

		private Interior interior;

		private AnimationState animState;

		private ButtonGeneric bttnAttached;

		private DoorState crtDoorState;

		private float crtAnimTimeLimit;

		private const float AnimTimeSlightlyOpen = 0.15f;

		private const float AnimTimeFullyOpen = 55f;

		private const float AnimTimeFlagToComputeOnFixedCallback = 99f;

		public int IdxOperation { get; private set; }

		public DoorState CrtDoorState
		{
			get
			{
				return default(DoorState);
			}
			set
			{
			}
		}

		public bool IsOpen => false;

		public bool IsOpenOrOpening => false;

		public bool IsClosedOrClosing => false;

		public bool IsUsableNow => false;

		public bool IsInnner { get; private set; }

		private bool IsRamp => false;

		public bool IsNotImplemented => false;

		public GameObject BttnGameObject => null;

		public void Init(int idxOp, Interior interior, Animation animation, int animLayer)
		{
		}

		public void Clear()
		{
		}

		public void AssignButton(ButtonGeneric button, int temporary = 0)
		{
		}

		private DoorOperation GetTwinOperation()
		{
			return null;
		}

		private bool IsOverSpeeding()
		{
			return false;
		}

		private void SendOverSpeedWarning()
		{
		}

		private void EnableDisableButtonSprites(bool enable)
		{
		}

		public void ForceSetOpen()
		{
		}

		public bool Toggle()
		{
			return false;
		}

		public bool OpenClose(bool open, bool forced = false)
		{
			return false;
		}

		public bool RemoveEject(bool applyDamage = true, bool runEndOfOpenAnim = false, bool forceRemove = false)
		{
			return false;
		}

		public bool JamUnjamOpen(bool jam)
		{
			return false;
		}

		public void Update()
		{
		}

		private bool ShouldStopOpenAnim(float crtAnimTime)
		{
			return false;
		}

		private float ShouldStartClosingAnimAt(float animLength)
		{
			return 0f;
		}

		private void PrepComputeAnimTimeLimit()
		{
		}

		private bool ClearTheCallbackForAnimTimeLimit()
		{
			return false;
		}

		private void ComputeAnimTimeLimitCallback()
		{
		}

		private void RefreshDoorCollider(bool refreshNow = false, bool remove = false)
		{
		}

		public void CloseIfStartsOpenInViewerMenu()
		{
		}
	}

	[Serializable]
	public struct Reparenting
	{
		public Transform Child;

		public Transform Parent;

		public void ExecuteReparenting()
		{
		}
	}

	public enum DelayClosing
	{
		None = 0,
		Delay001 = 1,
		Delay002 = 2,
		Delay003 = 3,
		Delay004 = 4,
		Delay005 = 5,
		Delay010 = 10,
		Delay015 = 15,
		Delay020 = 20,
		Delay030 = 30,
		Delay040 = 40,
		Delay050 = 50,
		Delay099 = 99
	}

	[Space(5f)]
	public GameObject[] InnerObjects;

	public int IdxLastInnerUseChildren;

	[Space(3f)]
	public GameObject[] InvVisObjects;

	[Space(5f)]
	public Light[] InteriorLights;

	public float LightsDayIntens;

	public float LightsNightIntens;

	[Space(5f)]
	public AudioClip DoorSoundAudioClip;

	public float DoorSoundVolume;

	public bool DoorSoundLooped;

	[Space(5f)]
	public DoorOperation[] DoorsOperations;

	public int IdxFirstInnerDoorOp;

	[Space(5f)]
	public List<Useful.EventReceivers> DoorsStatesChangedReceivers;

	public List<Useful.EventReceivers> InteriorVisChangedReceivers;

	[Space(5f)]
	public Reparenting[] Reparentings;

	private PhysSystem physSystem;

	private Animation ownAnimation;

	private bool interiorVisibleByCam;

	private bool interiorVisibleByDoors;

	private bool interiorVisibleByWindows;

	private bool interiorVisibleByPerson;

	private float dtPileRefreshDoorColliders;

	private bool colliderHasBeenRefreshed;

	public static readonly string StandardFlatDoorName;

	public static readonly string StandardRampDoorName;

	public static readonly string StandardHookDoorName;

	protected static int MaskCheckDoorAnimLimit;

	public bool IsInteriorVisible => false;

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	public void AssignButtons(ButtonGeneric[] buttons, ref int idxStart, ref float x, float y, float xDist)
	{
	}

	public void ChangeInnerObjectsVisibility(bool visible, int cam1Doors2Windows3Person4 = 1)
	{
	}

	private void ChangePartParent(int idxReparenting)
	{
	}

	private void AddSubtractDrag(bool add, ref float drag)
	{
	}

	private void PlayDoorSound(DoorOperation doorOp)
	{
	}

	private void StopDoorSound(DoorOperation doorOp)
	{
	}

	public bool CheckAnyDoorOpen(bool ignoreEjected = false)
	{
		return false;
	}

	public bool CheckAllDoorsClosed(bool ignoreEjected = false, bool closingDoesNotCount = true)
	{
		return false;
	}

	public bool CheckDoorClosed(int idxDoorOp)
	{
		return false;
	}

	public DoorOperation FindDoor(string identifier)
	{
		return null;
	}

	public DoorOperation FindDoor(Transform doorTrans)
	{
		return null;
	}

	public bool DoorOperationToggle(int idxDoorOp, bool playSound = true)
	{
		return false;
	}

	private void OnDoorOperation(GameObject buttonSender)
	{
	}

	public void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
