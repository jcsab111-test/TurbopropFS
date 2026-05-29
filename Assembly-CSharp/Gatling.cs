using UnityEngine;

public class Gatling : Gun
{
	[Space(6f)]
	public Transform Barrels;

	public float SpinSpeed;

	public float TimeBetweenSoundBursts;

	private float crtSpinSpeed;

	private float burstsSoundTimer;

	public override void Start()
	{
	}

	protected override void Update()
	{
	}
}
