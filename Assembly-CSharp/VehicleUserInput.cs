using UnityEngine;

[RequireComponent(typeof(VehiclePhysics))]
public class VehicleUserInput : Controllable
{
	[Space(5f)]
	public Transform CamRabbit;

	private VehiclePhysics vehiclePhys;

	private Vector2 steerReceived;

	private float throttleReceived;

	private float brakesReceived;

	private Vector3 camRabbitLocalPos;

	private int camRabbitSet;

	public override ControlStatus State
	{
		get
		{
			return default(ControlStatus);
		}
		set
		{
		}
	}

	public override Useful.EventReceivers[] WarningEventReceivers => null;

	public bool FreeLook => false;

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	protected override void Update()
	{
	}

	private void FixedUpdate()
	{
	}

	private void ReceiveSteerInput(Vector2 input)
	{
	}

	public void ReceiveThrottleInput(Vector2 input)
	{
	}

	private void ReceiveBrakesInput(GameObject buttonObject)
	{
	}

	public void ReceiveBrakesInput(bool brake, bool playClickSound = false)
	{
	}

	private void ReceiveAutoBrakesInput()
	{
	}

	private void ReceiveReverseInput()
	{
	}

	public void SetFreeLook(bool val)
	{
	}
}
