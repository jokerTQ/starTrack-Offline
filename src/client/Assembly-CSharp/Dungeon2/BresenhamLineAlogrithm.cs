using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2
{
	public class BresenhamLineAlogrithm
	{
		private List<BresenhamData> _result;

		~BresenhamLineAlogrithm()
		{
			_result = null;
		}

		public List<BresenhamData> GetLine(int startX, int startY, int endX, int endY)
		{
			if (_result == null)
			{
				_result = new List<BresenhamData>();
			}
			_result.Clear();
			int num = startX;
			int num2 = startY;
			int num3 = endX;
			int num4 = endY;
			bool flag = Mathf.Abs(num4 - num2) > Mathf.Abs(num3 - num);
			if (flag)
			{
				int num5 = num;
				num = num2;
				num2 = num5;
				num5 = num3;
				num3 = num4;
				num4 = num5;
			}
			if (num > num3)
			{
				int num5 = num;
				num = num3;
				num3 = num5;
				num5 = num2;
				num2 = num4;
				num4 = num5;
			}
			int num6 = num3 - num;
			int num7 = Mathf.Abs(num4 - num2);
			int num8 = num6 / 2;
			int num9 = num2;
			int num10 = ((num2 < num4) ? 1 : (-1));
			for (int i = num; i <= num3; i++)
			{
				if (flag)
				{
					_result.Add(new BresenhamData(num9, i));
				}
				else
				{
					_result.Add(new BresenhamData(i, num9));
				}
				num8 -= num7;
				if (num8 < 0)
				{
					num9 += num10;
					num8 += num6;
				}
			}
			return _result;
		}
	}
}
