using UnityEngine;

[AddComponentMenu("NGUI/Examples/Slider Colors")]
[RequireComponent(typeof(UISlider))]
[ExecuteInEditMode]
public class UISliderColors : MonoBehaviour
{
	public UISprite sprite;

	public Color[] colors;

	private UISlider mSlider;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
