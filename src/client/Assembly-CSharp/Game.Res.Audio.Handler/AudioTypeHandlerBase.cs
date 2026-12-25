namespace Game.Res.Audio.Handler
{
	public abstract class AudioTypeHandlerBase
	{
		public virtual string Root => string.Empty;

		public virtual int ChannelCount => 0;

		public virtual int Priority => int.MaxValue;

		public virtual bool Loop => false;

		public virtual float Time => 0f;

		public virtual float Fade => 0f;

		public virtual float OnGetVolume()
		{
			return 0f;
		}

		public virtual void OnSetVolume(float v)
		{
		}
	}
}
