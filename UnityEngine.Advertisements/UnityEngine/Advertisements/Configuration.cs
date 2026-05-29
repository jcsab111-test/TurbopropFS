using System.Collections.Generic;

namespace UnityEngine.Advertisements
{
	internal sealed class Configuration
	{
		public bool enabled { get; }

		public string defaultPlacement { get; }

		public Dictionary<string, bool> placements { get; }

		public Configuration(string configurationResponse)
		{
		}
	}
}
