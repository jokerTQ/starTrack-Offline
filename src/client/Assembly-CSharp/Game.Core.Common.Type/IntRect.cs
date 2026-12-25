using System;
using UnityEngine;

namespace Game.Core.Common.Type
{
	[Serializable]
	public struct IntRect
	{
		[SerializeField]
		private Rect _raw;

		public Vector2 center => _raw.center;

		public IntVector2 position
		{
			get
			{
				return (IntVector2)_raw.position;
			}
			set
			{
				_raw.position = value;
			}
		}

		public IntVector2 size
		{
			get
			{
				return (IntVector2)_raw.size;
			}
			set
			{
				_raw.size = value;
			}
		}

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

		public int xMax
		{
			get
			{
				return (int)_raw.xMax;
			}
			set
			{
				_raw.xMax = value;
			}
		}

		public int xMin
		{
			get
			{
				return (int)_raw.xMin;
			}
			set
			{
				_raw.xMin = value;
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

		public int yMax
		{
			get
			{
				return (int)_raw.yMax;
			}
			set
			{
				_raw.yMax = value;
			}
		}

		public int yMin
		{
			get
			{
				return (int)_raw.yMin;
			}
			set
			{
				_raw.yMin = value;
			}
		}

		public int width
		{
			get
			{
				return (int)_raw.width;
			}
			set
			{
				_raw.width = value;
			}
		}

		public int height
		{
			get
			{
				return (int)_raw.height;
			}
			set
			{
				_raw.height = value;
			}
		}

		public IntRect(int x, int y, int w, int h)
		{
			_raw = new Rect(x, y, w, h);
		}

		public bool Overlaps(IntRect other)
		{
			return _raw.Overlaps(other);
		}

		public bool Overlaps(IntRect other, bool allowInverse)
		{
			return _raw.Overlaps(other, allowInverse);
		}

		public override bool Equals(object obj)
		{
			if (obj is IntRect)
			{
				return this == (IntRect)obj;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return _raw.GetHashCode();
		}

		public override string ToString()
		{
			return $"({x}, {y}, {width}, {height})";
		}

		public static explicit operator IntRect(Rect a)
		{
			return new IntRect((int)a.x, (int)a.y, (int)a.width, (int)a.height);
		}

		public static implicit operator Rect(IntRect a)
		{
			return new Rect(a.x, a.y, a.width, a.height);
		}

		public static bool operator ==(IntRect a, IntRect b)
		{
			return a.position == b.position && a.size == b.size;
		}

		public static bool operator !=(IntRect a, IntRect b)
		{
			return a.position != b.position || a.size != b.size;
		}
	}
}
