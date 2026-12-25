using System;
using UnityEngine;

namespace Game.Core.Util
{
	public sealed class HttpUrlBuilder
	{
		private string _url;

		private int _numParams;

		public string Url => Uri.EscapeUriString(_url);

		public HttpUrlBuilder(string url)
		{
			_url = url;
			_numParams = 0;
		}

		public void AddParam(string k, object v)
		{
			Add(k, v, escape: false);
		}

		public void AddEscapedParam(string k, object v)
		{
			Add(k, v, escape: true);
		}

		private void Add(string k, object v, bool escape)
		{
			string text = ((_numParams != 0) ? "&" : "?");
			_url = $"{_url}{text}{k}={((!escape) ? v.ToString() : WWW.EscapeURL(v.ToString()))}";
			_numParams++;
		}
	}
}
