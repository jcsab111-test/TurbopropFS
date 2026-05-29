using System;
using UnityEngine;

public class MenuControls : MenuBase
{
	[Serializable]
	public sealed class MobileControlPreset
	{
		public UICheckbox Checkbox;

		[Space(5f)]
		public Useful.MobileControlMethod RollInputType;

		public Useful.MobileControlMethod RollOutputType;

		public float RollSensitivity;

		public float RollSmoothness;

		[Space(5f)]
		public Useful.MobileControlMethod PitchInputType;

		public Useful.MobileControlMethod PitchOutputType;

		public bool PitchInvert;

		public float PitchSensitivity;

		public float PitchSmoothness;

		[Space(5f)]
		public Useful.MobileControlMethod SteerInputType;

		public bool SteerDependsOnSpeed;

		public bool SteerSmooth;

		public float SteerSensitivity;

		[Space(5f)]
		public float MoveSensitivity;

		public float RotateSensitivity;

		public const int NumDataPoints = 15;

		public const float DefaultValue = 100f;

		public bool IsValid => false;

		public float AverageRollPitchSense => 0f;

		public void LoadControlPreset(string presetKey)
		{
		}

		public void SaveControlPreset(string presetKey)
		{
		}

		public void ChangeControlPreset()
		{
		}

		public bool IsSameAsSettings()
		{
			return false;
		}
	}

	[Space(5f)]
	public MobileControlPreset[] Presets;

	[Space(5f)]
	public GameObject GroupDesktop;

	public GameObject GroupMobile;

	[Space(5f)]
	public UICheckbox RollTiltCheckbox;

	public UICheckbox RollJoystickCheckbox;

	public UICheckbox RollAngleCheckbox;

	public UICheckbox RollAngSpeedCheckbox;

	public UISlider RollSenseSlider;

	public UISlider RollSmoothSlider;

	public Transform RollGraphArea;

	public Transform[] RollGraphDots;

	[Space(5f)]
	public UICheckbox PitchTiltCheckbox;

	public UICheckbox PitchJoystickInvertedCheckbox;

	public UICheckbox PitchJoystickDirectCheckbox;

	public UICheckbox PitchAngleCheckbox;

	public UICheckbox PitchAngSpeedCheckbox;

	public UICheckbox PitchElevationCheckbox;

	public UISlider PitchSenseSlider;

	public UISlider PitchSmoothSlider;

	public Transform PitchGraphArea;

	public Transform[] PitchGraphDots;

	[Space(3f)]
	public UICheckbox KeyboardPitchInvertCheckbox;

	public UILabel[] KeyboardUpLabels;

	public UILabel[] KeyboardDownLabels;

	[Space(5f)]
	public float GraphsWidth;

	public float GraphsBorder;

	[Space(5f)]
	public UICheckbox SteerTiltCheckbox;

	public UICheckbox SteerJoystickXAxisCheckbox;

	public UICheckbox SteerJoystickCircularCheckbox;

	public UICheckbox SteerDependCheckbox;

	public UICheckbox SteerSmoothCheckbox;

	public UISlider SteerSenseSlider;

	[Space(5f)]
	public UISlider MoveSenseSlider;

	public UISlider RotateSenseSlider;

	private UIManager manager;

	private bool[] dontExecOptionsFirstTime;

	public const int IdxBeginnerPreset = 0;

	public const int IdxFullJoystickPreset = 2;

	public const int IdxMixedPreset = 3;

	private const int IdxCustomPresetA = 4;

	private const int IdxCustomPresetB = 5;

	private static readonly string CustomPresetAKey;

	private static readonly string CustomPresetBKey;

	private static readonly string RollInputKey;

	private static readonly string RollOutputKey;

	private static readonly string RollSenseKey;

	private static readonly string RollSmoothKey;

	private static readonly string PitchInputKey;

	private static readonly string PitchOutputKey;

	private static readonly string PitchInvertKey;

	private static readonly string PitchSenseKey;

	private static readonly string PitchSmoothKey;

	private static readonly string SteerInputKey;

	private static readonly string SteerDependKey;

	private static readonly string SteerSenseKey;

	private static readonly string SteerSmoothKey;

	private static readonly string MoveSenseKey;

	private static readonly string RotateSenseKey;

