using System.Collections;

namespace System.ComponentModel
{
	public class ComponentCollection : ReadOnlyCollectionBase
	{
		public virtual IComponent this[string name] => null;
	}
}
