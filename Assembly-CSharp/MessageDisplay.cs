using UnityEngine;

public class MessageDisplay : MonoBehaviour
{
	[Space(5f)]
	public GameObject Container;

	public UILabel Title;

	public UILabel Msg;

	public UISprite Back;

	public UISprite Frame;

	public UISprite Shadow;

	public float TimeDisplayMessage;

	public float TimeFadeOutMessage;

	private float defaultBackAlpha;

	private float messageTimer;

	private const float PersistentMessageTime = 10000f;

	public void OneTimeInit()
	{
	}

	public void Clear()
	{
	}

	public void ShowMessage(string title, string msg, float time = 0f)
	{
	}

	public void HideMessage(bool fadeOut = false)
	{
	}

	private void Update()
	{
	}
}
