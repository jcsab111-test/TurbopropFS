using System;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;
using UnityEngineInternal;

namespace UnityEngine
{
	[RequiredByNativeCode]
	[NativeClass("Unity::Component")]
	[NativeHeader("Runtime/Export/Scripting/Component.bindings.h")]
	public class Component : Object
	{
		public Transform transform
		{
			[FreeFunction("GetTransform", HasExplicitThis = true, ThrowsException = true)]
			get
			{
				return null;
			}
		}

		public GameObject gameObject
		{
			[FreeFunction("GetGameObject", HasExplicitThis = true)]
			get
			{
				return null;
			}
		}

		public string tag => null;

		[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
		public Component GetComponent(Type type)
		{
			return null;
		}

		[FreeFunction(HasExplicitThis = true, ThrowsException = true)]
		internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue)
		{
		}

		public T GetComponent<T>()
		{
			return default(T);
		}

		[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
		public Component GetComponentInChildren(Type t, bool includeInactive)
		{
			return null;
		}

		public T GetComponentInChildren<T>([DefaultValue("false")] bool includeInactive)
		{
			return default(T);
		}

		[ExcludeFromDocs]
		public T GetComponentInChildren<T>()
		{
			return default(T);
		}

		public T[] GetComponentsInChildren<T>(bool includeInactive)
		{
			return null;
		}

		public T[] GetComponentsInChildren<T>()
		{
			return null;
		}

		[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
		public Component GetComponentInParent(Type t, bool includeInactive)
		{
			return null;
		}

		public T GetComponentInParent<T>()
		{
			return default(T);
		}

		public T[] GetComponents<T>()
		{
			return null;
		}

		public bool CompareTag(string tag)
		{
			return false;
		}

		[FreeFunction("SendMessage", HasExplicitThis = true)]
		public void SendMessage(string methodName, object value, SendMessageOptions options)
		{
		}

		public void SendMessage(string methodName, SendMessageOptions options)
		{
		}

		[FreeFunction("BroadcastMessage", HasExplicitThis = true)]
		public void BroadcastMessage(string methodName, [DefaultValue("null")] object parameter, [DefaultValue("SendMessageOptions.RequireReceiver")] SendMessageOptions options)
		{
		}

		public void BroadcastMessage(string methodName, SendMessageOptions options)
		{
		}
	}
}
