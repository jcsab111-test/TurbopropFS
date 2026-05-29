using System;
using UnityEngine;

public class ProxyColliders : MonoBehaviour
{
	public enum TypeProxyLink
	{
		LocalRotation = 0,
		WorldRotation = 1,
		LocalPosition = 2,
		WorldPosition = 3,
		LocalRotPos = 4,
		WorldRotPos = 5,
		DisableOnly = 6
	}

	[Serializable]
	public sealed class ProxyLink
	{
		public string NameLinked;

		public Transform CollTrans;

		public TypeProxyLink TypeLink;

		[HideInInspector]
		public Transform LinkedTrans;

		public void Init(Transform source)
		{
		}

		public void Refresh()
		{
		}

		public void Enable()
		{
		}

		public void Disable(bool whenLinkedIsWrecked = false)
		{
		}
	}

	public enum ExtraPivotType
	{
		CargoBay = 0,
		CargoRampBumper = 1,
		SkyHookIntersector = 10,
		SkyHookGuardL = 11,
		SkyHookGuardR = 12
	}

	[Serializable]
	public sealed class ExtraPivot
	{
		public ExtraPivotType PivotType;

		public Transform Pivot;
	}

	public string NameMainLinkedTrans;

	[HideInInspector]
	public Transform MainLinkedTrans;

	[Space(5f)]
	public ProxyLink[] ProxyLinks;

	[Space(5f)]
	public ExtraPivot[] ExtraPivots;

	[Space(5f)]
	public BoxCollider[] Occluders;

	private Vector3 latestOffset;

	public static readonly string FuncNameOnOutOfProxyParent;

	public Rigidbody OwnRigid { get; private set; }

	public Rigidbody LinkedRigid { get; private set; }

	public CargoBay LinkedCargoBay => null;

	public Vector3 LinkedVelocity => default(Vector3);

	public bool IsDisabledByDamage { get; private set; }

	private bool IsParentedToAnotherProxy => false;

	public void Init(Transform source, string name)
	{
	}

	private void OnDestroy()
	{
	}

	public void ParentUnparentToAnotherProxy(ProxyColliders otherProxy)
	{
	}

	public void Refresh(float dt)
	{
	}

	private void OnWorldRepositioned(Vector3 deltaVector)
	{
	}

	public ProxyLink FindProxyLink(Transform linkedTrans, bool disable = false, bool enable = false)
	{
		return null;
	}

	public Transform FindExtraPivot(ExtraPivotType pivotType)
	{
		return null;
	}

	public void DisableWreckedComponents()
	{
	}

	public void DisableWhenDamaged()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}
}
