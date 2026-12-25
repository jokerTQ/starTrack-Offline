using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Common
{
	public sealed class BscColorTweener
	{
		private sealed class TweenableColorComparer : IComparer<BscTweenableColor>
		{
			private static TweenableColorComparer _inst;

			internal static TweenableColorComparer CommInst
			{
				get
				{
					if (_inst == null)
					{
						_inst = new TweenableColorComparer();
					}
					return _inst;
				}
			}

			public int Compare(BscTweenableColor tc1, BscTweenableColor tc2)
			{
				if (tc1.Time < tc2.Time)
				{
					return -1;
				}
				if (tc1.Time > tc2.Time)
				{
					return 1;
				}
				return 0;
			}
		}

		private List<BscTweenableColor> _colors;

		public BscColorTweener(IList<BscTweenableColor> colors)
		{
			_colors = new List<BscTweenableColor>(colors);
			_colors.Sort(TweenableColorComparer.CommInst);
		}

		public Color Tween(float t)
		{
			if (_colors.Count == 0)
			{
				return Color.white;
			}
			t = Mathf.Clamp01(t);
			BscTweenableColor bscTweenableColor = new BscTweenableColor();
			bscTweenableColor.Time = t;
			int num = _colors.BinarySearch(bscTweenableColor, TweenableColorComparer.CommInst);
			if (num < 0)
			{
				num = ~num;
				if (num == _colors.Count)
				{
					return _colors[num - 1].Color;
				}
				BscTweenableColor bscTweenableColor2 = _colors[num - 1];
				BscTweenableColor bscTweenableColor3 = _colors[num];
				t = (t - bscTweenableColor2.Time) / (bscTweenableColor3.Time - bscTweenableColor2.Time);
				return Color.Lerp(bscTweenableColor2.Color, bscTweenableColor3.Color, t);
			}
			return _colors[num].Color;
		}
	}
}
