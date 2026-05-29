using UnityEngine.Bindings;
using UnityEngine.Events;
using UnityEngine.Scripting;

namespace UnityEngine
{
	[RequireComponent(typeof(Transform))]
	[NativeType("Runtime/Graphics/Mesh/SpriteRenderer.h")]
	public sealed class SpriteRenderer : Renderer
	{
		private UnityEvent<SpriteRenderer> m_SpriteChangeEvent;

		[RequiredByNativeCode]
		private void InvokeSpriteChanged()
		{
		}
	}
}
