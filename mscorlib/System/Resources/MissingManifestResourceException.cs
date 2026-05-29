using System.Runtime.Serialization;

namespace System.Resources
{
	[Serializable]
	public class MissingManifestResourceException : SystemException
	{
		public MissingManifestResourceException()
		{
		}

		protected MissingManifestResourceException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
