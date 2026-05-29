using System;
using System.Collections.Generic;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
	public enum InteractionType
	{
		NoSlowdown = 0,
		ContinueAndExit = 1,
		ContinueAndLinger = 2
	}

	public enum ConditionType
	{
		Button = 0,
		TimeWait_ms = 20,
		Checkpoint_id = 50,
		Checkpoints_reached = 51,
		SpeedFwd_kmh = 79,
		Speed_kmh = 80,
		Altitude_m = 81,
		GndDist_m = 82,
		Heading_deg = 83,
		DistTraveled_mm = 84,
		Throttle_percent = 120,
		Gear_0_1 = 121,
		Brakes_0_1 = 122,
		AutoBrakes_0_1 = 123,
		Reversers_0_1 = 124,
		AllEnginesActive_0_1 = 140,
		Pitch_angle = 160,
		Roll_angle = 161,
		YawInput_percent = 162,
		PitchInput_percent = 163,
		RollInput_percent = 164
	}

	public enum ComparisonType
	{
		Smaller = -2,
		SmallerEqual = -1,
		Equal = 0,
		BiggerEqual = 1,
		Bigger = 2,
		Countdown = 3,
		Always = 10
	}

	public enum OperatorType
	{
		And = 0,
		AndToAlways = 1,
		Or = 10,
		OrToAlways = 11
	}

	[Serializable]
	public sealed class Condition
	{
		public ConditionType Type;

		public ComparisonType Comp;

		public int Value;

		public OperatorType ToNext;

		public bool Evaluate(int valCompare)
		{
			return false;
		}
	}

	[Serializable]
	public class TutorialBox
	{
		public GameObject MessageBox;

		public InteractionType Interaction;

		public float InteractionParam;

		public Useful.EventReceivers EventReceiver;

		public List<PanelGame.UIBlock> ShowHideCtrls;

		public List<Condition> EnterConditions;

		public List<Condition> ExitConditions;

		public float SlowDown;

		private bool buttonPressed;

		public void Activate(Tutorial tutorial)
		{
		}

		public void Deactivate(Tutorial tutorial, bool resetCtrls = false)
		{
		}

		public void ForceExitConditions()
		{
		}

		public void ShowHideUIBlocks(Tutorial tutorial, bool reset = false)
		{
		}

		public bool IsButtonPressed(GameObject lastButtonPressed, bool forMobiles)
		{
			return false;
		}

		public void TryMove()
		{
		}

		public UILabel GetMessageLabel()
		{
			return null;
		}
	}

	public int TutorialIdx;

	public bool ForMobiles;

	public List<TutorialBox> SequenceBoxes;

	private int crtBoxIdx;

	private bool crtBoxOn;

	private float timeWaitEnter;

	private float timeWaitExit;

	private ModTraining mod;

	private PanelGame gamePanel;

	private PhysSystem physSystem;

	private Animation ownAnimation;

	private AnimationState animState;

	private GameObject lastButtonPressed;

	public const int IdxBttnEventFinishTutorial = 1000;

	public static readonly string NameInfoTextLabel;

	private const float SlowedDownTimeScale = 0.2f;

	private const float SlowedDownTimeScaleSpeed = 2f;

	private const float SlowDownStartCountTime = 1f;

	private const float SlowDownEndCountTime = 1.2f;

	private const float InteractParamPlaySound = 1f;

	public bool IsOn { get; private set; }

	public int CurrentBoxIdx => 0;

	public TutorialBox CurrentBox => null;

	public void Init(ModTraining mod, PanelGame gamePanel, Controllable controllable)
	{
	}

	private void OnDestroy()
	{
	}

	public void AdjustAnchors()
	{
	}

	private void Update()
	{
	}

	private bool EvaluateConditions(TutorialBox box, bool enter)
	{
		return false;
	}

	private void OnButtonPress(GameObject buttonPressed)
	{
	}

	private void OnButtonPress01(GameObject buttonPressed)
	{
	}

	private void OnButtonPress02(GameObject buttonPressed)
	{
	}

	private void OnButtonPress03(GameObject buttonPressed)
	{
	}

	private void OnButtonPress04(GameObject buttonPressed)
	{
	}

	private void OnButtonPress05(GameObject buttonPressed)
	{
	}

	private void OnButtonPress06(GameObject buttonPressed)
	{
	}

	private void OnButtonPress07(GameObject buttonPressed)
	{
	}

	private void OnButtonPress08(GameObject buttonPressed)
	{
	}

	private void OnButtonPress09(GameObject buttonPressed)
	{
	}

	private void OnButtonPressFinish(GameObject buttonPressed)
	{
	}

	private void ExecuteButtonPress(GameObject buttonPressed, int idxBttnEvent)
	{
	}

	private void OnAnimationEvent(int idxAnimEvent)
	{
	}
}
