using System;
using UnityEngine;

public abstract class Controllable : ExplicitInitBehaviour
{
	[Serializable]
	public class AuxCommand
	{
		public string AxisName;

		public bool OnDownOnly;

		public Useful.EventReceivers CommandReceiver;

		[HideInInspector]
		public float InputValue;

		public void Process(bool useKeyboard, GameObject thisGameObject)
		{
		}
	}

	public AuxCommand[] AuxiliaryCommands;

	protected ControlStatus state;

	public abstract ControlStatus State { get; set; }

	public virtual LimitedControl Limited { get; set; }

	public PhysSystem PhysSystem { get; protected set; }

	public PhysTypeSystem PhysType => default(PhysTypeSystem);

	public abstract Useful.EventReceivers[] WarningEventReceivers { get; }

	public ControlStatusUI StateUI { get; set; }

	protected virtual void Update()
	{
	}

	public bool LinkAuxCommandToButton(string axisName, GameObject button, string buttonFunc = "OnClick")
	{
		return false;
	}

	public virtual void DisableOnMissionEnded()
	{
	}
}
