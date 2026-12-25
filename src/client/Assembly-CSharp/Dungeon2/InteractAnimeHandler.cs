namespace Dungeon2
{
	public abstract class InteractAnimeHandler : IAnimationHandler
	{
		protected IDungeonInteract interact;

		~InteractAnimeHandler()
		{
			interact = null;
		}

		public void SetInteract(IDungeonInteract interact)
		{
			this.interact = interact;
		}

		public virtual void DoStatusTrigAction(params object[] args)
		{
		}

		public abstract void DoAction(params object[] args);

		protected void SetMovable(object[] args)
		{
			if (args != null && args.Length > 0 && args[0] is bool)
			{
				DungeonUtil.SetInteractMovable(interact, (bool)args[0]);
			}
		}
	}
}
