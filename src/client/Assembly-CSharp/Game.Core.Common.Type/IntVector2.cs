using System;
using UnityEngine;

namespace Game.Core.Common.Type
{
	[Serializable]
	public struct IntVector2
	{
		public static readonly IntVector2 zero = (IntVector2)Vector2.zero;

		public static readonly IntVector2 one = (IntVector2)Vector2.one;

		public static readonly IntVector2 up = (IntVector2)Vector2.up;

		public static readonly IntVector2 right = (IntVector2)Vector2.right;

		[SerializeField]
		private Vector2 _raw;

		public int x
		{
			get
			{
				return (int)_raw.x;
			}
			set
			{
				_raw.x = value;
			}
		}

		public int y
		{
			get
			{
				return (int)_raw.y;
			}
			set
			{
				_raw.y = value;
			}
		}

		public float magnitude => _raw.magnitude;

		public float sqrMagnitude => _raw.sqrMagnitude;

		public int this[int i] => (int)_raw[i];

		public IntVector2(int x, int y)
		{
			_raw = new Vector2(x, y);
		}

		public override bool Equals(object obj)
		{
			if (obj is IntVector2)
			{
				return this == (IntVector2)obj;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return _raw.GetHashCode();
		}

		public override string ToString()
		{
			return $"({x}, {y})";
		}

		public static explicit operator IntVector2(Vector2 a)
		{
			return new IntVector2((int)a.x, (int)a.y);
		}

		public static implicit operator Vector2(IntVector2 a)
		{
			return new Vector2(a.x, a.y);
		}

		public static bool operator ==(IntVector2 a, IntVector2 b)
		{
			return a.x == b.x && a.y == b.y;
		}

		public static bool operator !=(IntVector2 a, IntVector2 b)
		{
			return a.x != b.x || a.y != b.y;
		}

		public static IntVector2 operator +(IntVector2 a, IntVector2 b)
		{
			return new IntVector2(a.x + b.x, a.y + b.y);
		}

		public static IntVector2 operator -(IntVector2 a, IntVector2 b)
		{
			return new IntVector2(a.x - b.x, a.y - b.y);
		}

		public static IntVector2 operator *(IntVector2 a, int b)
		{
			return new IntVector2(a.x * b, a.y * b);
		}

		public static IntVector2 operator /(IntVector2 a, int b)
		{
			return new IntVector2(a.x / b, a.y / b);
		}
	}
}
