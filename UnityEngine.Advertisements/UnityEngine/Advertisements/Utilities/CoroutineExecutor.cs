using System;
using System.Collections.Generic;

namespace UnityEngine.Advertisements.Utilities
{
	internal class CoroutineExecutor : MonoBehaviour
	{
		public int referenceCount;

		public readonly Queue<Action> queue;

		private void Update()
		{
		}
	}
}
