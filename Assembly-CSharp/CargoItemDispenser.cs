using UnityEngine;

public abstract class CargoItemDispenser : CargoItem
{
	[Space(5f)]
	public float MinHeightDrop;

	public float MaxHeightDrop;

	[Space(5f)]
	public float DistFromCargoBayRamp;

	public override bool NeedsSpecialLocInCargoBay => false;

	public bool UsableInCargoBay { get; protected set; }

	public abstract int NumSubItemsAvailable { get; }

	public abstract bool ReadyToDropSubItem { get; }

	public abstract CargoBay.AirdropConfig AirdropConfig { get; }

	public bool AirdropConfigChanged { get; protected set; }

	public abstract bool DropOneSubItem(bool showWarning);

	public override float GetSpecialLocInCargoBay(CargoBay cargoBay, out float rotation)
	{
		rotation = default(float);
		return 0f;
	}
}
