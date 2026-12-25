using System;
using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Runtime;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscDirectorTakeManager : IDisposable
	{
		private BscDirector[] _takeDirs;

		public BscDirectorMetaTakeRepo Repo { get; private set; }

		public BscDirectorTakeManager(BscRuntime rt, IList<BscDirectorMetaTakeData> data = null)
		{
			_takeDirs = new BscDirector[5];
			Repo = new BscDirectorMetaTakeRepo(data);
		}

		public void Dispose()
		{
			_takeDirs = null;
			if (Repo != null)
			{
				Repo.Dispose();
			}
			Repo = null;
		}

		public BscDirector GetTakeDirector(int i)
		{
			return (i >= _takeDirs.Length) ? null : _takeDirs[i];
		}

		public void SetTakeDirector(int i, BscDirector dir)
		{
			if (i < _takeDirs.Length)
			{
				_takeDirs[i] = dir;
			}
		}

		public IEnumerable<KeyValuePair<int, BscDirector>> IterateTakeDirectors()
		{
			for (int i = 0; i < _takeDirs.Length; i++)
			{
				yield return new KeyValuePair<int, BscDirector>(i, _takeDirs[i]);
			}
		}
	}
}
