using System.Collections.Generic;

namespace Game.Res.Audio
{
	public class AudioTypeComparer : IEqualityComparer<AudioType>
	{
		private static AudioTypeComparer _inst;

		public static AudioTypeComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new AudioTypeComparer();
				}
				return _inst;
			}
		}

		public bool Equals(AudioType x, AudioType y)
		{
			return x == y;
		}

		public int GetHashCode(AudioType x)
		{
			return (byte)x;
		}
	}
}
