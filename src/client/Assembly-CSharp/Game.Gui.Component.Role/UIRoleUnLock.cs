using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleUnLock : UIRoleBase
	{
		[SerializeField]
		private UISprite _toggleTarget;

		[SerializeField]
		private UISprite _lock;

		[SerializeField]
		private UILabel _label;

		public override int Flag => 16384;

		protected override void OnSetData()
		{
			if (base.Data == null)
			{
				SetLock(0f);
				SetToggleTarget(0f);
				SetLabel(string.Empty);
			}
			else
			{
				SetLock((!(base.Data.UnLockText == string.Empty)) ? 1 : 0);
				SetToggleTarget((base.Data.UnLockText == string.Empty) ? 1 : 0);
				SetLabel(base.Data.UnLockText);
			}
		}

		private void SetLock(float value)
		{
			if ((bool)_lock)
			{
				_lock.alpha = value;
			}
		}

		private void SetToggleTarget(float value)
		{
			if ((bool)_toggleTarget)
			{
				_toggleTarget.alpha = value;
			}
		}

		private void SetLabel(string value)
		{
			if ((bool)_label)
			{
				_label.text = value;
			}
		}
	}
}
