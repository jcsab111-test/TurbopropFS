using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngineInternal;

namespace UnityEngine
{
	[NativeHeader("Modules/IMGUI/GUI.bindings.h")]
	[NativeHeader("Modules/IMGUI/GUISkin.bindings.h")]
	public class GUI
	{
		public delegate void WindowFunction(int id);

		private static int s_HotTextField;

		private static readonly int s_BoxHash;

		private static readonly int s_ButonHash;

		private static readonly int s_RepeatButtonHash;

		private static readonly int s_ToggleHash;

		private static readonly int s_ButtonGridHash;

		private static readonly int s_SliderHash;

		private static readonly int s_BeginGroupHash;

		private static readonly int s_ScrollviewHash;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static DateTime _003CnextScrollStepTime_003Ek__BackingField;

		private static GUISkin s_Skin;

		internal static Rect s_ToolTipRect;

		public static Color color => default(Color);

		public static bool changed
		{
			set
			{
			}
		}

		internal static Material blendMaterial
		{
			[FreeFunction("GetGUIBlendMaterial")]
			get
			{
				return null;
			}
		}

		internal static Material blitMaterial
		{
			[FreeFunction("GetGUIBlitMaterial")]
			get
			{
				return null;
			}
		}

		internal static Material roundedRectMaterial
		{
			[FreeFunction("GetGUIRoundedRectMaterial")]
			get
			{
				return null;
			}
		}

		internal static Material roundedRectWithColorPerBorderMaterial
		{
			[FreeFunction("GetGUIRoundedRectWithColorPerBorderMaterial")]
			get
			{
				return null;
			}
		}

		internal static DateTime nextScrollStepTime
		{
			[CompilerGenerated]
			set
			{
				_003CnextScrollStepTime_003Ek__BackingField = value;
			}
		}

		public static GUISkin skin
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal static GenericStack scrollViewStates { get; }

		internal static void GrabMouseControl(int id)
		{
		}

		internal static bool HasMouseControl(int id)
		{
			return false;
		}

		internal static void ReleaseMouseControl()
		{
		}

		static GUI()
		{
		}

		internal static void DoSetSkin(GUISkin newSkin)
		{
		}

		public static void Label(Rect position, GUIContent content, GUIStyle style)
		{
		}

		public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode)
		{
		}

		public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend)
		{
		}

		public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect)
		{
		}

		public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, float borderWidth, float borderRadius)
		{
		}

		public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, float borderRadius)
		{
		}

		public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, Vector4 borderRadiuses)
		{
		}

		internal static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, Vector4 borderRadiuses, bool drawSmoothCorners)
		{
		}

		internal static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color leftColor, Color topColor, Color rightColor, Color bottomColor, Vector4 borderWidths, Vector4 borderRadiuses, bool drawSmoothCorners)
		{
		}

		internal static bool CalculateScaledTextureRects(Rect position, ScaleMode scaleMode, float imageAspect, ref Rect outScreenRect, ref Rect outSourceRect)
		{
			return false;
		}

		public static void Box(Rect position, string text, GUIStyle style)
		{
		}

		public static void Box(Rect position, GUIContent content, GUIStyle style)
		{
		}

		public static bool Button(Rect position, Texture image)
		{
			return false;
		}

		public static bool Button(Rect position, GUIContent content, GUIStyle style)
		{
			return false;
		}

		internal static bool Button(Rect position, int id, GUIContent content, GUIStyle style)
		{
			return false;
		}

		internal static bool DoControl(Rect position, int id, bool on, bool hover, GUIContent content, GUIStyle style)
		{
			return false;
		}

		private static void DoLabel(Rect position, GUIContent content, GUIStyle style)
		{
		}

		internal static bool DoButton(Rect position, int id, GUIContent content, GUIStyle style)
		{
			return false;
		}

		[RequiredByNativeCode]
		internal static void CallWindowDelegate(WindowFunction func, int id, int instanceID, GUISkin _skin, int forceRect, float width, float height, GUIStyle style)
		{
		}

		[SpecialName]
		private static void get_color_Injected(out Color ret)
		{
			ret = default(Color);
		}
	}
}
