using UnityEngine;

public sealed class PhysAttachement
{
	public PhysSystem PhysAttached;

	public PhysSystem PhysAttachedTo;

	public ProxyColliders.ProxyLink ProxyLinkAttachedTo;

	public int CurrentPhase;

	public Vector3 PosAttached { private get; set; }

	public PhysAttachement(PhysSystem physAttached, PhysSystem physAttachedTo, ProxyColliders.ProxyLink linkAttachedTo, float horizontalOffset, float verticalOffset)
	{
	}

	public Vector3 GetDesiredPosWS()
	{
		return default(Vector3);
	}

	public Transform GetLinkTransform()
	{
		return null;
	}
}
