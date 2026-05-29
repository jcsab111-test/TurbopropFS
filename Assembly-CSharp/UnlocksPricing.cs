using System;
using System.Collections.Generic;
using UnityEngine;

public class UnlocksPricing : MonoBehaviour
{
	[Serializable]
	public sealed class LevelsBatch
	{
		public string Prefix;

		[Space(4f)]
		public int BeginUnlockPrice;

		public int FinalUnlockPrice;

		public float ExponentPrice;

		[Space(4f)]
		public int[] BeginReward;

		public int[] FinalReward;

		public float[] ExponentReward;

		[Space(4f)]
		public bool Enabled;

		public void SetPrices(List<LevelInProgression> progression)
		{
		}
	}

	[Serializable]
	public sealed class LevelInProgression
	{
		public Mission Mission;

		public UnlockAcquisition Unlock;

		public int[] NumWings;

		[Space(4f)]
		public int[] Balance;

		public LevelInProgression(Mission mission, MissionsManager missionsMng)
		{
		}

		public void SetNumWings(int rewardIdx, int numWings)
		{
		}
	}

	[Space(5f)]
	public MissionsManager MissionsMng;

	[Space(5f)]
	public LevelsBatch[] Batches;

	[Space(5f)]
	public List<LevelInProgression> Progression;

	[Space(5f)]
	public Vector3 PosGraph;

	public Vector3 PosGraph2;

	public float BarHeightPerUnit;

	public float BarsSpacing;

	[Space(5f)]
	[Range(0f, 3f)]
	public int ShowBalance;

	public void BuildLevelsProgression()
	{
	}

	public void SetPricing()
	{
	}

	public void CalculateBalance()
	{
	}
}
