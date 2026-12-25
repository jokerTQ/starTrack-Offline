using System;
using System.Text;
using MarsSDK.UjRandom;

namespace MarsSDK.Utils
{
	public sealed class StringKit
	{
		public static string random_string(int length)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < length; i++)
			{
				char value = Convert.ToChar(Convert.ToInt32(MarsSDK.UjRandom.Random.Randrange(1, 128)));
				stringBuilder.Append(value);
			}
			return stringBuilder.ToString();
		}
	}
}
