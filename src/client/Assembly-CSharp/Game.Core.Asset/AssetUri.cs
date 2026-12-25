using System;
using Game.Utility;
using UnityEngine;

namespace Game.Core.Asset
{
	[Serializable]
	public class AssetUri
	{
		[SerializeField]
		private string _address;

		[SerializeField]
		private string _fileName;

		[SerializeField]
		private Type _fileType;

		[SerializeField]
		private string _fileExt;

		private string _uri;

		public string Uri
		{
			get
			{
				if (_uri == null)
				{
					string text = ((!string.IsNullOrEmpty(FileExt)) ? FileExt : AssetUtil.TypeToExt(FileType));
					_uri = GlobalFunc.CombineStr(Address, "/", FileName, text);
				}
				return _uri;
			}
		}

		public string Address => _address;

		public string FileName => _fileName;

		public Type FileType => _fileType;

		public string FileExt => _fileExt;

		public AssetUri Default { get; set; }

		public AssetUri(string address, string name, Type type)
		{
			_address = address;
			_fileName = name;
			_fileType = type;
			_fileExt = string.Empty;
		}

		public AssetUri(string address, string name, Type type, string ext)
		{
			_address = address;
			_fileName = name;
			_fileType = type;
			_fileExt = ext;
		}

		public override string ToString()
		{
			return Uri;
		}
	}
}
