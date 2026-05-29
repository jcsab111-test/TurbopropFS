using UnityEngine;

public abstract class ExplicitInitBehaviour : MonoBehaviour
{
	public int InitializationOrder;

	protected bool initialized;

	public abstract void ExplicitInit();

	public static int ComparisonFunc(ExplicitInitBehaviour left, ExplicitInitBehaviour right)
	{
		return 0;
	}
}
