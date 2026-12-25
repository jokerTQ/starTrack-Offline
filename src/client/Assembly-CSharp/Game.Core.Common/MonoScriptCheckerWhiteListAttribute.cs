using System;

namespace Game.Core.Common
{
	[AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
	public class MonoScriptCheckerWhiteListAttribute : Attribute
	{
	}
}
