using System;
using Game.Common;

namespace Game.Gui.Component.Common
{
	public class ButtonUnit : UIClickBase, IElementUnit
	{
		private Action<UnitSettingOption[]> _clickAction;

		private TweenUnit _tweenUnit;

		private UnitSetting _setting;

		private ElementCtrlHolder _holder;

		private bool _ignoreEnd;

		public void Launch(UnitSetting setting)
		{
			_setting = setting;
			_clickAction = setting.cb;
			if (!setting.HasArgs())
			{
				return;
			}
			for (int i = 0; i < setting.args.Length; i++)
			{
				UnitSettingOption unitSettingOption = setting.args[i];
				if (unitSettingOption.key == "ignore_end")
				{
					_ignoreEnd = true;
				}
			}
		}

		public void Close(UnitSetting setting)
		{
			_setting = null;
		}

		public void Init(ElementCtrlHolder holder)
		{
			_holder = holder;
			_tweenUnit = GetComponent<TweenUnit>();
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			ButtonClicked();
		}

		protected override void OnRightClick(bool isHeavy)
		{
			ButtonClicked();
		}

		protected override void OnDestroy()
		{
			_clickAction = null;
			_tweenUnit = null;
			_setting = null;
			_holder = null;
			base.OnDestroy();
		}

		private void OnTweenUnitComplete()
		{
			_holder.End(forward: false, HandleClick);
		}

		private void HandleClick()
		{
			if (_clickAction != null)
			{
				_clickAction(_setting.args);
			}
		}

		protected override void OnClickDisable()
		{
			_clickAction = null;
		}

		private bool CheckClickCondition(UnitSettingOption[] args)
		{
			foreach (UnitSettingOption unitSettingOption in args)
			{
				if (unitSettingOption.key == "click_condition")
				{
					UnitSettingOption.ClickCondition clickCondition = (UnitSettingOption.ClickCondition)unitSettingOption.value;
					if (!clickCondition())
					{
						return false;
					}
				}
			}
			return true;
		}

		private void ButtonClicked()
		{
			UnitSettingOption[] array = ((!_setting.HasArgs()) ? null : _setting.args);
			if (array == null || CheckClickCondition(array))
			{
				if (_ignoreEnd)
				{
					HandleClick();
				}
				else if (_tweenUnit != null)
				{
					TweenUnit tweenUnit = _tweenUnit;
					tweenUnit.OnOutFinish = (Action)Delegate.Combine(tweenUnit.OnOutFinish, new Action(OnTweenUnitComplete));
					_tweenUnit.PlayOut();
				}
				else
				{
					OnTweenUnitComplete();
				}
			}
		}
	}
}
