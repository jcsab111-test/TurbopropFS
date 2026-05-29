using System.Runtime.InteropServices;

namespace System.ComponentModel
{
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[DesignerCategory("Component")]
	public class Component : MarshalByRefObject
	{
		private static readonly object EventDisposed;

		protected virtual bool CanRaiseEvents => false;

		internal bool CanRaiseEventsInternal => false;
	}
}
