using System;
using UnityEngine;

public class CamPivot : MonoBehaviour
{
	[Serializable]
	public enum Flavour
	{
		Forward_Floating = 0,
		Rearward_Floating = 1,
		Downward_Floating = 2,
		Track_Dir_Floating = 8,
		Forward_Attached_Wide = 10,
		Forward_Attached = 11,
		Rearward_Attached = 12,
		Downward_Attached = 13,
		Front_HUD = 20,
		Front_Top_Attached = 21,
		Tail_Attached = 22,
		Left_Attached = 30,
		Right_Attached = 31,
		Left_Top_Attached = 32,
		Right_Top_Attached = 33,
		Left_Rear_Attached = 34,
		Right_Rear_Attached = 35,
		Underside_Front = 50,
		Underside_Rear = 51,
		Tail_Near = 59,
		Cockpit_Captain = 60,
		Cockpit_Copilot = 61,
		Cockpit_Close_Captain = 62,
		Cockpit_Close_Copilot = 63,
		Cockpit_Instruments = 64,
		Cockpit_Center = 65,
		Cinematic_Static = 80,
		Cinematic_Follow = 81,
		Free_Orbit = 99,
		Special = 100,
		Search_Outside_Far = 110,
		Search_Outside_Close = 111,
		Search_Underside = 112,
		Search_Camera = 113,
		Incoming_Missile = 115,
		Gunship_Outside_Far = 120,
		Gunship_Outside_Close = 121,
		Gunship_Gun_View = 122,
		Gunship_Cannon1_View = 123,
		Gunship_Cannon2_View = 124,
		Gunship_Underside = 125,
		Gunship_Camera = 126,
		Weapon_Top = 140,
		Weapon_Near = 141,
		Weapon_Behind = 142,
		Bombing_Behind = 155,
		Cargo_Load = 160,
		Cargo_Drop_Behind = 164,
		Cargo_Hook_Behind = 168,
		Remote_HUD = 220,
		Remote_Drop = 224,
		Remote_Hook = 228,
		Remote_Incoming = 230,
		Person_Attached = 250,
		Invalid = 255
	}

	public enum Category
	{
		Undefined = 0,
		Floating = 1,
		Attached = 2,
		Near = 3,
		Interior = 4,
		Cinematic = 5,
		Special = 6
	}

	public enum Grouping
	{
		AircraftDefault = 0,
		AirCargoTransfer = 1,
		AirCargoAirdrop = 2,
		AirCargoHook = 3,
		AirSearchCam = 4,
		AirIncoming = 5,
		AirBombing = 12,
		AirGunship = 20,
		AirWeapon = 21,
		VehicleBase = 40,
		ShipBase = 80,
		RemoteDefault = 190,
		RemoteAirdrop = 192,
		RemoteHook = 193,
		RemoteIncoming = 194,
		PersonBase = 200,
		Any = 255
	}

	public enum Customize
	{
		None = 0,
		SetDefault = 1,
		SetZoomMode = 2,
		SetLookAtPoint = 3
	}

	public Flavour Flavo;

	public Category Categ;

	public Grouping Group;

	public float[] Params;

	[Space(5f)]
	public bool IsNear;

	public bool IsFloating;

	public bool IsHorizontal;

	public bool IsAttached;

	public bool IsZoomable;

	public bool CanShowVectorIcon;

	public bool VariableClipPlanes;

	public const float DefaultFieldOfView = 60f;

	public float FieldOfView => 0f;

	public float PrmDistance => 0f;

	public float PrmHeight => 0f;

	public float PrmElasticity => 0f;

	public float PrmLateralTurnDev => 0f;

	public Vector3 Position => default(Vector3);

	public Quaternion Rotation => default(Quaternion);

	public Vector3 EulerAngles => default(Vector3);

	public Quaternion ParentRotation => default(Quaternion);

	public Vector3 ForwardAxis => default(Vector3);

	public Vector3 LateralAxis => default(Vector3);

	public Vector3 UpwardAxis => default(Vector3);

	private void Awake()
	{
	}

	public Vector3 GetPositionWithDistHeight(bool useDist = true)
	{
		return default(Vector3);
	}

	public bool CanShowUIHUD(int idxUIHUD)
	{
		return false;
	}

	public static string GetCamPivotNameFromFlavour(Flavour flavour, bool caps)
	{
		return null;
	}
}
