using UnityEngine;

public class Cannon : Gun
{
	[Space(6f)]
	public string RecoilAnimClip;

	public string ReloadAnimClip;

	public int RecoilAnimLayer;

	public int ReloadAnimLayer;

	[Space(6f)]
	public ParticleSystem MuzzleFlash;

	public float FlashFallBehindFactor;

	private Animation ownAnimation;

	public override void Start()
	{
	}

	protected override bool Fire()
	{
		return false;
	}
}
