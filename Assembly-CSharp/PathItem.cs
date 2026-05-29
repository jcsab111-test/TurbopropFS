using UnityEngine;

public abstract class PathItem : MonoBehaviour
{
	[HideInInspector]
	public int OperationMarker;

	public static PathItem CrtSelectedInEditMode;

	public static bool DrawGizmosAlways;

	public abstract Path PathParent { get; }

	public abstract int PathItemId { get; }

	public Vector3 Position => default(Vector3);

	public Vector3 LocalPosition => default(Vector3);

	public Vector3 Forward => default(Vector3);

	protected abstract Color SelectedGizmoColor { get; }

	protected abstract Color NormalGizmoColor { get; }

	protected bool CanDrawGizmo()
	{
		return false;
	}

	public Color GetCurrentGizmoColor()
	{
		return default(Color);
	}

	public virtual bool CanLinkTo(PathItem other)
	{
		return false;
	}
}
