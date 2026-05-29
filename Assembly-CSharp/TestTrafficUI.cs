using System;
using System.Collections.Generic;
using UnityEngine;

public class TestTrafficUI : MonoBehaviour
{
	[Serializable]
	public sealed class TestAirport
	{
		public Airport Ap;

		public Transform ApInUI;

		public List<Transform> SchedulesInUI;
	}

	public TestAirport[] TestAirports;

	[Space(5f)]
	public Transform TimeNowPos;

	public float XStartTimeNow;

	public GameObject PrefabTestSchedule;

	public float XStart;

	public float MinSize;

	private float scalingFactor;

	private float timeStart;

	public void PrepBeforeMission(float refSizeTTaxi, float timeStart)
	{
	}

	public void Refresh(float timeNow)
	{
	}
}
