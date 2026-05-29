using System.Collections.Generic;

namespace UnityEngine.Advertisements
{
	public sealed class MetaData
	{
		private readonly IDictionary<string, object> m_MetaData;

		public string category { get; private set; }

		public MetaData(string category)
		{
		}

		public void Set(string key, object value)
		{
		}

		public object Get(string key)
		{
			return null;
		}

		public IDictionary<string, object> Values()
		{
			return null;
		}

		internal string ToJSON()
		{
			return null;
		}
	}
}
