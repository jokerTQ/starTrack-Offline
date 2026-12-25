using System;

namespace Game.Core.Conf
{
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public sealed class ConfigAttribute : Attribute
	{
		public Type ConfigType { get; private set; }

		public ConfigAttribute(Type configType)
		{
			ConfigType = configType;
		}
	}
}
