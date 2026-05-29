using UnityEngine;

[RequireComponent(typeof(AircraftPhysics))]
public class AircraftUserInput : Controllable
{
	[Space(5f)]
	public float LerpElevationInput;

	private AircraftPhysics aircraftPhys;

	private AircraftAIInput aiInput;

	private float rollReceived;

	private float pitchReceived;

	private float yawReceived;

	private float throttleReceived;

	private float brakesReceived;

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

	public override LimitedControl Limited
	{
		get
		{
			return default(LimitedControl);
		}
		set
		{
		}
	}

	public bool ThrottleInUseNow { get; set; }

	public override Useful.EventReceivers[] WarningEventReceivers => null;

	public override void ExplicitInit()
	{
	}

	private void Awake()
	{
	}

	private void FixedUpdate()
	{
	}

	public void FullStop(bool stop)
	{
	}

	private void ReceiveRollPitchInput(Vector2 input)
	{
	}

	private void ReceiveYawInput(Vector2 input)
	{
	}

	public void ReceiveThrottleInput(Vector2 input)
	{
	}

	private void ReceiveGearInput()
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

	private void ReceiveReverserInput()
	{
	}

	private void ReceiveEngine1Input()
	{
	}

	private void ReceiveEngine2Input()
	{
	}

	private void ReceiveEngine3Input()
	{
	}

	private void ReceiveEngine4Input()
	{
	}

	private void ReceiveEngineInput(int engineIdx)
	{
	}

	private void ReceiveFlapsDecreaseInput()
	{
	}

	private void ReceiveFlapsIncreaseInput()
	{
	}

	private void ReceiveFlapsInput(bool increase)
	{
	}
}
