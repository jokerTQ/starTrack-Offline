using UnityEngine;

namespace Game.Core.Asset
{
	public struct AssetData
	{
		public static AssetData DEFAULT = default(AssetData);

		private bool _available;

		private object _obj;

		private string _uri;

		private bool _mbFromWWW;

		public string Uri => _uri;

		public bool IsFromWWW => _mbFromWWW;

		public bool IsAvailable => _available;

		public Object Asset => _obj as Object;

		public Texture2D Texture => _obj as Texture2D;

		public string Text => _obj as string;

		public byte[] Bytes => _obj as byte[];

		public AssetData(object obj, string uri, bool bIsWWW)
		{
			_obj = obj;
			_uri = uri;
			_mbFromWWW = bIsWWW;
			_available = true;
		}
	}
}
