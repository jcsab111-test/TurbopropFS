using UnityEngine;

public static class NGUIMath
{
	public static float Lerp(float from, float to, float factor)
	{
		return 0f;
	}

	public static int ClampIndex(int val, int max)
	{
		return 0;
	}

	public static int RepeatIndex(int val, int max)
	{
		return 0;
	}

	public static float WrapAngle(float angle)
	{
		return 0f;
	}

	public static float Wrap01(float val)
	{
		return 0f;
	}

	public static int HexToDecimal(char ch)
	{
		return 0;
	}

	public static char DecimalToHexChar(int num)
	{
		return '\0';
	}

	public static string DecimalToHex(int num)
	{
		return null;
	}

	public static int ColorToInt(Color c)
	{
		return 0;
	}

	public static Color IntToColor(int val)
	{
		return default(Color);
	}

	public static string IntToBinary(int val, int bits)
	{
		return null;
	}

	public static Color HexToColor(uint val)
	{
		return default(Color);
	}

	public static Rect ConvertToTexCoords(Rect rect, int width, int height)
	{
		return default(Rect);
	}

	public static Rect ConvertToPixels(Rect rect, int width, int height, bool round)
	{
		return default(Rect);
	}

	public static Rect MakePixelPerfect(Rect rect)
	{
		return default(Rect);
	}

	public static Rect MakePixelPerfect(Rect rect, int width, int height)
	{
		return default(Rect);
	}

	public static Vector3 ApplyHalfPixelOffset(Vector3 pos)
	{
		return default(Vector3);
	}

	public static Vector3 ApplyHalfPixelOffset(Vector3 pos, Vector3 scale)
	{
		return default(Vector3);
	}

	public static Vector2 ConstrainRect(Vector2 minRect, Vector2 maxRect, Vector2 minArea, Vector2 maxArea)
	{
		return default(Vector2);
	}

	public static Vector3[] CalculateWidgetCorners(UIWidget w)
	{
		return null;
	}

	public static Bounds CalculateAbsoluteWidgetBounds(Transform trans, bool includeInactive = false)
	{
		return default(Bounds);
	}

	public static Bounds CalculateRelativeWidgetBounds(Transform root, Transform child)
	{
		return default(Bounds);
	}

	public static Bounds CalculateRelativeInnerBounds(Transform root, UISprite sprite)
	{
		return default(Bounds);
	}

	public static Bounds CalculateRelativeWidgetBounds(Transform trans)
	{
		return default(Bounds);
	}

	public static Vector3 SpringDampen(ref Vector3 velocity, float strength, float deltaTime)
	{
		return default(Vector3);
	}

	public static Vector2 SpringDampen(ref Vector2 velocity, float strength, float deltaTime)
	{
		return default(Vector2);
	}

	public static float SpringLerp(float strength, float deltaTime)
	{
		return 0f;
	}

	public static float SpringLerp(float from, float to, float strength, float deltaTime)
	{
		return 0f;
	}

	public static Vector2 SpringLerp(Vector2 from, Vector2 to, float strength, float deltaTime)
	{
		return default(Vector2);
	}

	public static Vector3 SpringLerp(Vector3 from, Vector3 to, float strength, float deltaTime)
	{
		return default(Vector3);
	}

	public static Quaternion SpringLerp(Quaternion from, Quaternion to, float strength, float deltaTime)
	{
		return default(Quaternion);
	}

	public static float RotateTowards(float from, float to, float maxAngle)
	{
		return 0f;
	}

	private static float DistancePointToLineSegment(Vector2 point, Vector2 a, Vector2 b)
	{
		return 0f;
	}

	public static float DistanceToRectangle(Vector2[] screenPoints, Vector2 mousePos)
	{
		return 0f;
	}

	public static float DistanceToRectangle(Vector3[] worldPoints, Vector2 mousePos, Camera cam)
	{
		return 0f;
	}
}
