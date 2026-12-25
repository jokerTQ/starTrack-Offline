namespace Game.Gui.Panel.Interface
{
	public interface ILoadingBehavior
	{
		bool IsActive { get; }

		void UpdateProgressBar(float progress);

		void DoFlyIn();

		void DoFlyOut();

		bool WaitFly();

		bool IsFlyedIn();

		bool IsFlyedOut();

		bool RunDone();

		void Reset();

		bool ResetDone();
	}
}
