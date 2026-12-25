namespace Game.Core.Extension
{
	public static class StringExtension
	{
		public static bool ContainsUpperCase(this string s)
		{
			if (!string.IsNullOrEmpty(s))
			{
				for (int i = 0; i < s.Length; i++)
				{
					if (char.IsUpper(s[i]))
					{
						return true;
					}
				}
			}
			return false;
		}

		public static bool ContainsLowerCase(this string s)
		{
			if (!string.IsNullOrEmpty(s))
			{
				for (int i = 0; i < s.Length; i++)
				{
					if (char.IsLower(s[i]))
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
