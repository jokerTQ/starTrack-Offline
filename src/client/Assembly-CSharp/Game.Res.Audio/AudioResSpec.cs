using System.Collections.Generic;
using System.IO;
using System.Text;
using Game.Core.Asset;
using Game.Core.Res;
using Game.Res.Audio.Handler;

namespace Game.Res.Audio
{
	public class AudioResSpec : ResSpecBase
	{
		private IList<AssetUri> _clipUris;

		public override string SpecName => DefaultUri.ToString();

		public AudioType AudioType { get; private set; }

		public string DefaultClipName { get; private set; }

		public AssetUri DefaultUri { get; set; }

		public override int Type => 4;

		public AudioResSpec(AudioType audioType)
		{
			_clipUris = new List<AssetUri>();
			AudioType = audioType;
			DefaultClipName = string.Empty;
		}

		public void Dispose()
		{
			DefaultUri = null;
			_clipUris = null;
		}

		~AudioResSpec()
		{
			Dispose();
		}

		public void AddClipToLoad(string path)
		{
			AddClipToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path), Path.GetExtension(path));
		}

		public void AddClipToLoad(string path, string ext)
		{
			AddClipToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path), ext);
		}

		public void AddClipToLoad(string folder, string name, string ext)
		{
			if (_clipUris.Count == 0)
			{
				DefaultClipName = name;
			}
			string root = AudioTypeHandlerFactory.Create(AudioType).Root;
			_clipUris.Add(ResUtil.ToAssetUri(root, folder, name, AssetType.AUDIO_CLIP, ext));
		}

		public IEnumerator<AssetUri> IEnuClipUrisToLoad()
		{
			return _clipUris.GetEnumerator();
		}

		public override string GetUid()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0}", (int)AudioType);
			for (int i = 0; i < _clipUris.Count; i++)
			{
				AssetUri assetUri = _clipUris[i];
				stringBuilder.AppendFormat(",{0}", assetUri.ToString());
			}
			return stringBuilder.ToString();
		}

		public override IList<AssetUri> GetUris()
		{
			for (int i = 0; i < _clipUris.Count; i++)
			{
				_clipUris[i].Default = DefaultUri;
			}
			return _clipUris;
		}

		public override ResBuilderBase GetBuilder()
		{
			return new AudioResBuilder();
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilGameObjectDestroyed;
		}
	}
}
