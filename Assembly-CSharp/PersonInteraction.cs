using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class PersonInteraction : ExplicitInitBehaviour, IDamageReceiver
{
	public enum TypeItem
	{
		CaptainSeat = 1,
		CopilotSeat = 2,
		JumpSeat = 3,
		FlightPanel = 6,
		Door = 10,
		ParaDoor = 11,
		EmergencyDoor = 12,
		CockpitDoor = 13,
		InnerDoor = 14,
		PassengerSeat = 20,
		PassengerBed = 21,
		CargoRamp = 25,
		Wings = 28,
		Flaps = 30,
		Spoilers = 31,
		Ailerons = 32,
		Elevator = 33,
		Rudder = 34,
		Engine = 40,
		BladesAng = 42,
		BladesLen = 43,
		Gear = 45,
		Strobes = 50,
		RefuelingProbe = 55,
		CargoHookIn = 60,
		CargoHookOut = 61,
		Hoist = 65,
		Vehicle = 150,
		VehicleControls = 151,
		Cargo = 180
	}

	public enum CategoryItem
	{
		Seat = 0,
		Door = 1,
		Flaps = 2,
		Engine = 3,
		Other = 4
	}

	public enum TypeArea : byte
	{
		Undefined = 0,
		Outside = 1,
		Border = 2,
		Inside = 4,
		Cockpit = 8,
		CargoBay = 0x10
	}

	[Serializable]
	public sealed class InteractiveItem
	{
		public string Params;

		public TypeItem ItemType;

		[HideInInspector]
		public CategoryItem ItemCateg;

		public TypeArea AreaType;

		public Transform Container;

		public Vector4[] Spheres;

		public Damageable.DamageType DamageType;

		[HideInInspector]
		public int[] Values;

		[HideInInspector]
		public int UniqueId;

		private bool planarIntersection;

		public bool IsOff { get; set; }

		public bool IsPilotingSeat => false;

		public void Init()
		{
		}

		public float CheckRay(Vector3 pos, Vector3 dir, TypeArea areaType, float maxDist)
		{
			return 0f;
		}
	}

	public InteractiveItem[] Items;

	[HideInInspector]
	public List<ButtonGeneric> Buttons;

	[HideInInspector]
	public UISlider Slider;

	[HideInInspector]
	public GameObject Lines;

	protected PersonUserInput person;

	protected FollowCams cams;

	protected PanelGame gamePanel;

	protected TypeArea areaType;

	protected InteractiveItem selectedItem;

	protected InteractiveItem prevSelectedItem;

	protected float distSelectedItem;

	protected string crtSeatedLabel;

	private float dtPile;

	private float dtPileTrySame;

	private static bool FixedUpdateCallbackAdded;

	private static bool ToComputeRaycast;

	protected const float MaxDistIntersect = 100f;

	protected const float MaxDistOutsidePadding = 1.5f;

	protected const float MaxDistInsidePadding = 0.2f;

	protected static float CrtMaxDistInters;

	protected static float LatestTimeInters;

	protected static int NextUniqueId;

	private const float TimePile = 0.2f;

	private const float TimePileTrySame = 1.1f;

	protected readonly string StrOnSeatLabel;

	protected readonly string StrInBedLabel;

	protected readonly string StrSeatedFunc;

	public string SelectedItemTitle => null;

	public int SelectedItemUniqueId => 0;

	public float DistSelectedItem => 0f;

	public bool FreezeInteraction
	{
		set
		{
		}
	}

	public PersonUserInput Person => null;

	public override void ExplicitInit()
	{
	}

	protected virtual void Start()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public void EnableDisableItems(bool enable, TypeItem itemType)
	{
	}

	public void EnableDisableItems(bool enable, TypeItem itemType, Transform container)
	{
	}

	protected abstract void Update();

	private static void FixedUpdateCallback()
	{
	}

	protected void OnCamMoved(FollowCams followCams)
	{
	}

	protected void RetrievePerson()
	{
	}

	protected virtual void DetectArea(Vector3 camPos, bool reset = false)
	{
	}

	protected bool CanTrySetNewInteraction()
	{
		return false;
	}

	protected bool ValidateSelectedItem(CategoryItem categ, int valIdx = -1)
	{
		return false;
	}

	protected bool ValidateSelectedItemByType(TypeItem itemType)
	{
		return false;
	}

	public virtual void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
