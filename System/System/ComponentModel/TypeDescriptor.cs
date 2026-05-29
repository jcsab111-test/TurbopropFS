using System.Collections;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.ComponentModel
{
	public sealed class TypeDescriptor
	{
		private sealed class AttributeFilterCacheItem
		{
			private Attribute[] _filter;

			internal ICollection FilteredMembers;

			internal AttributeFilterCacheItem(Attribute[] filter, ICollection filteredMembers)
			{
			}

			internal bool IsValid(Attribute[] filter)
			{
				return false;
			}
		}

		private sealed class FilterCacheItem
		{
			private ITypeDescriptorFilterService _filterService;

			internal ICollection FilteredMembers;

			internal FilterCacheItem(ITypeDescriptorFilterService filterService, ICollection filteredMembers)
			{
			}

			internal bool IsValid(ITypeDescriptorFilterService filterService)
			{
				return false;
			}
		}

		private interface IUnimplemented
		{
		}

		private sealed class MemberDescriptorComparer : IComparer
		{
			public static readonly MemberDescriptorComparer Instance;

			public int Compare(object left, object right)
			{
				return 0;
			}
		}

		private sealed class MergedTypeDescriptor : ICustomTypeDescriptor
		{
			private ICustomTypeDescriptor _primary;

			private ICustomTypeDescriptor _secondary;

			internal MergedTypeDescriptor(ICustomTypeDescriptor primary, ICustomTypeDescriptor secondary)
			{
			}

			AttributeCollection ICustomTypeDescriptor.GetAttributes()
			{
				return null;
			}

			TypeConverter ICustomTypeDescriptor.GetConverter()
			{
				return null;
			}

			PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
			{
				return null;
			}

			PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
			{
				return null;
			}

			object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
			{
				return null;
			}
		}

		private sealed class TypeDescriptionNode : TypeDescriptionProvider
		{
			private struct DefaultExtendedTypeDescriptor : ICustomTypeDescriptor
			{
				private TypeDescriptionNode _node;

				private object _instance;

				internal DefaultExtendedTypeDescriptor(TypeDescriptionNode node, object instance)
				{
					_node = null;
					_instance = null;
				}

				AttributeCollection ICustomTypeDescriptor.GetAttributes()
				{
					return null;
				}

				TypeConverter ICustomTypeDescriptor.GetConverter()
				{
					return null;
				}

				PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
				{
					return null;
				}

				PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
				{
					return null;
				}

				object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
				{
					return null;
				}
			}

			private struct DefaultTypeDescriptor : ICustomTypeDescriptor
			{
				private TypeDescriptionNode _node;

				private Type _objectType;

				private object _instance;

				internal DefaultTypeDescriptor(TypeDescriptionNode node, Type objectType, object instance)
				{
					_node = null;
					_objectType = null;
					_instance = null;
				}

				AttributeCollection ICustomTypeDescriptor.GetAttributes()
				{
					return null;
				}

				TypeConverter ICustomTypeDescriptor.GetConverter()
				{
					return null;
				}

				PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
				{
					return null;
				}

				PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
				{
					return null;
				}

				object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
				{
					return null;
				}
			}

			internal TypeDescriptionNode Next;

			internal TypeDescriptionProvider Provider;

			internal TypeDescriptionNode(TypeDescriptionProvider provider)
			{
			}

			public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args)
			{
				return null;
			}

			public override IDictionary GetCache(object instance)
			{
				return null;
			}

			public override ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance)
			{
				return null;
			}

			protected internal override IExtenderProvider[] GetExtenderProviders(object instance)
			{
				return null;
			}

			public override Type GetReflectionType(Type objectType, object instance)
			{
				return null;
			}

			public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
			{
				return null;
			}
		}

		[TypeDescriptionProvider("System.Windows.Forms.ComponentModel.Com2Interop.ComNativeDescriptor, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
		private sealed class TypeDescriptorComObject
		{
		}

		private sealed class TypeDescriptorInterface
		{
		}

		private static WeakHashtable _providerTable;

		private static Hashtable _providerTypeTable;

		private static Hashtable _defaultProviders;

		private static WeakHashtable _associationTable;

		private static int _metadataVersion;

		private static int _collisionIndex;

		private static BooleanSwitch TraceDescriptor;

		private static readonly Guid[] _pipelineInitializeKeys;

		private static readonly Guid[] _pipelineMergeKeys;

		private static readonly Guid[] _pipelineFilterKeys;

		private static readonly Guid[] _pipelineAttributeFilterKeys;

		private static object _internalSyncObject;

		[CompilerGenerated]
		private static RefreshEventHandler Refreshed;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static Type ComObjectType => null;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static Type InterfaceType => null;

		internal static int MetadataVersion => 0;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static void AddProvider(TypeDescriptionProvider provider, Type type)
		{
		}

		private static void CheckDefaultProvider(Type type)
		{
		}

		public static object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args)
		{
			return null;
		}

		private static ArrayList FilterMembers(IList members, Attribute[] attributes)
		{
			return null;
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static object GetAssociation(Type type, object primary)
		{
			return null;
		}

		public static AttributeCollection GetAttributes(Type componentType)
		{
			return null;
		}

		public static AttributeCollection GetAttributes(object component)
		{
			return null;
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static AttributeCollection GetAttributes(object component, bool noCustomTypeDesc)
		{
			return null;
		}

		internal static IDictionary GetCache(object instance)
		{
			return null;
		}

		public static TypeConverter GetConverter(Type type)
		{
			return null;
		}

		internal static ICustomTypeDescriptor GetDescriptor(Type type, string typeName)
		{
			return null;
		}

		internal static ICustomTypeDescriptor GetDescriptor(object component, bool noCustomTypeDesc)
		{
			return null;
		}

		internal static ICustomTypeDescriptor GetExtendedDescriptor(object component)
		{
			return null;
		}

		private static string GetExtenderCollisionSuffix(MemberDescriptor member)
		{
			return null;
		}

		private static Type GetNodeForBaseType(Type searchType)
		{
			return null;
		}

		public static PropertyDescriptorCollection GetProperties(object component)
		{
			return null;
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static PropertyDescriptorCollection GetProperties(object component, bool noCustomTypeDesc)
		{
			return null;
		}

		public static PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes)
		{
			return null;
		}

		public static PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes, bool noCustomTypeDesc)
		{
			return null;
		}

		private static PropertyDescriptorCollection GetPropertiesImpl(object component, Attribute[] attributes, bool noCustomTypeDesc, bool noAttributes)
		{
			return null;
		}

		internal static TypeDescriptionProvider GetProviderRecursive(Type type)
		{
			return null;
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static Type GetReflectionType(Type type)
		{
			return null;
		}

		private static TypeDescriptionNode NodeFor(Type type)
		{
			return null;
		}

		private static TypeDescriptionNode NodeFor(Type type, bool createDelegator)
		{
			return null;
		}

		private static TypeDescriptionNode NodeFor(object instance)
		{
			return null;
		}

		private static TypeDescriptionNode NodeFor(object instance, bool createDelegator)
		{
			return null;
		}

		private static ICollection PipelineAttributeFilter(int pipelineType, ICollection members, Attribute[] filter, object instance, IDictionary cache)
		{
			return null;
		}

		private static ICollection PipelineFilter(int pipelineType, ICollection members, object instance, IDictionary cache)
		{
			return null;
		}

		private static ICollection PipelineInitialize(int pipelineType, ICollection members, IDictionary cache)
		{
			return null;
		}

		private static ICollection PipelineMerge(int pipelineType, ICollection primary, ICollection secondary, object instance, IDictionary cache)
		{
			return null;
		}

		private static void RaiseRefresh(Type type)
		{
		}

		public static void Refresh(Type type)
		{
		}

		private static bool ShouldHideMember(MemberDescriptor member, Attribute attribute)
		{
			return false;
		}

		public static void SortDescriptorArray(IList infos)
		{
		}
	}
}
