using System;

[Serializable]
public sealed class Infraction
{
	public enum Severity
	{
		Minor = 0,
		Major = 1,
		Severe = 2
	}

	public enum Kind
	{
		None = 0,
		Overshoot_Runway = 1,
		Scrape_Fuselage = 2,
		Bump_Into_Object = 3,
		Stall_Aircraft = 4,
		Exceed_Taxiing_Speed = 5,
		Exceed_Gear_Down_Speed = 6,
		Exceed_Flaps_On_Speed = 7,
		Exceed_Critical_Speed = 8,
		Takeoff_Without_Flaps = 9,
		Land_Without_Flaps = 10,
		Takeoff_With_Ramp_Open = 11,
		Run_Out_Of_Fuel = 12,
		Endanger_Allied_Assets = 13,
		Endanger_Civilian_Assets = 14,
		Damage_Own_Aircraft = 15,
		Damage_Own_Vehicle = 16,
		Damage_Allied_Assets = 17,
		Damage_Civilian_Assets = 18,
		Damage_Cargo = 19,
		Lose_Cargo = 20,
		Land_Dangerously = 21,
		Takeoff_Without_Permission = 22,
		Land_Without_Permission = 23,
		Fire_Without_Permission = 24,
		Enter_Restricted_Area = 25,
		Abandon_Aircraft_In_Flight = 26,
		Disobey_Order = 27,
		Destroy_Own_Aircraft = 28,
		Destroy_Own_Vehicle = 29,
		Destroy_Allied_Assets = 30,
		Destroy_Civilian_Assets = 31
	}

	public Kind InfKind;

	public Severity InfSeverity;

	public int CrtStatus;
}
