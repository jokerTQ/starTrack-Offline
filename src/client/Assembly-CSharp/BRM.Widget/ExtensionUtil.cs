using System.Text.RegularExpressions;
using UnityEngine;

namespace BRM.Widget
{
	public static class ExtensionUtil
	{
		public static void ReplaceString(ref string content, string pattern, string newString, bool isRegex = false)
		{
			if (isRegex)
			{
				Regex regex = new Regex(pattern);
				if (regex.IsMatch(content))
				{
					content = regex.Replace(content, newString);
				}
				else
				{
					Debug.LogError("[ReplaceString failed] : '" + pattern + "' not found");
				}
			}
			else if (content.IndexOf(pattern) != -1)
			{
				content = content.Replace(pattern, newString);
			}
			else
			{
				Debug.LogError("[ReplaceString failed] : '" + pattern + "' not found");
			}
		}

		public static void AppendString(ref string content, string pattern, string newString)
		{
			int num = content.IndexOf(pattern);
			if (num != -1)
			{
				content = content.Insert(num + pattern.Length, newString);
			}
			else
			{
				Debug.LogError("[AppendString failed] : '" + pattern + "' not found");
			}
		}
	}
}
