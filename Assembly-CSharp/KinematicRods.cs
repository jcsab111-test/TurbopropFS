using System;
using UnityEngine;

public class KinematicRods : MonoBehaviour
{
	[Serializable]
	public sealed class KineRod
	{
		public Transform RodPivot;

		public Transform AlignPos;

		public float SignZAxis;

		public GameObject ActiveMarker;

		public Transform StableUpAxis;

		private float invSign;

		public void Actuate()
		{
		}
	}

	public KineRod[] Rods;

	private void Update()
	{
	}
}
