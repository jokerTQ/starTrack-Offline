using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Game.Conf
{
	[Serializable]
	public class PatchServer
	{
		public enum UriScheme
		{
			Http,
			File,
			Https
		}

		[SerializeField]
		private string _name;

		[SerializeField]
		private UriScheme _scheme;

		[SerializeField]
		private string _host;

		[SerializeField]
		private string _patchMiddleNameHost;

		[SerializeField]
		private string _pandoraPath;

		private List<string> _firstPatchUri;

		public string Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		public UriScheme Scheme
		{
			get
			{
				return _scheme;
			}
			set
			{
				_scheme = value;
			}
		}

		public string Host
		{
			get
			{
				return _host;
			}
			set
			{
				_host = value;
			}
		}

		public string PatchMiddleNameHost
		{
			get
			{
				return _patchMiddleNameHost;
			}
			set
			{
				_patchMiddleNameHost = value;
			}
		}

		public string PandoraPath
		{
			get
			{
				return _pandoraPath;
			}
			set
			{
				_pandoraPath = value;
			}
		}

		public string FirstPatchInfo => "firstPatchInfo.txt";

		public string Uri
		{
			get
			{
				string arg = string.Empty;
				string text = Host;
				switch (Scheme)
				{
				case UriScheme.Http:
					arg = System.Uri.UriSchemeHttp;
					break;
				case UriScheme.Https:
					arg = System.Uri.UriSchemeHttps;
					break;
				case UriScheme.File:
					arg = System.Uri.UriSchemeFile;
					text = ((!Path.IsPathRooted(text)) ? Path.Combine(Application.dataPath, text) : text);
					text = text.Replace("\\", "/");
					break;
				}
				return $"{arg}://{text}";
			}
		}

		public string PandoraPathUri
		{
			get
			{
				string arg = string.Empty;
				string text = PandoraPath;
				switch (Scheme)
				{
				case UriScheme.Http:
					arg = System.Uri.UriSchemeHttp;
					break;
				case UriScheme.Https:
					arg = System.Uri.UriSchemeHttps;
					break;
				case UriScheme.File:
					arg = System.Uri.UriSchemeFile;
					text = ((!Path.IsPathRooted(text)) ? Path.Combine(Application.dataPath, text) : text);
					text = text.Replace("\\", "/");
					break;
				}
				return $"{arg}://{text}";
			}
		}

		public PatchServer(ConfigPatch.RPatchSerInfo rInfo)
		{
			_name = rInfo.Name;
			_host = rInfo.Host;
			_scheme = (UriScheme)rInfo.Scheme;
			_patchMiddleNameHost = rInfo.PatchMiddleNameHost;
			_pandoraPath = rInfo.PandoraPath;
		}

		public void ReplaceInfo(ConfigPatch.RPatchSerInfo rInfo)
		{
			if (!_host.Equals(rInfo.Host, StringComparison.Ordinal))
			{
				_host = rInfo.Host;
			}
			try
			{
				if (_scheme != (UriScheme)rInfo.Scheme)
				{
					_scheme = (UriScheme)rInfo.Scheme;
				}
			}
			catch
			{
			}
			if (!_patchMiddleNameHost.Equals(rInfo.PatchMiddleNameHost))
			{
				_patchMiddleNameHost = rInfo.PatchMiddleNameHost;
			}
			if (!_pandoraPath.Equals(rInfo.PandoraPath))
			{
				_pandoraPath = rInfo.PandoraPath;
			}
		}
	}
}
