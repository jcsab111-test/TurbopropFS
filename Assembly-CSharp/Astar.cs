using System.Collections.Generic;
using UnityEngine;

public static class Astar
{
	private sealed class NodeAstar
	{
		public ItemAstar Item;

		public int Idx;

		public int IdxParent;

		public int PosInOpen;

		public float F;

		public float G;

		public float H;

		public const int NotProcessed = 0;

		public const int InClose = -1;

		public NodeAstar(int idx)
		{
		}

		public void Reset(ItemAstar item)
		{
		}

		public void SetParams(int idxParent, float f, float g, float h)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}

	public interface ItemAstar
	{
		void SetAstarIndex(int index);

		int GetAstarIndex();

		Vector3 GetAstarPos();

		ItemAstar GetAstarChild(ref int i);

		float GetAstarCost(ItemAstar otherItem, bool isOtherItemParent);

		float GetAstarCostToFirstChild(ItemAstar childItem);
	}

	private static NodeAstar[] nodesAstar;

	private static NodeAstar[] openListAstar;

	private static ItemAstar srcItemAstar;

	private static ItemAstar destItemAstar;

	private static int numNodesInOpenAstar;

	public static void Step1InitArrays(int totalNumNodes)
	{
	}

	public static void Step2FillNodes(ItemAstar item)
	{
	}

	public static LinkedList<ItemAstar> Step3Search(int totalNumNodes, ItemAstar src, ItemAstar dest)
	{
		return null;
	}

	private static void AddChildrenToOpen(NodeAstar bestNode)
	{
	}

	private static void AddToOpen(int itemIdx, int parentItemIdx)
	{
	}

	private static NodeAstar RetrieveBestFromOpen()
	{
		return null;
	}

	private static void ImproveInOpen(NodeAstar node)
	{
	}

	private static void WorsenInOpen(NodeAstar node)
	{
	}
}
