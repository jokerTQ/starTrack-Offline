using System;
using System.Text.RegularExpressions;

namespace Game.Player.Session
{
	public sealed class Version : IComparable, IComparable<Version>
	{
		private const string _VER_FMT = "{0}.{1}.{2}";

		private static readonly Regex _VER_REGEX = new Regex("^([0-9]+).([0-9]+).([0-9]+)$");

		private string _version;

		public int Major { get; set; }

		public int Minor { get; set; }

		public int Patch { get; set; }

		public Version(int major, int minor, int patch)
		{
			_version = $"{major}.{minor}.{patch}";
			Major = major;
			Minor = minor;
			Patch = patch;
		}

		public Version(string v)
		{
			Match match = _VER_REGEX.Match(v);
			if (!match.Success)
			{
				throw new Exception($"Invalid version string '{v}'");
			}
			_version = v;
			Major = int.Parse(match.Groups[1].ToString());
			Minor = int.Parse(match.Groups[2].ToString());
			Patch = int.Parse(match.Groups[3].ToString());
		}

		public string GetShort()
		{
			return $"{Major}.{Minor}.{Patch}";
		}

		public int CompareTo(Version v)
		{
			if (object.ReferenceEquals(v, null))
			{
				return 1;
			}
			int num = CompareVersionNumber(Major, v.Major);
			if (num != 0)
			{
				return num;
			}
			num = CompareVersionNumber(Minor, v.Minor);
			if (num != 0)
			{
				return num;
			}
			return CompareVersionNumber(Patch, v.Patch);
		}

		public int CompareTo(object obj)
		{
			return CompareTo(obj as Version);
		}

		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(obj, null) && CompareTo(obj) == 0;
		}

		public override int GetHashCode()
		{
			return ToString().GetHashCode();
		}

		public override string ToString()
		{
			return _version;
		}

		private static int Compare(Version left, Version right)
		{
			if (object.ReferenceEquals(left, right))
			{
				return 0;
			}
			if (object.ReferenceEquals(left, null))
			{
				return -1;
			}
			return left.CompareTo(right);
		}

		private static int CompareVersionNumber(int left, int right)
		{
			return left.CompareTo(right);
		}

		public static bool operator ==(Version left, Version right)
		{
			if (object.ReferenceEquals(left, null))
			{
				return object.ReferenceEquals(right, null);
			}
			return left.Equals(right);
		}

		public static bool operator !=(Version left, Version right)
		{
			return !(left == right);
		}

		public static bool operator <(Version left, Version right)
		{
			return Compare(left, right) < 0;
		}

		public static bool operator <=(Version left, Version right)
		{
			return Compare(left, right) <= 0;
		}

		public static bool operator >(Version left, Version right)
		{
			return Compare(left, right) > 0;
		}

		public static bool operator >=(Version left, Version right)
		{
			return Compare(left, right) >= 0;
		}
	}
}
