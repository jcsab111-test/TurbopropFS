using UnityEngine;

public class Gun : MonoBehaviour
{
	public Transform Muzzle;

	public RoundType RoundType;

	public float MaxRange;

	public float Dispersion;

	public float RateOfFire;

	public int AmmoCount;

	public int AmmoConsumptionDecrement;

	[Space(6f)]
	public AudioClip SoundClip;

	public float SoundVolume;

	public float SoundPitch;

	public float SoundMinDist;

	public float SoundMaxDist;

	[Space(6f)]
	public bool Shooting;

	protected Rigidbody ownRigid;

	protected float fireTime;

	protected float fireTimer;

	protected bool playSoundDirectly;

	public float ProjectileSpeed { get; private set; }

	public Vector3 RigidVelocity => default(Vector3);

	public virtual void Start()
	{
	}

	protected virtual void Update()
	{
	}

	protected virtual bool Fire()
	{
		return false;
	}
}
