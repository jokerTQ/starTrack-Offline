using System;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscLoadCmd : IDisposable
	{
		public string SkillName { get; set; }

		public float Interval { get; set; }

		public BscLoadOptions Options { get; set; }

		public Action OnLoaded { get; set; }

		public Action<BscException> OnLoadFailed { get; set; }

		public BscLoadCmd()
		{
			SkillName = string.Empty;
			Interval = 0f;
			Options = BscLoadOptions.None;
			OnLoaded = null;
			OnLoadFailed = null;
		}

		public void Dispose()
		{
			SkillName = null;
			OnLoaded = null;
			OnLoadFailed = null;
		}
	}
}
