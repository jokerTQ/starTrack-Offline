using UnityEngine;

namespace Game.Common.Curve
{
	public static class SimpleEaseCurve
	{
		public enum EaseType
		{
			EaseInBack,
			EaseOutBack,
			EaseInOutBack,
			EaseInBounce,
			EaseOutBounce,
			EaseInOutBounce,
			EaseInCirc,
			EaseOutCirc,
			EaseInOutCirc,
			EaseInCubic,
			EaseOutCubic,
			EaseInOutCubic,
			EaseInElastic,
			EaseOutElastic,
			EaseInOutElastic,
			EaseInExpo,
			EaseOutExpo,
			EaseInOutExpo,
			EaseInQuad,
			EaseOutQuad,
			EaseInOutQuad,
			EaseInQuart,
			EaseOutQuart,
			EaseInOutQuart,
			EaseInQuint,
			EaseOutQuint,
			EaseInOutQuint,
			EaseInSine,
			EaseOutSine,
			EaseInOutSine,
			EaseInStep,
			EaseOutStep,
			EaseInOutStep,
			Linear
		}

		public static AnimationCurve EaseInBack
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 4.71f, 4.71f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseOutBack
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 4.71f, 4.71f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInOutBack
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.5f, 5.61f, 5.61f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInBounce
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0.715f, 0.715f));
				animationCurve.AddKey(new Keyframe(0.091f, 0f, -0.677f, 1.365f));
				animationCurve.AddKey(new Keyframe(0.272f, 0f, -1.453f, 2.716f));
				animationCurve.AddKey(new Keyframe(0.636f, 0f, -2.775f, 5.517f));
				animationCurve.AddKey(new Keyframe(1f, 1f, -0.0023f, -0.0023f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseOutBounce
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, -0.042f, -0.042f));
				animationCurve.AddKey(new Keyframe(0.364f, 1f, 5.414f, -2.758f));
				animationCurve.AddKey(new Keyframe(0.727f, 1f, 2.773f, -1.295f));
				animationCurve.AddKey(new Keyframe(0.909f, 1f, 1.435f, -0.675f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0.735f, 0.735f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInOutBounce
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0.682f, 0.682f));
				animationCurve.AddKey(new Keyframe(0.046f, 0f, -0.732f, 1.316f));
				animationCurve.AddKey(new Keyframe(0.136f, 0f, -1.568f, 2.608f));
				animationCurve.AddKey(new Keyframe(0.317f, 0f, -2.908f, 5.346f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.5f, -0.061f, 0.007f));
				animationCurve.AddKey(new Keyframe(0.682f, 1f, 5.463f, -2.861f));
				animationCurve.AddKey(new Keyframe(0.864f, 1f, 2.633f, -1.258f));
				animationCurve.AddKey(new Keyframe(0.955f, 1f, 1.488f, -0.634f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0.804f, 0.804f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInCirc
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0.04f, 0.04f));
				animationCurve.AddKey(new Keyframe(0.6f, 0.2f, 0.76f, 0.76f));
				animationCurve.AddKey(new Keyframe(0.9f, 0.562f, 1.92f, 1.92f));
				animationCurve.AddKey(new Keyframe(0.975f, 0.78f, 4.2f, 4.2f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 17.3f, 17.3f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseOutCirc
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 17.3f, 17.3f));
				animationCurve.AddKey(new Keyframe(0.025f, 0.22f, 4.2f, 4.2f));
				animationCurve.AddKey(new Keyframe(0.1f, 0.438f, 1.92f, 1.92f));
				animationCurve.AddKey(new Keyframe(0.4f, 0.8f, 0.76f, 0.76f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0.04f, 0.04f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInOutCirc
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.3f, 0.098f, 0.75f, 0.75f));
				animationCurve.AddKey(new Keyframe(0.45f, 0.281f, 1.96f, 1.96f));
				animationCurve.AddKey(new Keyframe(0.4875f, 0.392f, 4.4f, 4.4f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.5f, 8.14f, 8.14f));
				animationCurve.AddKey(new Keyframe(0.5125f, 0.607f, 4.3f, 4.3f));
				animationCurve.AddKey(new Keyframe(0.55f, 0.717f, 1.94f, 1.94f));
				animationCurve.AddKey(new Keyframe(0.7f, 0.899f, 0.74f, 0.74f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInCubic
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 3f, 3f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseOutCubic
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 3f, 3f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInOutCubic
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.5f, 3f, 3f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInElastic
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.15f, 0f, -0.04f, -0.04f));
				animationCurve.AddKey(new Keyframe(0.3f, -0.005f, 0.04f, 0.04f));
				animationCurve.AddKey(new Keyframe(0.42f, 0.02f, -0.07f, -0.07f));
				animationCurve.AddKey(new Keyframe(0.58f, -0.04f, 0.15f, 0.15f));
				animationCurve.AddKey(new Keyframe(0.72f, 0.13f, 0.2f, 0.2f));
				animationCurve.AddKey(new Keyframe(0.8f, -0.13f, -5.33f, -5.33f));
				animationCurve.AddKey(new Keyframe(0.868f, -0.375f, 0.14f, 0.14f));
				animationCurve.AddKey(new Keyframe(0.92f, -0.05f, 11.32f, 11.32f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 7.5f, 7.5f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseOutElastic
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 6.56f, 6.56f));
				animationCurve.AddKey(new Keyframe(0.079f, 1.06f, 11.22f, 11.22f));
				animationCurve.AddKey(new Keyframe(0.134f, 1.38f, 0.03f, 0.03f));
				animationCurve.AddKey(new Keyframe(0.204f, 1.1f, -5.24f, -5.24f));
				animationCurve.AddKey(new Keyframe(0.289f, 0.87f, 0.65f, 0.65f));
				animationCurve.AddKey(new Keyframe(0.424f, 1.05f, 0.13f, 0.13f));
				animationCurve.AddKey(new Keyframe(0.589f, 0.98f, 0.12f, 0.12f));
				animationCurve.AddKey(new Keyframe(0.696f, 1f, 0.07f, 0.07f));
				animationCurve.AddKey(new Keyframe(0.898f, 1f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInOutElastic
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.093f, 0f, -0.05f, -0.05f));
				animationCurve.AddKey(new Keyframe(0.149f, 0f, 0.06f, 0.06f));
				animationCurve.AddKey(new Keyframe(0.21f, 0.01f, -0.04f, -0.04f));
				animationCurve.AddKey(new Keyframe(0.295f, -0.02f, 0.31f, 0.31f));
				animationCurve.AddKey(new Keyframe(0.356f, 0.07f, 0.11f, 0.11f));
				animationCurve.AddKey(new Keyframe(0.4f, -0.06f, -5.12f, -5.12f));
				animationCurve.AddKey(new Keyframe(0.435f, -0.19f, 0.18f, 0.18f));
				animationCurve.AddKey(new Keyframe(0.463f, 0.02f, 12.44f, 12.44f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.5f, 8.33f, 8.33f));
				animationCurve.AddKey(new Keyframe(0.54f, 1.03f, 12.05f, 12.05f));
				animationCurve.AddKey(new Keyframe(0.568f, 1.18f, 0.31f, 0.31f));
				animationCurve.AddKey(new Keyframe(0.604f, 1.04f, -5.03f, -5.03f));
				animationCurve.AddKey(new Keyframe(0.645f, 0.93f, 0.36f, 0.36f));
				animationCurve.AddKey(new Keyframe(0.705f, 1.02f, 0.39f, 0.39f));
				animationCurve.AddKey(new Keyframe(0.786f, 0.99f, -0.04f, -0.04f));
				animationCurve.AddKey(new Keyframe(0.848f, 1f, 0.04f, 0.04f));
				animationCurve.AddKey(new Keyframe(0.9f, 1f, -0.01f, -0.01f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInExpo
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0.031f, 0.031f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.031f, 0.214f, 0.214f));
				animationCurve.AddKey(new Keyframe(0.8f, 0.249f, 1.682f, 1.682f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 6.8f, 6.8f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseOutExpo
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 6.8f, 6.8f));
				animationCurve.AddKey(new Keyframe(0.2f, 0.751f, 1.682f, 1.682f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.969f, 0.214f, 0.214f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0.031f, 0.031f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInOutExpo
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.25f, 0.015f, 0.181f, 0.181f));
				animationCurve.AddKey(new Keyframe(0.4f, 0.125f, 1.58f, 1.58f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.5f, 6.8f, 6.8f));
				animationCurve.AddKey(new Keyframe(0.6f, 0.873f, 1.682f, 1.682f));
				animationCurve.AddKey(new Keyframe(0.75f, 0.982f, 0.21f, 0.21f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInQuad
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 2f, 2f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseOutQuad
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 2f, 2f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInOutQuad
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.5f, 2f, 2f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInQuart
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.064f, 0.5f, 0.5f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 4f, 4f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseOutQuart
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 4f, 4f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.936f, 0.5f, 0.5f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInOutQuart
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.25f, 0.032f, 0.5f, 0.5f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.5f, 4f, 4f));
				animationCurve.AddKey(new Keyframe(0.75f, 0.968f, 0.5f, 0.5f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInQuint
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.2f, 0f, 0.033f, 0.033f));
				animationCurve.AddKey(new Keyframe(0.6f, 0.077f, 0.65f, 0.65f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 5f, 5f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseOutQuint
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 5f, 5f));
				animationCurve.AddKey(new Keyframe(0.4f, 0.92f, 0.65f, 0.65f));
				animationCurve.AddKey(new Keyframe(0.8f, 1f, 0.033f, 0.033f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInOutQuint
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.1f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.3f, 0.04f, 0.65f, 0.65f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.5f, 5f, 5f));
				animationCurve.AddKey(new Keyframe(0.7f, 0.96f, 0.65f, 0.65f));
				animationCurve.AddKey(new Keyframe(0.9f, 1f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInSine
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.292f, 1.11f, 1.11f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 1.56f, 1.56f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseOutSine
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 1.56f, 1.56f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.708f, 1.11f, 1.11f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInOutSine
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.25f, 0.145f, 1.1f, 1.1f));
				animationCurve.AddKey(new Keyframe(0.5f, 0.5f, 1.6f, 1.6f));
				animationCurve.AddKey(new Keyframe(0.75f, 0.853f, 1.1f, 1.1f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInStep
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.001f, 1f, float.PositiveInfinity, float.PositiveInfinity));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseOutStep
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.999f, 0f, float.PositiveInfinity, float.PositiveInfinity));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve EaseInOutStep
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f));
				animationCurve.AddKey(new Keyframe(0.5f, 1f, float.PositiveInfinity, float.PositiveInfinity));
				animationCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f));
				return animationCurve;
			}
		}

		public static AnimationCurve Linear
		{
			get
			{
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.AddKey(new Keyframe(0f, 0f, 1f, 1f));
				animationCurve.AddKey(new Keyframe(1f, 1f, 1f, 1f));
				return animationCurve;
			}
		}

		public static AnimationCurve GetCurve(EaseType type)
		{
			switch (type)
			{
			case EaseType.EaseInBack:
				return EaseInBack;
			case EaseType.EaseOutBack:
				return EaseOutBack;
			case EaseType.EaseInOutBack:
				return EaseInOutBack;
			case EaseType.EaseInBounce:
				return EaseInBounce;
			case EaseType.EaseOutBounce:
				return EaseOutBounce;
			case EaseType.EaseInOutBounce:
				return EaseInOutBounce;
			case EaseType.EaseInCirc:
				return EaseInCirc;
			case EaseType.EaseOutCirc:
				return EaseOutCirc;
			case EaseType.EaseInOutCirc:
				return EaseInOutCirc;
			case EaseType.EaseInCubic:
				return EaseInCubic;
			case EaseType.EaseOutCubic:
				return EaseOutCubic;
			case EaseType.EaseInOutCubic:
				return EaseInOutCubic;
			case EaseType.EaseInElastic:
				return EaseInElastic;
			case EaseType.EaseOutElastic:
				return EaseOutElastic;
			case EaseType.EaseInOutElastic:
				return EaseInOutElastic;
			case EaseType.EaseInExpo:
				return EaseInExpo;
			case EaseType.EaseOutExpo:
				return EaseOutExpo;
			case EaseType.EaseInOutExpo:
				return EaseInOutExpo;
			case EaseType.EaseInQuad:
				return EaseInQuad;
			case EaseType.EaseOutQuad:
				return EaseOutQuad;
			case EaseType.EaseInOutQuad:
				return EaseInOutQuad;
			case EaseType.EaseInQuart:
				return EaseInQuart;
			case EaseType.EaseOutQuart:
				return EaseOutQuart;
			case EaseType.EaseInOutQuart:
				return EaseInOutQuart;
			case EaseType.EaseInQuint:
				return EaseInQuint;
			case EaseType.EaseOutQuint:
				return EaseOutQuint;
			case EaseType.EaseInOutQuint:
				return EaseInOutQuint;
			case EaseType.EaseInSine:
				return EaseInSine;
			case EaseType.EaseOutSine:
				return EaseOutSine;
			case EaseType.EaseInOutSine:
				return EaseInOutSine;
			case EaseType.EaseInStep:
				return EaseInStep;
			case EaseType.EaseOutStep:
				return EaseOutStep;
			case EaseType.EaseInOutStep:
				return EaseInOutStep;
			case EaseType.Linear:
				return Linear;
			default:
				return Linear;
			}
		}
	}
}
