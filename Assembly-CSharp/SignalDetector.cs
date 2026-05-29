using UnityEngine;

public class SignalDetector : MonoBehaviour
{
	public enum State
	{
		NA = 0,
		OFF = 1,
		ON = 2
	}

	public State Status { get; set; }
}
