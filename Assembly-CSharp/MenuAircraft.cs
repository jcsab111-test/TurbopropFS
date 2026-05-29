using System;
using UnityEngine;

public class MenuAircraft : MenuBaseMain
{
	[Serializable]
	public sealed class AircraftData
	{
		public string Name;

		public string Description;

		public ButtonGeneric Button;

		[HideInInspector]
		public AircraftPhysics Aircraft;

		[HideInInspector]
		public CamViews AircraftCamViews;

		[HideInInspector]
		public Interior AircraftInterior;

		[HideInInspector]
		public MatIllumOcc AircraftMat;

		public bool Fill(Mission crtMission, int id)
		{
			return false;
		}

		public void Release()
		{
		}
	}

	public UICheckbox MenuCheckbox;

	[Space(5f)]
	public AircraftData[] Data;

	[Space(5f)]
	public UILabel Name;

	public UILabel Description;

	public UILabel Length;

	public UILabel Width;

	public UILabel Height;

	public UILabel MaxSpeed;

	public UILabel CriticalSpeed;

	public UILabel StallSpeed;

	public UILabel TakeoffSpeed;

	public UILabel LandingSpeed;

	public UILabel TakeoffDist;

	public UILabel LandingDist;

	public UILabel GLimits;

	public UILabel TWRatio;

	public ButtonGeneric[] Buttons;

	public UILabel LandingGearTitle;

	[Space(5f)]
	public float DefaultCamDist;

	public float DefaultCamXDeg;

	public float DefaultCamYDeg;

	public float DefaultCamFOV;

	private UIManager manager;

	private MissionsManager missionsMng;

	private int idxSelectedAircraft;

	private bool atStart;

	private bool zoomCloseIn;

	private const int IdxLndGearBttn = 0;

	private const int IdxDoorsBttn = 1;

	private const int IdxInteriorBttn = 2;

	private const int IdxLiveryBttn = 3;

	public void OneTimeInit(UIManager manager)
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	private Interior.DoorState GetDoorsStates()
	{
		return default(Interior.DoorState);
	}

	private void OnSelectAircraft(GameObject buttonSender)
	{
	}

	private void SelectAircraft(int idx)
	{
	}

	private void SetVariableInfo(AircraftPhysics aircraft, bool refreshLndGearLabel = true)
	{
	}

	private string GetDistString(float distM, bool shortDist = true)
	{
		return null;
	}

	private string GetSpeedString(float speedMS)
	{
		return null;
	}

	private void OnLandingGear()
	{
	}

	private void OnDoors()
	{
	}

	private void OnInterior()
	{
	}

	private void OnLivery()
	{
	}

	public override UICheckbox GetMenuCheckbox()
	{
		return null;
	}
}
