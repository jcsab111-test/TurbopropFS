using System.Collections.Generic;
using UnityEngine;

public class BaseTrafficItem : ExplicitInitBehaviour
{
	[Space(3f)]
	public int MissionObjectUniqueId;

	[Space(3f)]
	public float ApproxObjRadius;

	[HideInInspector]
	public float CoarseObjRadius;

	public LinkedListNode<BaseTrafficItem> NodeXSorted;

	public LinkedListNode<BaseTrafficItem> NodeZSorted;

	private int coarseX;

	private int coarseZ;

	public const float TimeAlwaysVisibleOnMap = float.MaxValue;

	public const float TimeVisibleOnMapStandard = 20f;

	public const float TimeVisibleOnMapLongest = 900000f;

	public const float TimeFlagDontChnageTimeVisible = 100000f;

	public int CoarseX => 0;

	public int CoarseZ => 0;

	public bool CanMove { get; protected set; }

	public Vector3 Position => default(Vector3);

	public Vector3 Forward => default(Vector3);

	public virtual bool IsImmaterial => false;

	public virtual PhysSystem PhysSys => null;

	public virtual PhysTypeSystem PhysTypeSys => default(PhysTypeSystem);

	public virtual bool IsMechanical => false;

	public virtual bool IsCrtControllable => false;

	public virtual bool IsBodyDestroyed => false;

	public virtual bool IsMostlyDestroyed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public virtual bool IsFullyDestroyed => false;

	public virtual float ForwardSpeed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public virtual float Velo
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public virtual GameObject Owner => null;

	public virtual bool IsMilitary => false;

	public virtual MarkersDisplay.Relation RelationType => default(MarkersDisplay.Relation);

	public virtual bool IsEnemy => false;

	public virtual float TimeVisibleOnMap => 0f;

	public virtual bool IsAlwaysVisibleOnMap => false;

	public virtual bool IsNowFullyVisibleOnMap => false;

	public virtual bool IsAllowedToChangeTimeVisibleOnMap => false;

	public TrafficManager TrafficMng => null;

	public void SetCanMove()
	{
	}

	public override void ExplicitInit()
	{
	}

	public void ExplicitDestroy()
	{
	}

	protected virtual void Start()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public virtual void Reset()
	{
	}

	public virtual void ComputePos()
	{
	}

	public virtual void FinalRefreshBeforeRender()
	{
	}

	public virtual void RefreshLOD()
	{
	}

	public virtual void HideLOD()
	{
	}
}
