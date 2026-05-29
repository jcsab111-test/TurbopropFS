using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Policy;
using System.Threading;

namespace System.Reflection
{
	[Serializable]
	[StructLayout((LayoutKind)0)]
	[ClassInterface(ClassInterfaceType.None)]
	[ComVisible(true)]
	[ComDefaultInterface(typeof(_Assembly))]
	internal class RuntimeAssembly : Assembly
	{
		internal IntPtr _mono_assembly;

		private object _evidence;

		internal ResolveEventHolder resolve_event_holder;

		private object _minimum;

		private object _optional;

		private object _refuse;

		private object _granted;

		private object _denied;

		internal bool fromByteArray;

		internal string assemblyName;

		public override string CodeBase => null;

		public override string FullName => null;

		internal override IntPtr MonoAssembly => (IntPtr)0;

		protected RuntimeAssembly()
		{
		}

		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		internal static RuntimeAssembly LoadWithPartialNameInternal(string partialName, Evidence securityEvidence, ref StackCrawlMark stackMark)
		{
			return null;
		}

		internal static RuntimeAssembly LoadWithPartialNameInternal(AssemblyName an, Evidence securityEvidence, ref StackCrawlMark stackMark)
		{
			return null;
		}

		public override AssemblyName GetName(bool copiedName)
		{
			return null;
		}

		public override Type GetType(string name, bool throwOnError, bool ignoreCase)
		{
			return null;
		}

		public override Module GetModule(string name)
		{
			return null;
		}

		public override Module[] GetModules(bool getResourceModules)
		{
			return null;
		}

		internal static byte[] GetAotId()
		{
			return null;
		}

		private static string get_code_base(Assembly a, bool escaped)
		{
			return null;
		}

		internal static string get_fullname(Assembly a)
		{
			return null;
		}

		internal static bool GetAotIdInternal(byte[] aotid)
		{
			return false;
		}

		internal static string GetCodeBase(Assembly a, bool escaped)
		{
			return null;
		}

		internal IntPtr GetManifestResourceInternal(string name, out int size, out Module module)
		{
			size = default(int);
			module = null;
			return (IntPtr)0;
		}

		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return false;
		}

		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		internal override Module[] GetModulesInternal()
		{
			return null;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override bool Equals(object o)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
