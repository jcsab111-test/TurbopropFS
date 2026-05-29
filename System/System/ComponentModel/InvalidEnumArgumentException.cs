using System.Runtime.Serialization;

namespace System.ComponentModel
{
	[Serializable]
	public class InvalidEnumArgumentException : ArgumentException
	{
		public InvalidEnumArgumentException()
		{
		}

		public InvalidEnumArgumentException(string message)
		{
		}

		protected InvalidEnumArgumentException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
