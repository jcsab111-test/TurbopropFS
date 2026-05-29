using UnityEngine;

public class MenuSettings : MenuBase
{
	public bool ResetSettings;

	[Space(5f)]
	public UISlider MasterVolumeSlider;

	public UISlider AlarmsVolumeSlider;

	[Space(5f)]
	public UISlider UISidesOffsetSlider;

	public UISlider UITransparencySlider;

	public UISlider UIHUDTransparencySlider;

	public UISprite[] UIHUDGlasses;

	public UISlider HUDTransparencySlider;

	public Material HUDMaterial;

	public float HUDMaxAlpha;

	public UISlider HUDsColorSlider;

	public Color[] HUDColors;

	[Space(5f)]
	public UISlider CollisionWarnTimeSlider;

	public float MaxColWarnTime;

	[Space(5f)]
	public UISlider UnitsMeasureSlider;

	public UILabel UnitsStandardLabel;

	public UILabel SpeedUnitLabel;

	public UILabel AltitudeUnitLabel;

	public UILabel DistanceUnitLabel;

	[Space(5f)]
	public UICheckbox AutoLevelCheckbox;

	[Space(5f)]
	public UICheckbox FPSLimit30Checkbox;

	public UICheckbox FPSLimit40Checkbox;

	public UICheckbox FPSLimit60Checkbox;

	public UICheckbox TerrainBumpCheckbox;

	public UICheckbox BlobShadowCheckbox;

	[Space(6f)]
	public UIPanel CamFlavoursPanel;

	private int deviceCode;

	private int prevDeviceCode;

	private UIManager manager;

	private WarningsDisplay warnings;

	private CamFlavourItem[] camFlavours;

	private float hudsColorSliderVal;

	private bool[] dontExecOptionsFirstTime;

	private int lowerFPSLimit;

	private int upperFPSLimit;

	private int highestFPSLimit;

	private float uiSidesOffset;

	private static readonly string DeviceUCodKey;

	private static readonly string MasterVolKey;

	private static readonly string AlarmsVolKey;

	private static readonly string ColWarnTimeKey;

	private static readonly string UnitsMeasureKey;

	private static readonly string UITranspKey;

	private static readonly string UIHUDTranspKey;

	private static readonly string HUDTranspKey;

	private static readonly string HUDsColorKey;

	private static readonly string FPSLimitKey;

	private static readonly string TerrainBumpKey;

	private static readonly string ShadowsQualKey;

	private static readonly string CamFlavoursKey;

	private static readonly string CamUsedLastKey;

	private static readonly string UISidesOffsetKey;

	public void OneTimeInit(UIManager manager, int osVersion)
	{
	}

	public void StoreOtherSettings()
	{
	}

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}

	private bool DontExecOptions(int idx)
	{
		return false;
	}

	private bool DontExecOptionCheck(int val)
	{
		return false;
	}

	private void OnMasterVolumeChanged(float sliderVal)
	{
	}

	private float GetMasterVolumeSliderVal()
	{
		return 0f;
	}

	private bool SetMasterVolume(float sliderVal, bool atStart = false)
	{
		return false;
	}

	private void OnAlarmsVolumeChanged(float sliderVal)
	{
	}

	private float GetAlarmsVolumeSliderVal()
	{
		return 0f;
	}

	private bool SetAlarmsVolume(float sliderVal, bool atStart = false)
	{
		return false;
	}

	private void OnCollisionWarnTimeChanged(float sliderVal)
	{
	}

	private float GetCollisionWarnTimeSliderVal()
	{
		return 0f;
	}

	private void SetCollisionWarnTime(float sliderVal, bool atStart = false)
	{
	}

	private void OnUnitsMeasureChanged(float sliderVal)
	{
	}

	private float GetUnitsMeasureSliderVal()
	{
		return 0f;
	}

	public void SetUnitsMeasure(float sliderVal, bool atStart = false, bool moveSlider = false)
	{
	}

	private void OnUISidesOffsetChange(float sliderVal)
	{
	}

	private float GetUISidesOffsetSliderVal()
	{
		return 0f;
	}

	private void SetUISidesOffset(float sliderVal, bool atStart = false)
	{
	}

	private void OnUITransparencyChange(float sliderVal)
	{
	}

	private float GetUITranspSliderVal()
	{
		return 0f;
	}

	private void SetUITransp(float sliderVal, bool atStart = false)
	{
	}

	private void OnUIHUDTransparencyChange(float sliderVal)
	{
	}

	private float GetUIHUDTranspSliderVal()
	{
		return 0f;
	}

	private void SetUIHUDTransp(float sliderVal, bool atStart = false)
	{
	}

	private void OnHUDTransparencyChange(float sliderVal)
	{
	}

	private float GetHUDTranspSliderVal()
	{
		return 0f;
	}

	private void SetHUDTransp(float sliderVal, bool atStart = false)
	{
	}

	private void OnHUDsColorChange(float sliderVal)
	{
	}

	private float GetHUDsColorSliderVal()
	{
		return 0f;
	}

	private void SetHUDsColor(float sliderVal, bool atStart = false)
	{
	}

	private void OnFPSLimit30Checked(int val)
	{
	}

	private void OnFPSLimit40Checked(int val)
	{
	}

	private void OnFPSLimit60Checked(int val)
	{
	}

	private int GetFPSLimit()
	{
		return 0;
	}

	private void SetFPSLimit(int val, bool atStart = false)
	{
	}

	private void OnTerrainBumpChecked(int val)
	{
	}

	private bool GetTerrainBump()
	{
		return false;
	}

	private void SetTerrainBump(bool val, bool atStart = false)
	{
	}

	private void OnBlobShadowChecked(int val)
	{
	}

	private bool GetBlobShadow()
	{
		return false;
	}

	private void SetBlobShadow(bool val, bool atStart = false)
	{
	}

	private void OnCamFlavourMoveUp(GameObject buttonSender)
	{
	}

	private void OnCamFlavourMoveDown(GameObject buttonSender)
	{
	}

	private void MoveCamFlavour(GameObject buttonSender, bool up)
	{
	}

	private void PopulateCamFlavours(int idxMovedTo = -1)
	{
	}

	private void SetCamFlavours(int[] vals, bool atStart = false)
	{
	}
}
