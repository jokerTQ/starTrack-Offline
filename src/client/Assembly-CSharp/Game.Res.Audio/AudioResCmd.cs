using Game.Core.Res;

namespace Game.Res.Audio
{
	public class AudioResCmd : ResAgentCmd<AudioRes>
	{
		private AudioType _audioType;

		public AudioResCmd(string path, string ext, AudioType type)
			: base(2, acceptFailure: true)
		{
			_audioType = type;
			base.Spec = GetSpec(path, ext);
			base.Options = ResAcquireOptions.None;
		}

		public AudioResCmd(string path, AudioType type)
			: base(2, acceptFailure: true)
		{
			_audioType = type;
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public AudioResCmd(string folderName, string path, string ext, AudioType type)
			: base(2, acceptFailure: true)
		{
			_audioType = type;
			base.Spec = GetSpec(folderName, path, ext);
			base.Options = ResAcquireOptions.None;
		}

		public AudioResCmd(string folderName, string path, string ext, AudioType type, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			_audioType = type;
			base.Spec = GetSpec(folderName, path, ext);
			base.Options = ResAcquireOptions.None;
		}

		public AudioResCmd(string path, string ext, AudioType type, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			_audioType = type;
			base.Spec = GetSpec(path, ext);
			base.Options = ResAcquireOptions.None;
		}

		public AudioResCmd(string path, AudioType type, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			_audioType = type;
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public AudioResSpec GetSpec(string path, string ext)
		{
			AudioResSpec audioResSpec = new AudioResSpec(_audioType);
			audioResSpec.DefaultUri = DefaultUris.Audio;
			audioResSpec.AddClipToLoad(path, ext);
			return audioResSpec;
		}

		public AudioResSpec GetSpec(string path)
		{
			AudioResSpec audioResSpec = new AudioResSpec(_audioType);
			audioResSpec.DefaultUri = DefaultUris.Audio;
			audioResSpec.AddClipToLoad(path);
			return audioResSpec;
		}

		public AudioResSpec GetSpec(string folderName, string path, string ext)
		{
			AudioResSpec audioResSpec = new AudioResSpec(_audioType);
			audioResSpec.DefaultUri = DefaultUris.Audio;
			audioResSpec.AddClipToLoad(folderName, path, ext);
			return audioResSpec;
		}
	}
}
