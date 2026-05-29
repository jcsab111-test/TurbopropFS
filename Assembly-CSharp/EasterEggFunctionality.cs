using System;
using UnityEngine;

public sealed class EasterEggFunctionality : MonoBehaviour
{
	[Serializable]
	public sealed class Functionality
	{
		public string AnimClipName;

		[HideInInspector]
		public AnimationState AnimState;

		public void Init(int i, Animation animation)
		{
		}

		public void RunAnim(Animation animation, bool runFwd)
		{
		}
	}

	public Animation OwnAnimation;

	public Functionality[] Functionalities;

	private void Awake()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	private void OnTriggerExit(Collider other)
	{
	}

	private void ExecuteTrigger(Collider other, bool enter)
	{
	}
}
