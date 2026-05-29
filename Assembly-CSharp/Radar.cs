using UnityEngine;

public class Radar : MonoBehaviour
{
	public Transform ObjTrans;

	public float AngularSpeed;

	public bool IsBroken { get; protected set; }

	public bool CanDetect => false;

	protected virtual void Start()
	{
	}

	protected virtual void Update()
	{
	}
}
