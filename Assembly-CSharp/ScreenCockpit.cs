using System.Text;
using UnityEngine;

public class ScreenCockpit : MonoBehaviour
{
	protected PhysSystem physSystem;

	protected int initialized;

	protected static StringBuilder sb;

	public virtual void ExplicitInit(PhysSystem physSystem)
	{
	}

	protected virtual void ExecuteOnEnable()
	{
	}

	private void OnEnable()
	{
	}

	private void PostponedEnableAfterInit()
	{
	}

	protected virtual void ExecuteOnDisable()
	{
	}

	private void OnDisable()
	{
	}

	public static ScreenCockpit CreateScreen(string screenPrefabName, Transform pivot, PhysSystem physSystem)
	{
		return null;
	}
}
