using UnityEngine;

public class ItemPlanStep : MonoBehaviour
{
	public Transform Frame;

	public UILabel Label;

	public BoxCollider Box;

	private const float AddedHeight = 20f;

	private const float ZOffset = -1f;

	private const float ColliderBorder = 10f;

	public float Init(Transform parent, Mission.PlanSteps step, float yPos)
	{
		return 0f;
	}
}
