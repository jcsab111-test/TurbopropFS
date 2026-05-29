using System;
using UnityEngine;

public class ObjectDetail : MonoBehaviour
{
	[Serializable]
	public sealed class LevelLOD
	{
		public Renderer[] Renderers;

		public void ShowHide(bool show)
		{
		}
	}

	public LevelLOD[] LevelsLOD;

	[Space(5f)]
	public int UniqueLODForAll;

	public void UseLOD(int levelLOD)
	{
	}

	public void Hide()
	{
	}
}
