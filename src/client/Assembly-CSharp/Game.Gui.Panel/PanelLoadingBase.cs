using Game.Core.Gui.Panel;
using Game.Gui.Panel.Interface;

namespace Game.Gui.Panel
{
	public abstract class PanelLoadingBase : PanelBase, ILoadingBehavior
	{
		protected bool isFlyedIn;

		protected bool isFlyedOut;

		protected bool isWaitingFly;

		public abstract void UpdateProgressBar(float progress);

		public abstract void DoFlyIn();

		public abstract void DoFlyOut();

		public abstract bool RunDone();

		public bool WaitFly()
		{
			return isWaitingFly;
		}

		public bool IsFlyedIn()
		{
			return isFlyedIn;
		}

		public bool IsFlyedOut()
		{
			return isFlyedOut;
		}

		public virtual void Reset()
		{
		}

		public virtual bool ResetDone()
		{
			return true;
		}

		public virtual void OnPreOpen()
		{
		}

		bool ILoadingBehavior.IsActive
		{
			get
			{
				return base.IsActive;
			}
		}
	}
}
