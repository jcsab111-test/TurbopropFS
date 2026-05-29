using System.Runtime.CompilerServices;

namespace Unity.Services.Core
{
	internal static class UnityServicesBuilder
	{
		internal delegate IUnityServices CreationDelegate(string servicesId);

		[CompilerGenerated]
		private static CreationDelegate _003CInstanceCreationDelegate_003Ek__BackingField;

		internal static CreationDelegate InstanceCreationDelegate
		{
			[CompilerGenerated]
			set
			{
				_003CInstanceCreationDelegate_003Ek__BackingField = value;
			}
		}
	}
}
