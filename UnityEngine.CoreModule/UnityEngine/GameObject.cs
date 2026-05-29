using System;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;
using UnityEngineInternal;

namespace UnityEngine
{
	[ExcludeFromPreset]
	[NativeHeader("Runtime/Export/Scripting/GameObject.bindings.h")]
	[UsedByNativeCode]
	public sealed class GameObject : Object
	{
		public Transform transform
		{
			[FreeFunction("GameObjectBindings::GetTransform", HasExplicitThis = true)]
			get
			{
				return null;
			}
		}

		public int layer
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool activeSelf
		{
			[NativeMethod(Name = "IsSelfActive")]
			get
			{
				return false;
			}
		}

		public bool activeInHierarchy
		{
			[NativeMethod(Name = "IsActive")]
			get
			{
				return false;
			}
		}

		public string tag
		{
			[FreeFunction("GameObjectBindings::GetTag", HasExplicitThis = true)]
			get
			{
				return null;
			}
			[FreeFunction("GameObjectBindings::SetTag", HasExplicitThis = true)]
			set
			{
			}
		}

		[FreeFunction("GameObjectBindings::CreatePrimitive")]
		public static GameObject CreatePrimitive(PrimitiveType type)
		{
			return null;
		}

		public T GetComponent<T>()
		{
			return default(T);
		}

		[FreeFunction(Name = "GameObjectBindings::GetComponentFromType", HasExplicitThis = true, ThrowsException = true)]
		[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
		public Component GetComponent(Type type)
		{
			return null;
		}

		[NativeWritableSelf]
		[FreeFunction(Name = "GameObjectBindings::GetComponentFastPath", HasExplicitThis = true, ThrowsException = true)]
		internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue)
		{
		}

		[FreeFunction(Name = "GameObjectBindings::GetComponentInChildren", HasExplicitThis = true, ThrowsException = true)]
		[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
		public Component GetComponentInChildren(Type type, bool includeInactive)
		{
			return null;
		}

		[FreeFunction(Name = "GameObjectBindings::GetComponentInParent", HasExplicitThis = true, ThrowsException = true)]
		[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
		public Component GetComponentInParent(Type type, bool includeInactive)
		{
			return null;
		}

		[ExcludeFromDocs]
		public T GetComponentInParent<T>()
		{
			return default(T);
		}

		public T GetComponentInParent<T>([DefaultValue("false")] bool includeInactive)
		{
			return default(T);
		}

		[FreeFunction(Name = "GameObjectBindings::GetComponentsInternal", HasExplicitThis = true, ThrowsException = true)]
		private Array GetComponentsInternal(Type type, bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, object resultList)
		{
			return null;
		}

		public T[] GetComponents<T>()
		{
			return null;
		}

		public T[] GetComponentsInChildren<T>(bool includeInactive)
		{
			return null;
		}

		public T[] GetComponentsInChildren<T>()
		{
			return null;
		}

		public void SendMessage(string methodName, SendMessageOptions options)
		{
		}

		[FreeFunction(Name = "MonoAddComponentWithType", HasExplicitThis = true)]
		private Component Internal_AddComponentWithType(Type componentType)
		{
			return null;
		}

		[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
		public Component AddComponent(Type componentType)
		{
			return null;
		}

		public T AddComponent<T>() where T : Component
		{
			return null;
		}

		[NativeMethod(Name = "SetSelfActive")]
		public void SetActive(bool value)
		{
		}

		[FreeFunction(Name = "GameObjectBindings::CompareTag", HasExplicitThis = true)]
		public bool CompareTag(string tag)
		{
			return false;
		}

		[FreeFunction(Name = "Scripting::SendScriptingMessage", HasExplicitThis = true)]
		public void SendMessage(string methodName, [DefaultValue("null")] object value, [DefaultValue("SendMessageOptions.RequireReceiver")] SendMessageOptions options)
		{
		}

		public GameObject(string name)
		{
		}

		public GameObject()
		{
		}

		public GameObject(string name, params Type[] components)
		{
		}

		[FreeFunction(Name = "GameObjectBindings::Internal_CreateGameObject")]
		private static void Internal_CreateGameObject([Writable] GameObject self, string name)
		{
		}

		[FreeFunction(Name = "GameObjectBindings::Find")]
		public static GameObject Find(string name)
		{
			return null;
		}
	}
}
