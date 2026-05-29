public static class Nomenclature
{
	public sealed class AircaftClassOrType
	{
		public char Letter;

		public string Meaning;

		public char Special;

		public AircaftClassOrType(char letter, string meaning, char special = '-')
		{
		}

		public bool IsCompatibleWithClass(AircaftClassOrType otherClass)
		{
			return false;
		}
	}

	public sealed class VehicleClass
	{
		public string Letters;

		public string Meaning;

		public VehicleClass(string letters, string meaning)
		{
		}
	}

	public static readonly AircaftClassOrType[] AircraftClasses;

	public static readonly AircaftClassOrType[] AircraftTypes;

	public static readonly VehicleClass[] GroundVehicleClasses;

	public static readonly VehicleClass[] WaterVehicleClasses;

	public static VehicleClass RefuelingVehicleClass;

	private const int AInt = 65;

	static Nomenclature()
	{
	}

	public static string[] GetAircraftNameMeaning(string aircraftName, out AircaftClassOrType act1, out AircaftClassOrType act2, out AircaftClassOrType act3)
	{
		act1 = null;
		act2 = null;
		act3 = null;
		return null;
	}

	private static AircaftClassOrType GetAircraftClassOrTypeFromLetter(char letter, AircaftClassOrType otherClass = null)
	{
		return null;
	}

	public static string[] GetGroundVehicleNameMeaning(string vehicleName, out VehicleClass vc)
	{
		vc = null;
		return null;
	}
}
