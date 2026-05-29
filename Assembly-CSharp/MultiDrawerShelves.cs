using System;
using UnityEngine;

public class MultiDrawerShelves : MonoBehaviour
{
	public enum ShelfType
	{
		Cargo = 1,
		Devices = 2,
		Modes = 3,
		Hook = 4,
		Jato = 5,
		Decoys = 6,
		Skyhook = 7,
		ForwardGuns = 10,
		Remote = 20
	}

	[Serializable]
	public sealed class ShelfData
	{
		public ShelfType TypeShelf;

		public DrawerShelf Drawer;

		public Transform ContainerBack;

		public Transform ContainerFrame;

		[Space(5f)]
		public ButtonGeneric[] FixedBttns;

		[Space(5f)]
		public int DepthBttnsBack;

		public Transform Trans => null;

		public Transform BttnsContainer => null;

		public bool IsExtended => false;

		public bool IsRetracted => false;

		public bool IsActive => false;

		public void SetActive(bool active)
		{
		}

		public void SetAsChildOf(Transform parent)
		{
		}

		public void SetAsChildOf(ShelfData shelf)
		{
		}
	}

	[Space(5f)]
	public ShelfData[] Shelves;

	[Space(5f)]
	public ButtonGeneric[] GenericBttns;

	[Space(5f)]
	public float SignDeployDirection;

	public float DrawerBttnHalfDim;

	public float ContainerBackBorder;

	public float ContainerFrameBorder;

	public float GenericBttnHalfDim;

	[Space(5f)]
	public Transform BackShadow;

	public float BackShadowBorder;

	private void LateUpdate()
	{
	}

	public ShelfData FindDrawerShelf(ShelfType shelfType)
	{
		return null;
	}

	public void Step1ActivateShelves(ArrayR<ShelfType> shelvesTypes)
	{
	}

	public void Step2PopulateShelf(ShelfType shelfType, GameObject eventReceiver, ArrayR<ButtonGeneric> buttons)
	{
	}

	public void DeactivateAllShelves()
	{
	}

	public void OnExtendRetractShelf(GameObject sender)
	{
	}
}
