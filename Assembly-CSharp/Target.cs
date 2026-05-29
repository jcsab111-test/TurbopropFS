using System.Collections.Generic;
using UnityEngine;

public sealed class Target
{
	public Transform Trans;

	public Rigidbody Rigid;

	public Damageable Dmgable;

	public List<Collider> Colliders;

	public float Radius;

	public float MaxSpeed;

	public const float MaxStandardAcc = 10f;

	public const float MaxStandardAccInv = 0.1f;

	public Vector3 Position => default(Vector3);

	public Vector3 Velocity => default(Vector3);

	public float GetLocusRadius(float time, float veloStart)
	{
		return 0f;
	}

	public static Target MarkTarget(GameObject objTarget, float maxSpeedKmh)
	{
		return null;
	}
}
