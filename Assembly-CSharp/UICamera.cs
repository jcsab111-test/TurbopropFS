using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Camera")]
[RequireComponent(typeof(Camera))]
public class UICamera : MonoBehaviour
{
	public enum ClickNotification
	{
		None = 0,
		Always = 1,
		BasedOnDelta = 2
	}

	public class MouseOrTouch
	{
		public Vector2 pos;

		public Vector2 delta;

		public Vector2 totalDelta;

		public Camera pressedCam;

		public GameObject current;

		public GameObject pressed;

		public GameObject dragged;

		public float clickTime;

		public ClickNotification clickNotification;

		public bool touchBegan;

		public bool pressStarted;

		public bool dragStarted;

		public bool dragZeroDelta;
	}

	private class Highlighted
	{
		public GameObject go;

		public int counter;
	}

	public delegate void OnCustomInput();

	public bool debug;

	public bool useMouse;

	public bool useTouch;

	public bool allowMultiTouch;

	public bool useKeyboard;

	public bool useController;

	public bool stickyPress;

	public LayerMask eventReceiverMask;

	public bool clipRaycasts;

	public float tooltipDelay;

	public bool stickyTooltip;

	public float mouseDragThreshold;

	public float mouseClickThreshold;

	public float touchDragThreshold;

	public float touchClickThreshold;

	public float rangeDistance;

	public string scrollAxisName;

	public string verticalAxisName;

	public string horizontalAxisName;

	public KeyCode submitKey0;

	public KeyCode submitKey1;

	public KeyCode cancelKey0;

	public KeyCode cancelKey1;

	public static OnCustomInput onCustomInput;

	public static bool showTooltips;

	public static Vector2 lastTouchPosition;

	public static RaycastHit lastHit;

	public static UICamera current;

	public static Camera currentCamera;

	public static int currentTouchID;

	public static MouseOrTouch currentTouch;

	public static bool inputHasFocus;

	public static GameObject genericEventHandler;

	public static GameObject fallThrough;

	private static List<UICamera> mList;

	private static List<Highlighted> mHighlighted;

	private static GameObject mSel;

	private static MouseOrTouch[] mMouse;

	private static GameObject mHover;

	private static MouseOrTouch mController;

	private static float mNextEvent;

	private static Dictionary<int, MouseOrTouch> mTouches;

	private GameObject mTooltip;

	private Camera mCam;

	private LayerMask mLayerMask;

	private float mTooltipTime;

	private bool mIsEditor;

	public static bool isDragging;

	public static GameObject hoveredObject;

	private static RaycastHit mEmpty;

	private bool handlesEvents => false;

	public Camera cachedCamera => null;

	public static GameObject selectedObject
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static int touchCount => 0;

	public static int dragCount => 0;

	public static Camera mainCamera => null;

	public static UICamera eventHandler => null;

	private void OnApplicationQuit()
	{
	}

	private static int CompareFunc(UICamera a, UICamera b)
	{
		return 0;
	}

	public static bool Raycast(Vector3 inPos, out RaycastHit hit)
	{
		hit = default(RaycastHit);
		return false;
	}

	private static bool IsVisible(ref RaycastHit hit)
	{
		return false;
	}

	public static UICamera FindCameraForLayer(int layer)
	{
		return null;
	}

	private static int GetDirection(KeyCode up, KeyCode down)
	{
		return 0;
	}

	private static int GetDirection(KeyCode up0, KeyCode up1, KeyCode down0, KeyCode down1)
	{
		return 0;
	}

	private static int GetDirection(string axis)
	{
		return 0;
	}

	public static bool IsHighlighted(GameObject go)
	{
		return false;
	}

	private static void Highlight(GameObject go, bool highlighted)
	{
	}

	public static void Notify(GameObject go, string funcName, object obj)
	{
	}

	public static MouseOrTouch GetTouch(int id, bool canCreate = true)
	{
		return null;
	}

	public static void RemoveTouch(int id)
	{
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnEnable()
	{
	}

	private void FixedUpdate()
	{
	}

	private void Update()
	{
	}

	public void ProcessMouse()
	{
	}

	public void ProcessTouches()
	{
	}

	public void ProcessOthers()
	{
	}

	public void ProcessTouch(bool pressed, bool unpressed)
	{
	}

	public void ShowTooltip(bool val)
	{
	}
}
