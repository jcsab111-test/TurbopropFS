using System;
using UnityEngine;

[Serializable]
public sealed class AmmoData
{
	public RoundType RoundType;

	[Space(5f)]
	public float Damage;

	public float DamageRadius;

	public float ImpartedBlastImpulse;

	[Space(5f)]
	public float Speed;

	[Space(5f)]
	public float Length;

	public float Radius;

	public int NumDivs;

	[Range(0.1f, 0.9f)]
	public float ConicalLengthRatio;

	[Space(5f)]
	public float BlastEffectRadius;

	public float BlastEffectTime;

	public GameObject BlastParticlesPrefab;

	[HideInInspector]
	public Vector3[] Vertices;

	[HideInInspector]
	public Vector2[] UVs;

	[HideInInspector]
	public int[] Indices;

	[HideInInspector]
	public int NumVertices;

	[HideInInspector]
	public int NumIndices;

	[HideInInspector]
	public int NumBlastVertices;

	[HideInInspector]
	public int NumBlastIndices;

	private const float DirUVLengthConical = 0.2f;

	private const float DirUVLengthFull = 0.45f;

	public void Init()
	{
	}
}
