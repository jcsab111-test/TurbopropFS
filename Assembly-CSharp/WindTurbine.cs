using UnityEngine;

public class WindTurbine : ExplicitInitBehaviour
{
	[Space(5f)]
	public Rigidbody Rotor;

	public float MinRPM;

	public float MaxRPM;

	[Space(5f)]
	public Vector3 PosLightRotor;

	public Vector3 PosLightNacelle;

	private float maxAngSpeedDeg;

	private const float SizeLights = 4f;

	private static readonly Color ColorLights;

	public override void ExplicitInit()
	{
	}
}