	public void OneTimeInit(UIManager manager, string prevVersion)
	{
	}

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}

	public override void SetActive(bool value)
	{
	}

	private bool DontExecOptions(int idx)
	{
		return false;
	}

	private bool DontExecOptionCheck(int val)
	{
		return false;
	}

	private void OnBeginnerTiltPreset(int val)
	{
	}

	private void OnFullTiltPreset(int val)
	{
	}

	private void OnFullJoystickPreset(int val)
	{
	}

	private void OnMixedPreset(int val)
	{
	}

	private void OnCustomPresetA(int val)
	{
	}

	private void OnCustomPresetB(int val)
	{
	}

	private void OnSelectPreset(int val, int idx)
	{
	}

	public void SetPreset(int idx, bool atStart)
	{
	}

	public void ChangeRollPitchSensitivityExternal(float sensitivity)
	{
	}

	public float GetCrtAverageSensitivity()
	{
		return 0f;
	}

	private void OnSaveToPresetA()
	{
	}

	private void OnSaveToPresetB()
	{
	}

	private void SaveToPreset(int idx, string presetKey, bool playSound = true)
	{
	}

	public void TrySaveCurrentSettingsToPreset()
	{
	}

	private void OnSettingsChange(bool playSound = true)
	{
	}

	private void OnRollTilt(int val)
	{
	}

	private void OnRollJoystick(int val)
	{
	}

	private bool GetRollJoystickCheck()
	{
		return false;
	}

	private void SetRollInput(Useful.MobileControlMethod inputType, bool atStart = false)
	{
	}

	private void OnRollAngle(int val)
	{
	}

	private void OnRollAngSpeed(int val)
	{
	}

	private bool GetRollAngleCheck()
	{
		return false;
	}

	private void SetRollOutput(Useful.MobileControlMethod outputType, bool atStart = false)
	{
	}

	private void OnRollSensitivity(float sliderVal)
	{
	}

	private float GetRollSensitivitySliderVal()
	{
		return 0f;
	}

	private void SetRollSensitivity(float sliderVal, bool atStart = false)
	{
	}

	private void OnRollSmoothness(float sliderVal)
	{
	}

	private float GetRollSmoothnessSliderVal()
	{
		return 0f;
	}

	private void SetRollSmoothness(float sliderVal, bool atStart = false)
	{
	}

	private void OnPitchTilt(int val)
	{
	}

	private void OnPitchJoystickInverted(int val)
	{
	}

	private void OnPitchJoystickDirect(int val)
	{
	}

	private bool GetPitchJoystickCheck()
	{
		return false;
	}

	private void SetPitchInput(Useful.MobileControlMethod inputType, bool atStart = false)
	{
	}

	private void OnPitchAngle(int val)
	{
	}

	private void OnPitchAngSpeed(int val)
	{
	}

	private void OnPitchElevation(int val)
	{
	}

	private int GetPitchModeCheck()
	{
		return 0;
	}

	private void SetPitchOutput(Useful.MobileControlMethod outputType, bool atStart = false)
	{
	}

	private void OnPitchInvertedKeyboard(int val)
	{
	}

	private bool GetPitchInvertCheck()
	{
		return false;
	}

	public void SetPitchInvert(bool val, bool atStart = false, bool keyboard = false)
	{
	}

	private void OnPitchSensitivity(float sliderVal)
	{
	}

	private float GetPitchSensitivitySliderVal()
	{
		return 0f;
	}

	private void SetPitchSensitivity(float sliderVal, bool atStart = false)
	{
	}

	private void OnPitchSmoothness(float sliderVal)
	{
	}

	private float GetPitchSmoothnessSliderVal()
	{
		return 0f;
	}

	private void SetPitchSmoothness(float sliderVal, bool atStart = false)
	{
	}

	private void OnSteerTilt(int val)
	{
	}

	private void OnSteerJoystickXAxis(int val)
	{
	}

	private void OnSteerJoystickCircular(int val)
	{
	}

	private Useful.MobileControlMethod GetSteerInput()
	{
		return default(Useful.MobileControlMethod);
	}

	private void SetSteerInput(Useful.MobileControlMethod inputType, bool atStart = false)
	{
	}

	private void OnSteerSpeedDepend(int val)
	{
	}

	private bool GetSteerSpeedDependCheck()
	{
		return false;
	}

	public void SetSteerSpeedDepend(bool val, bool atStart = false)
	{
	}

	private void OnSteerSmooth(int val)
	{
	}

	private bool GetSteerSmoothCheck()
	{
		return false;
	}

	public void SetSteerSmooth(bool val, bool atStart = false)
	{
	}

	private void OnSteerSensitivity(float sliderVal)
	{
	}

	private float GetSteerSensitivitySliderVal()
	{
		return 0f;
	}

	private void SetSteerSensitivity(float sliderVal, bool atStart = false)
	{
	}

	private void OnMoveSensitivity(float sliderVal)
	{
	}

	private float GetMoveSensitivitySliderVal()
	{
		return 0f;
	}

	private void SetMoveSensitivity(float sliderVal, bool atStart = false)
	{
	}

	private void OnRotateSensitivity(float sliderVal)
	{
	}

	private float GetRotateSensitivitySliderVal()
	{
		return 0f;
	}

	private void SetRotateSensitivity(float sliderVal, bool atStart = false)
	{
	}

	private void RefreshRollCurves()
	{
	}

	private void RefreshPitchCurves()
	{
	}
}
