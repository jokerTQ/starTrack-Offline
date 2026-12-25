using Game.Core.Common;

namespace Game.WebApi
{
	public class WebApiException : ExceptionBase
	{
		public WebApiException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return "Web async operation timeout";
			case 2:
				return $"Web async operation error: {args[0]}";
			case 3:
				return $"Web WWW error: {args[0]}";
			case 16:
				return $"Web API error ({args[0]})";
			case 17:
				return $"Web API unknown error ({args[0]})";
			case 18:
				return "Bad input";
			case 19:
				return "Bad output";
			case 20:
				return "The Web in maintain.";
			case 21:
				return "Server Overloaded.";
			default:
				return string.Empty;
			}
		}
	}
}
