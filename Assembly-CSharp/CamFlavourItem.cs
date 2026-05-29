using UnityEngine;

public class CamFlavourItem : MonoBehaviour
{
	public CamPivot.Flavour Flavour;

	[Space(5f)]
	public UILabel FlavourLabel;

	public UISprite UpBttnArrow;

	public UISprite DownBttnArrow;

	private float anim;

	private const float AnimSpeed = 1f;

	public void SetFlavour(UIManager manager, CamPivot.Flavour flavour, bool disabled, bool movedNow)
	{
	}

	private void Update()
	{
	}

	private void SetNewColor(Color color)
	{
	}
}
