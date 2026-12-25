using System.Text.RegularExpressions;

namespace MarsSDK
{
	public class FormatChecker
	{
		public const string MatchEmailPattern = "^(([\\w-]+\\.)+[\\w-]+|([a-zA-Z]{1}|[\\w-]{2,}))@((([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])){1}|([a-zA-Z]+[\\w-]+\\.)+[a-zA-Z]{2,4})$";

		public const string MatchPasswordPattern = "^[a-zA-Z0-9]{6,16}$";

		public const string MatchPlayerIdPattern = "^[0-9]{9,16}$";

		public static bool IsEmail(string email)
		{
			if (email != null)
			{
				return Regex.IsMatch(email, "^(([\\w-]+\\.)+[\\w-]+|([a-zA-Z]{1}|[\\w-]{2,}))@((([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])){1}|([a-zA-Z]+[\\w-]+\\.)+[a-zA-Z]{2,4})$");
			}
			return false;
		}

		public static bool IsPassword(string pwd)
		{
			if (pwd != null)
			{
				return Regex.IsMatch(pwd, "^[a-zA-Z0-9]{6,16}$");
			}
			return false;
		}

		public static bool IsPlayerId(string pid)
		{
			if (pid != null)
			{
				return Regex.IsMatch(pid, "^[0-9]{9,16}$");
			}
			return false;
		}
	}
}
