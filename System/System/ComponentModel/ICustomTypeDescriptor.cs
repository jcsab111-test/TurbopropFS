namespace System.ComponentModel
{
	public interface ICustomTypeDescriptor
	{
		AttributeCollection GetAttributes();

		TypeConverter GetConverter();

		PropertyDescriptorCollection GetProperties();

		PropertyDescriptorCollection GetProperties(Attribute[] attributes);

		object GetPropertyOwner(PropertyDescriptor pd);
	}
}
