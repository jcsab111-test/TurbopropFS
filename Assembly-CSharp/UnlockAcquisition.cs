using System;
using UnityEngine;

[Serializable]
public sealed class UnlockAcquisition
{
	public string Description;

	public string UniqueId;

	public int Cost;

	public string DependOnId;

	[HideInInspector]
	public LockState LockStatus;
}
