using System.Runtime.CompilerServices;

namespace System.Resources
{
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
	public sealed class SatelliteContractVersionAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CVersion_003Ek__BackingField;

		public SatelliteContractVersionAttribute(string version)
		{
		}
	}
}
