using System;
using UnityEngine.Bindings;

namespace UnityEngine.SceneManagement
{
	[Serializable]
	[NativeHeader("Runtime/Export/SceneManager/Scene.bindings.h")]
	public struct Scene
	{
		[SerializeField]
		[HideInInspector]
		private int m_Handle;

		public int handle => 0;

		public override int GetHashCode()
		{
			return 0;
		}

		public override bool Equals(object other)
		{
			return false;
		}
	}
}
