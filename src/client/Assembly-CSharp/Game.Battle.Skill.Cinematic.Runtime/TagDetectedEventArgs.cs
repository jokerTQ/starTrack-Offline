using Game.Battle.Skill.Cinematic.Timeline;

namespace Game.Battle.Skill.Cinematic.Runtime
{
	public sealed class TagDetectedEventArgs
	{
		public BscTagKind Tag { get; set; }

		public BscTagData Data { get; set; }
	}
}
