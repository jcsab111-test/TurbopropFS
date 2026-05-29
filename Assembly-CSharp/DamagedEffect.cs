using System;
using UnityEngine;

[Serializable]
public struct DamagedEffect
{
	public Vector3 LocalPosition;

	public Vector3 LocalEulers;

	public string ParticlePrefabName;

	[Space(4f)]
	public string SFXParams;

	public bool SFXIsLooped;

	[Space(4f)]
	public float MinFuelQtyNormalized;

	public float MinDuration;

	public float MaxDuration;

	public float StartDelay;

	public GameObject AttachDamagedEffect(Transform damagedPartTrans, bool zeroPosEulers = false)
	{
		return null;
	}
}
