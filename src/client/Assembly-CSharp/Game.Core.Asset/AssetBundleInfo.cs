using System;
using UnityEngine;

namespace Game.Core.Asset
{
	[Serializable]
	public struct AssetBundleInfo
	{
		[SerializeField]
		private int _version;

		[SerializeField]
		private int _checksum;

		[SerializeField]
		private int _fileSize;

		public int Version => _version;

		public uint Checksum => (uint)_checksum;

		public int FileSize => _fileSize;

		public AssetBundleInfo(object tmp = null)
			: this(0, 0u, 0)
		{
		}

		public AssetBundleInfo(int version)
			: this(version, 0u, 0)
		{
		}

		public AssetBundleInfo(int version, uint checksum)
			: this(version, checksum, 0)
		{
		}

		public AssetBundleInfo(int version, uint checksum, int size)
		{
			_version = version;
			_checksum = (int)checksum;
			_fileSize = size;
		}
	}
}
