using System.Text;
using MarsSDK.UjRandom;
using UnityEngine;

namespace MarsSDK.Utils
{
	public sealed class QuHash
	{
		public static string encrypt(string s, string key)
		{
			Encoding uTF = Encoding.UTF8;
			int num = MarsSDK.UjRandom.Random.Randrange(0, 1000);
			int num2 = MarsSDK.UjRandom.Random.Randrange(0, 1000);
			int num3 = 5000 - (num + num2);
			string text = Base64Kit.encode(uTF.GetBytes(s));
			string text2 = XXTEA.encrypt(key, num2.ToString());
			return Base64Kit.trimmed_encode(uTF.GetBytes($"{num},{text},{num2},{text2},{num3}"));
		}

		public static string decrypt(string s, string key)
		{
			Encoding uTF = Encoding.UTF8;
			string[] array = uTF.GetString(Base64Kit.trimmed_decode(s)).Split(',');
			if (array.Length != 5)
			{
				Debug.LogError("NG1");
				return string.Empty;
			}
			int num = int.Parse(array[0]);
			string input = array[1];
			int num2 = int.Parse(array[2]);
			string s2 = array[3];
			int num3 = int.Parse(array[4]);
			if (XXTEA.decrypt(s2, num2.ToString()) != key)
			{
				Debug.LogError("NG2");
				return string.Empty;
			}
			if (num + num2 + num3 != 5000)
			{
				Debug.LogError("NG3");
				return string.Empty;
			}
			return uTF.GetString(Base64Kit.decode(input));
		}
	}
}
