using UnityEngine;

public abstract class Checkpoint : MonoBehaviour
{
	public enum State
	{
		Inactive = 0,
		Active = 1,
		Disabled = 2
	}

	public enum Collected
	{
		TBD = 0,
		Yes = 1,
		No = 2
	}

	public enum CheckType
	{
		Normal = 0,
		Landing = 100,
		Trigger = 110,
		Damage = 111,
		Free = 112,
		Flag = 150
	}

	public int Id;

	public CheckType TypeCheckpoint;

	public bool Visible;

	public bool MultiDirectional;

	[Space(5f)]
	public Checkpoint Previous;

	protected Vector3 extents;

	protected float maxExtent;

	protected float maxExtentSq;

	public static readonly string MarkerObjName;

	public Vector3 Position => default(Vector3);

	public State CrtState { get; protected set; }

	public virtual Collected IsCollected { get; set; }

	public bool IsVisibleNow { get; protected set; }

	public abstract float Scale { get; }

	public virtual Transform FocalTrans => null;

	public virtual bool IsSilent => false;

	public float MaxExtent => 0f;

	protected virtual void Start()
	{
	}

	protected abstract void CalculateExtents();

	public void SetMarkerObject(GameObject prefab)
	{
	}

	protected abstract void Update();

	public abstract bool IsUsableBy(PhysTypeSystem physSystemType);

	public virtual Collected CheckCollected(PhysSystem[] physSystems, int layerMask = 0)
	{
		return default(Collected);
	}

	public virtual void SetCollectedData(PhysSystem physSystem)
	{
	}

	public abstract void SetNextState(bool reset = false);

	public abstract void ChangeVisibility(bool trySetVisible);

	public virtual float GetMessageText(bool after, out string title, out string msg)
	{
		title = null;
		msg = null;
		return 0f;
	}

	public bool DirectionIntersectApprox(Vector3 origin, Vector3 vectorNormal, ref float minDist)
	{
		return false;
	}
}
