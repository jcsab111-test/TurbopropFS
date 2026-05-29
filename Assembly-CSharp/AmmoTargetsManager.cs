using UnityEngine;

public class AmmoTargetsManager : MonoBehaviour
{
	public sealed class Projectile
	{
		public int AmmoTypeIdx;

		public Vector3 Pos;

		public Vector3 Dir;

		public Vector3 Fwd;

		public Vector3 Up;

		public Vector3 Right;

		public float Speed;

		public float DistLeft;

		private float DamageRadius;

		public int IdxTgtAssoc;

		private float checkTimer;

		private float distTraveled;

		private bool atMaxRange;

		private const float RangeIntersections = 40f;

		public Projectile(int ammoTypeIdx, Vector3 pos, Vector3 dir, Vector3 fwd, float speed, float range, float maxRange, float dispersion, float damageRadius)
		{
		}

		public int FindPossibleTargets(ArrayR<Target> targets, ArrayR<int> results)
		{
			return 0;
		}

		public RaycastHit? Update(float dt, ArrayR<Target> targets, ArrayR<int> tgtAssoc, int layerMask)
		{
			return null;
		}
	}

	public sealed class BlastEffect
	{
		public AmmoData AmmoData;

		public Vector3 Pos;

		public float Timer;

		public BlastEffect(AmmoData ammoData, Vector3 pos)
		{
		}

		public bool Update(float dt)
		{
			return false;
		}
	}

	public bool ActiveInGame;

	[Space(5f)]
	public AmmoData[] AmmoTypes;

	[Space(5f)]
	public LayerMask StationaryLayers;

	public LayerMask MovableLayers;

	[Space(5f)]
	public MeshFilter RoundsMeshFilter;

	private ArrayR<Target> targets;

	private int idxFirstEmptyTarget;

	private ArrayR<Projectile> projectiles;

	private int idxFirstEmptyProjectile;

	private int numActiveProjectiles;

	private ArrayR<BlastEffect> blasts;

	private int layersMask;

	private ArrayR<int> projTgtAssoc;

	private int idxFirstEmptyProjTgtAssoc;

	private ArrayR<int> tempArray;

	private Mesh mesh;

	private bool dirtyMesh;

	private ArrayR<Vector3> tempVerts;

	private ArrayR<Vector2> tempUVs;

	private ArrayR<int> tempIndices;

	private static readonly Bounds StandardBounds;

	public int HitLayersMask => 0;

	private void Awake()
	{
	}

	public void Clear()
	{
	}

	private void LateUpdate()
	{
	}

	public AmmoData GetAmmoData(RoundType roundType)
	{
		return null;
	}

	public int FireProjectile(RoundType roundType, Vector3 pos, Vector3 fwd, Vector3 velo, float maxRange, float dispersion)
	{
		return 0;
	}

	public void RemProjectile(int idxProjectile)
	{
	}

	private void FindAndApplyDamageOnTarget(Projectile projectile, RaycastHit hitInfo)
	{
	}

	private void ApplyDamageOnTarget(Projectile projectile, Target target, Vector3 hitPoint, Collider directHitCollider)
	{
	}

	public int AddTarget(GameObject objTarget, float maxSpeedKmh)
	{
		return 0;
	}

	public void RemTarget(GameObject objTarget)
	{
	}

	public void RemTarget(int idxTarget)
	{
	}

	private void OnWorldRepositioned(Vector3 deltaVector)
	{
	}

	private void UpdateMesh(float dt)
	{
	}
}
