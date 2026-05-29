using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Damageable : MonoBehaviour
{
	public enum DamageMsgParam
	{
		the_landing_gear = 10,
		a_wing = 20,
		an_engine = 25,
		the_back_fuselage = 30,
		the_fuselage = 40,
		the_tail = 50,
		the_body = 55,
		a_door = 60,
		a_wheel = 65,
		a_thing = 95,
		_malfunction_ = 97,
		_silent_ = 98,
		______ = 99,
		the_runway = 100,
		the_ground = 110,
		the_water = 120,
		an_object = 130,
		blast = 190,
		projectiles = 200
	}

	public enum DamageType
	{
		None = 0,
		Full = 1,
		Partial = 2,
		PartialButDead = 3,
		OutRunway = 5,
		LeftWing = 10,
		RightWing = 11,
		LeftWingTip = 12,
		RightWingTip = 13,
		Engine1 = 14,
		Engine2 = 15,
		Engine3 = 16,
		Engine4 = 17,
		AllEngines = 22,
		OutOfFuel = 23,
		Nose = 29,
		Back = 30,
		Tail = 31,
		NoseGear = 32,
		LeftGear = 33,
		RightGear = 34,
		AllLandingGear = 39,
		Wheel01 = 40,
		Wheel02 = 41,
		Wheel03 = 42,
		Wheel04 = 43,
		Wheel05 = 44,
		Wheel06 = 45,
		AllWheels = 59,
		Door1 = 60,
		Door2 = 61,
		Door3 = 62,
		Door4 = 63,
		Door5 = 64,
		Door6 = 65,
		Door7 = 66,
		Door8 = 67,
		AllDoors = 79,
		Weapon1 = 80,
		Weapon2 = 81,
		Weapon3 = 82,
		Weapon4 = 83,
		AllWeapons = 95,
		Radar = 98,
		Misc = 99,
		Num = 100
	}

	[Serializable]
	public sealed class DamageData
	{
		public DamageType DamageType;

		public float HPRemaining;

		public DamageMsgParam PartMsgParam;

		public DamageMsgParam EnvMsgParam;

		public WreckDetails Wreck;

		public Damageable Dmgable;

		public WarningsDisplay.WarnType WarnType;

		public bool IsNoneOrMinimal => false;

		public DamageData(DamageType damageType, float hpRemaining, DamageMsgParam partMsgParam, DamageMsgParam envMsgParam, WreckDetails wreck, Damageable dmgable)
		{
		}

		public bool IsAffectingOther(DamageType otherType)
		{
			return false;
		}

		public static bool IsAffectingSecondary(DamageType primary, DamageType secondary)
		{
			return false;
		}
	}

	[Serializable]
	public class WreckDetails
	{
		[HideInInspector]
		public string Name;

		public DamageType DamageType;

		public float Damage;

		public float ProjectileDamageCanTake;

		public float ImpactMinSpeed;

		public Vector3 ImpactSafeVector;

		public float ImpactUnsafeSpeed;

		public float AddedDrag;

		[Space(4f)]
		public DamageMsgParam PartMsgParam;

		[Space(4f)]
		public Collider[] ImpactColliders;

		[Space(2f)]
		public Collider[] CollidersDisable;

		[Space(2f)]
		public MonoBehaviour[] ScriptsDisable;

		[Space(2f)]
		public DamageType[] CollateralMalfunctions;

		[Space(8f)]
		public Transform PartParent;

		public Transform[] PartsChild;

		public Transform[] PartsTear;

		public Transform[] PartsShow;

		[Space(4f)]
		public Transform[] PartsHide;

		public int IdxLastHideAllChildren;

		[Space(4f)]
		public Transform[] PartsHideAndReparent;

		[Space(8f)]
		public Vector3 ExplosionPosLocal;

		public float ExplosionForce;

		public float ExplosionRadius;

		public float ImpartedVelocity;

		public float DragFactor;

		[Space(4f)]
		public float MassTotal;

		public float MassBigParts;

		public int NumBigParts;

		[Space(4f)]
		public string DoorsRemovedIndices;

		[Space(8f)]
		public string CrashSFXParams;

		private float maxProjectileDamageInv;

		private const float FlagNoProjectiles = 99f;

		public const int ScoreApplyDamage = 10;

		public bool IsAppliedAlready { get; private set; }

		public float ImpactMinSpeedSq => 0f;

		public float NormProjectileHealth => 0f;

		public void Init()
		{
		}

		public int Check(Collider ownCollider)
		{
			return 0;
		}

		public int Check(float impactSpeed, Vector3 impactVelo, Collider ownCollider, float unsafeScaling)
		{
			return 0;
		}

		public bool CanInflictProjectileDamage(Collider ownCollider = null)
		{
			return false;
		}

		public bool InflictProjectileDamage(float projectileDamage)
		{
			return false;
		}

		public bool InflictBlastDamage(Vector3 blastCenter, float blastRadiusSq, float blastRadiusSqInv, float blastMaxDamage, out float maxBlastFraction, out Vector3 dirBlastImpulse)
		{
			maxBlastFraction = default(float);
			dirBlastImpulse = default(Vector3);
			return false;
		}

		public bool InflictBlastDamage(Vector3 blastCenter, float blastRadiusSq, float blastRadiusSqInv, float blastMaxDamage, out float maxBlastFraction)
		{
			maxBlastFraction = default(float);
			return false;
		}

		private Collider BlastDamageCheckColliders(Vector3 blastCenter, float blastRadiusSq, float blastRadiusSqInv, out float maxBlastFraction)
		{
			maxBlastFraction = default(float);
			return null;
		}

		public void TearApart(Damageable damageable, Vector3 inertiaVelo, Vector3 impulseForce)
		{
		}

		private void AddPartMeshCollider(GameObject objPart, DamagedPart damagedPart, ArrayR<MeshCollider> partsColliders)
		{
		}

		public int[] GetDoorsRemovedIndices()
		{
			return null;
		}

		public void PlayCrashSfx(Transform ownTransform)
		{
		}

		public string EditorCheckPartsNulls()
		{
			return null;
		}
	}

	public float InitialHealth;

	public float DamageCanTake;

	[Space(4f)]
	public GameObject Model;

	public Transform ParentColliders;

	public Transform ParentHideWreckParts;

	[Space(4f)]
	public float ImpactSpeedAfterDestroyed;

	public Vector3 ColliderDimAfterDestroyed;

	public float ColliderYOffsetAfterDestroyed;

	[Space(4f)]
	public Useful.EventReceivers[] DamageEventReceivers;

	[Space(8f)]
	public WreckDetails[] WreckTypes;

	[Space(8f)]
	public Transform WreckPartCamTrack;

	[Space(4f)]
	public AudioClip ScrapeClip;

	[Range(0f, 1f)]
	public float VolumeScrape;

	public float PitchScrape;

	public float PitchScrapeMaxSpeed;

	public float MinDistVolumeScrape;

	public float MaxDistVolumeScrape;

	[HideInInspector]
	public int MissionObjectUniqueId;

	private Rigidbody ownRigid;

	private Vector3 prevVelo;

	private float timerEvaluateStayCollisions;

	public const float TimeEvaluateCollisions = 0.2f;

	private AudioSource scrapeSoundSource;

	private float timerRefreshScrapeSound;

	private const float TimeRefreshScrapeSound = 0.15f;

	public bool IsDestroyed => false;

	public bool IsFullyDestroyed { get; private set; }

	public Rigidbody OwnRigid => null;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void FixedUpdate()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
	}

	private void OnCollisionStay(Collision collision)
	{
	}

	private void EvaluateCollision(Collision collision, int stay0Enter1)
	{
	}

	public void EvaluateCollision(Collider ownCollider, Collider otherCollider, int stay0Enter1, Vector3 relativeVelo = default(Vector3), Rigidbody otherRigid = null)
	{
	}

	public void EvaluateProjectileDamage(Collider ownCollider, float projectileDamage, Vector3 projectileImpulse = default(Vector3))
	{
	}

	public void EvaluateBlastDamage(Vector3 blastCenter, float blastRadius, float blastMaxDamage, Vector3 impartedBlastImpulse)
	{
	}

	public float GetNormProjectileHealth(DamageType damageType)
	{
		return 0f;
	}

	public bool ApplyDamage(DamageType damageType, DamageMsgParam envMsgParam = DamageMsgParam.______, bool dependOnVelo = false)
	{
		return false;
	}

	public void ApplyDamage(DamageType damageType, DamageMsgParam envMsgParam, Vector3 impulseForce)
	{
	}

	public void ApplyDamage(DamageType damageType, DamageMsgParam envMsgParam, Vector3 inertiaVelo, Vector3 impulseForce)
	{
	}

	public void ApplyDamageCategory(DamageType damageCategory, DamageMsgParam envMsgParam = DamageMsgParam.______)
	{
	}

	private void ApplyDamage(WreckDetails wreckApply, DamageMsgParam envMsgParam, Vector3 inertiaVelo, Vector3 impulseForce)
	{
	}

	private void SetColliderReplacement()
	{
	}

	private void SetRemainingCollidersOnWreck()
	{
	}

	public float GetBellyLandingSpeed()
	{
		return 0f;
	}

	private DamageMsgParam GetMsgParamFromLayer(int layer)
	{
		return default(DamageMsgParam);
	}

	public void SendDamageEventMessage(DamageType dmgType, DamageMsgParam partMsgParam, DamageMsgParam envMsgParam, WreckDetails wreck = null)
	{
	}

	public static bool IsDamageTypeFullOrDead(DamageType dmgType)
	{
		return false;
	}

	public static bool ApplyBlastToGenericRigid(Rigidbody rigid, Vector3 blastPos, float blastRadius, float blastMaxForce)
	{
		return false;
	}
}
