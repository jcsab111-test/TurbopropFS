using System.Runtime.CompilerServices;

namespace System.ComponentModel
{
	public class ListChangedEventArgs : EventArgs
	{
		[CompilerGenerated]
		private readonly PropertyDescriptor _003CPropertyDescriptor_003Ek__BackingField;

		public ListChangedType ListChangedType { get; }

		public int NewIndex { get; }

		public int OldIndex { get; }

		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex)
		{
		}

		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, PropertyDescriptor propDesc)
		{
		}

		public ListChangedEventArgs(ListChangedType listChangedType, PropertyDescriptor propDesc)
		{
		}

		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, int oldIndex)
		{
		}
	}
}
