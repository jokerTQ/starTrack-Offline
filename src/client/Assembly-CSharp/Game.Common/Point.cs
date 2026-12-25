using System;
using System.Text;
using Newtonsoft.Json;
using TitanUtil;
using UnityEngine;

namespace Game.Common
{
	[Serializable]
	[JsonObject(MemberSerialization.OptIn)]
	public class Point
	{
		[JsonProperty]
		public int x;

		[JsonProperty]
		public int y;

		public Point Forward => this + forward;

		public Point Back => this + back;

		public Point Right => this + right;

		public Point RightForward => this + rightForward;

		public Point RightBack => this + rightBack;

		public Point Left => this + left;

		public Point LeftForward => this + leftForward;

		public Point LeftBack => this + leftBack;

		public static Point none => new Point(int.MinValue, int.MaxValue);

		public static Point zero => new Point(0, 0);

		public static Point forward => new Point(0, 1);

		public static Point back => new Point(0, -1);

		public static Point right => new Point(1, 0);

		public static Point rightForward => new Point(1, 1);

		public static Point rightBack => new Point(1, -1);

		public static Point left => new Point(-1, 0);

		public static Point leftForward => new Point(-1, 1);

		public static Point leftBack => new Point(-1, -1);

		public Point()
		{
			x = 0;
			y = 0;
		}

		public Point(Point p)
		{
			x = p.x;
			y = p.y;
		}

		public Point(string str, params char[] separate)
		{
			string[] array = str.Split(separate);
			int result = 0;
			int result2 = 0;
			if (array.Length == 2)
			{
				int.TryParse(array[0], out result);
				int.TryParse(array[1], out result2);
			}
			else
			{
				Log.Error("Point string parse error:{0} separate:{1}", str, separate);
			}
			x = result;
			y = result2;
		}

		public Point(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		public void SetPoint(Point target)
		{
			x = target.x;
			y = target.y;
		}

		public void SetPoint(int newX, int newY)
		{
			x = newX;
			y = newY;
		}

		public static float Distance(Point a, Point b)
		{
			return Distance(a.x, a.y, b.x, b.y);
		}

		public static float Distance(int ax, int ay, int bx, int by)
		{
			int num = ax - bx;
			int num2 = ay - by;
			return Mathf.Sqrt(num * num + num2 * num2);
		}

		public static int DistanceSecPower(Point a, Point b)
		{
			int num = a.x - b.x;
			int num2 = a.y - b.y;
			return num * num + num2 * num2;
		}

		public static int ChessboardDistance(Point a, Point b)
		{
			return ChessboardDistance(a.x, a.y, b.x, b.y);
		}

		public static int ChessboardDistance(int ax, int ay, int bx, int by)
		{
			return Mathf.Abs(ax - bx) + Mathf.Abs(ay - by);
		}

		public static Point Plus(Point a, Point b)
		{
			return new Point(a.x + b.x, a.y + b.y);
		}

		public static Point Minus(Point a, Point b)
		{
			return new Point(a.x - b.x, a.y - b.y);
		}

		public static int Square(Point a)
		{
			return a.x * a.x + a.y * a.y;
		}

		public static float Dot(Point a, Point b)
		{
			return a.x * b.x + a.y * b.y;
		}

		public static bool Same(Point a, Point b)
		{
			return a.x == b.x && a.y == b.y;
		}

		public static Vector3 ToVector3(Point p)
		{
			return new Vector3(p.x, 0f, p.y);
		}

		public static string ToString(int x, int y)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("(");
			stringBuilder.Append(x);
			stringBuilder.Append(",");
			stringBuilder.Append(y);
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		public override string ToString()
		{
			return ToString(x, y);
		}

		public string ToString(string combine)
		{
			return $"{x}{combine}{y}";
		}

		public override bool Equals(object obj)
		{
			if (obj == null || !GetType().Equals(obj.GetType()))
			{
				return false;
			}
			Point point = (Point)obj;
			return x == point.x && y == point.y;
		}

		public override int GetHashCode()
		{
			return (x << 2) ^ y;
		}

		public static Point Vector2ToPoint(Vector2 v2)
		{
			return new Point((int)v2.x, (int)v2.y);
		}

		public static Point Rotate(Point p1, Point p2, float radian)
		{
			float num = Mathf.Cos(radian);
			float num2 = Mathf.Sin(radian);
			int num3 = p2.x - p1.x;
			int num4 = p2.y - p1.y;
			float f = num * (float)num3 - num2 * (float)num4 + (float)p1.x;
			float f2 = num2 * (float)num3 + num * (float)num4 + (float)p1.y;
			return new Point(Mathf.RoundToInt(f), Mathf.RoundToInt(f2));
		}

		public static Point operator +(Point a, Point b)
		{
			return new Point(a.x + b.x, a.y + b.y);
		}

		public static Point operator -(Point a, Point b)
		{
			return new Point(a.x - b.x, a.y - b.y);
		}
	}
}
