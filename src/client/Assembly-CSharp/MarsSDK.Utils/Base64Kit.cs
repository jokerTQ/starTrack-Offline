using System;
using UnityEngine;

namespace MarsSDK.Utils
{
	public sealed class Base64Kit
	{
		public static string trimmed_encode(byte[] bytes)
		{
			return urlsafe_encode(bytes).TrimEnd("=".ToCharArray());
		}

		public static byte[] trimmed_decode(string UrlEncoded)
		{
			string text = string.Empty;
			try
			{
				text = UrlEncoded.Replace('-', '+').Replace('_', '/');
				text = text.TrimEnd();
				text = text.PadRight(text.Length + (4 - text.Length % 4) % 4, '=');
				return Convert.FromBase64String(text);
			}
			catch (Exception arg)
			{
				Debug.LogError($"e = {arg}, UrlEncoded = {UrlEncoded}, base64EncodedText = {text}");
				return null;
			}
		}

		public static string encode(byte[] input)
		{
			return Convert.ToBase64String(input);
		}

		public static byte[] decode(string input)
		{
			return Convert.FromBase64String(input);
		}

		public static string urlsafe_encode(byte[] bytes)
		{
			string text = Convert.ToBase64String(bytes);
			return text.Replace('+', '-').Replace('/', '_');
		}

		public static byte[] urlsafe_decode(string UrlEncoded)
		{
			string s = UrlEncoded.Replace('-', '+').Replace('_', '/');
			return Convert.FromBase64String(s);
		}
	}
}
