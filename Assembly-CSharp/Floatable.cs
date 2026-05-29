using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Floatable : ExplicitInitBehaviour, IDamageReceiver
{
	[Serializable]
	public sealed class Floater
	{
		public Transform Trans;

		public Vector3 InclinesCos;

		[Range(0f, 0.5f)]
		public float Attenuation;

		public float SinkRate;

		public Damageable.DamageType DamageType;

		public float HDecelCoef;

		[HideInInspector]
		public Vector3 Extents;

		[HideInInspector]
		public Vector3 DiagonalsLen;

		private float volume;

		private float diagonalSectionInv;

		private float sectionToVolume;

		private float sinkedStatus;

		public bool Disabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void Init()
		{
		}

		public float RefreshSinking(float dt, float additionalSinkRate = 0f)
		{
			return 0f;
		}

		public float GetUnderwaterVolume(float underwaterSection)
		{
			return 0f;
		}

		public float GetUnderwaterRatio(float underwaterSection)
		{
			return 0f;
		}

		public void Rupture(float addSinkRate)
		{
		}
	}

	public enum WaterDeviceType : byte
	{
		Rudder = 0,
		Thruster = 1,
		Propeller = 2,
		BowFlap = 10
	}

	[Serializable]
	public sealed class WaterDevice
	{
		public WaterDeviceType DeviceType;

		public Transform Trans;

		public float Fraction;

		public float Param;

		public bool Deactivated
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}

	public Floater[] Floaters;

	[Space(5f)]
	public float MaxVSpeed;

	public float MaxVDeceleration;

	[Space(5f)]
	public float MaxHSpeed;

	public float MaxHDeceleration;

	public bool IsSurfaceSkimmer;

	[Space(5f)]
	public float DepthOffsetHitCollider;

	public string WaterSFXParams;

	public Transform WaterMask;

	public Transform WaterlineMask;

	public float WaterlineMaskLocalMinY;

	public bool WaterlineMaskOffsetsWithShadow;

	public bool HideWaterMasksWhenFlipped;

	[Space(5f)]
	public bool FloodsOnBackDmgType;

	public bool FloodsOnPartialDmgType;

	protected Rigidbody ownRigid;

	protected Damageable damageable;

	protected float maxRadius;

	protected float crtWaterY;

	protected float waterlineMaskYOffset;

	protected Vector3 waterlineMaskDefaultLocalPos;

	protected float timeAddedWreckHitCollider;

	protected float timeLastAddedSFX;

	protected float maxVSpeedInv;

	protected float maxHSpeedSqInv;

	private bool inWater;

	protected bool isFlooded;

	protected float crtMassDisplaced;

	protected float massInv;

	protected float additionalSinkRate;

	public bool InWater
	{
		get
		{
			return false;
		}
		protected set
		{
		}
	}

	public bool IsFlooded
	{
		get
		{
			return false;
		}
		protected set
		{
		}
	}

	public override void ExplicitInit()
	{
	}

	protected virtual void Awake()
	{
	}

	protected virtual void FixedUpdate()
	{
	}

	protected virtual void RefreshWaterlineMask(float dt)
	{
	}

	protected virtual void ResetWhenOutOfWater()
	{
	}

	protected bool IsFloodingOnBackDmg(Damageable.DamageType dmgType)
	{
		return false;
	}

	protected bool IsFloodingOnPartialDmg(Damageable.DamageType dmgType)
	{
		return false;
	}

	protected virtual bool TryApplyDamage(Floater floater, bool damaged, float vSpeed, float hSpeed)
	{
		return false;
	}

	protected void RuptureFloaters(float addSinkRate)
	{
	}

	public virtual void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
