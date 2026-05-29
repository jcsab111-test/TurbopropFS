namespace System.ComponentModel
{
	public abstract class CustomTypeDescriptor : ICustomTypeDescriptor
	{
		private readonly ICustomTypeDescriptor _parent;

		public virtual AttributeCollection GetAttributes()
		{
			return null;
		}

		public virtual TypeConverter GetConverter()
		{
			return null;
		}

		public virtual PropertyDescriptorCollection GetProperties()
		{
			return null;
		}

		public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			return null;
		}

		public virtual object GetPropertyOwner(PropertyDescriptor pd)
		{
			return null;
		}
	}
}
