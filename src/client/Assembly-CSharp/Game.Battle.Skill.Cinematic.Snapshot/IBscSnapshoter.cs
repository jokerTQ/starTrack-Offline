namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public interface IBscSnapshoter
	{
		void Snapshot(object target);

		void Apply(object target);
	}
}
