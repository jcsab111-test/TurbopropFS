using System;
using System.Collections;
using UnityEngine.Events;

namespace UnityEngine.Advertisements.Utilities
{
	internal class UnityLifecycleManager : IUnityLifecycleManager, IDisposable
	{
		internal const string gameObjectName = "UnityEngine_UnityAds_CoroutineExecutor";

		private GameObject m_GameObject;

		private CoroutineExecutor m_CoroutineExecutor;

		private ApplicationQuit m_ApplicationQuit;

		private bool m_Disposed;

		private void Initialize()
		{
		}

		public Coroutine StartCoroutine(IEnumerator enumerator)
		{
			return null;
		}

		public void Post(Action action)
		{
		}

		public void Dispose()
		{
		}

		public void SetOnApplicationQuitCallback(UnityAction callback)
		{
		}
	}
}
