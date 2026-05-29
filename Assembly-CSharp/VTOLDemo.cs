using UnityEngine;

public class VTOLDemo : MonoBehaviour
{
	[Space(5f)]
	public Transform[] WingAxles;

	public float WingsLimitAngle;

	public float WingsAngSpeed;

	public AudioClip WingsAudioClip;

	public float WingsAudioVolume;

	public float WingsAudioPitch;

	[Space(5f)]
	public Transform[] BladesPositive;

	public Transform[] BladesNegative;

	public float BladesMaxExtension;

	public float BladesExtSpeed;

	public float BladesAngMin;

	public float BladesAngMax;

	public float BladesAngSpeed;

	[Space(5f)]
	public string ProxyCollidersName;

	private float crtWingsAng;

	private float crtWingsAngTarget;

	private float wingsLimitAngleInv;

	private AudioSource wingsAudioSrc;

	private float crtBladesExt;

	private float crtBladesExtTarget;

	private float bladesMaxExtensionInv;

	private float crtBladesAng;

	private float crtBladesAngTarget;

	private ProxyColliders proxyColliders;

	public float CrtWingsAngRelative
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float CrtBladesExtRelative
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float CrtBladesAngRelative
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void PlayWingsAudio()
	{
	}

	private void StopWingsAudio()
	{
	}
}
