using System;
using System.Collections.Generic;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscDirectorMetaTakeRepo : IDisposable
	{
		private BscDirectorMetaTake[] _metaTakes;

		public BscDirectorMetaTakeRepo(IList<BscDirectorMetaTakeData> data = null)
		{
			_metaTakes = new BscDirectorMetaTake[5];
			for (int i = 0; i < _metaTakes.Length; i++)
			{
				_metaTakes[i] = ((data == null || data.Count <= i) ? new BscDirectorMetaTake() : data[i].Deserialize());
			}
		}

		public void Dispose()
		{
			_metaTakes = null;
		}

		public BscDirectorMetaTake GetMetaTake(int i)
		{
			return (i >= _metaTakes.Length) ? null : _metaTakes[i];
		}

		public IEnumerable<KeyValuePair<int, BscDirectorMetaTake>> IterateMetaTakes()
		{
			for (int i = 0; i < _metaTakes.Length; i++)
			{
				yield return new KeyValuePair<int, BscDirectorMetaTake>(i, _metaTakes[i]);
			}
		}
	}
}
