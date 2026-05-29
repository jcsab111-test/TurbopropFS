using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Center On Child")]
public class UICenterOnChild : MonoBehaviour
{
	public float springStrength;

	public SpringPanel.OnFinished onFinished;

	private UIDraggablePanel mDrag;

	private GameObject mCenteredObject;

	public GameObject centeredObject => null;

	private void OnEnable()
	{
	}

	private void OnDragFinished()
	{
	}

	public void Recenter()
	{
	}
}
