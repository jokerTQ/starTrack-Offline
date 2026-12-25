using System.Collections.Specialized;
using UnityEngine;

namespace Game.Core.Util
{
	public static class HttpUtil
	{
		public static NameValueCollection ParseHttpQueryString(string query)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			string[] array = query.Split('&');
			foreach (string text in array)
			{
				string[] array2 = text.Split('=');
				if (array2.Length == 2)
				{
					string name = array2[0].Trim('?', ' ');
					string val = WWW.UnEscapeURL(array2[1]).Trim();
					nameValueCollection.Add(name, val);
				}
			}
			return nameValueCollection;
		}
	}
}
