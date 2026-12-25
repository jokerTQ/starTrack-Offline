using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Shop;
using UnityEngine;

namespace Game.Gui.Component.AP
{
	public class UIItemOption : UIOptionBase
	{
		private const int AMOUNT_TEXT = 58;

		[SerializeField]
		private UIIntInput _input;

		[SerializeField]
		private UIBtn _previousBtn;

		[SerializeField]
		private UIBtn _nextBtn;

		private float _pressContineAddTime = 0.25f;

		private float _contineAddTime = 0.033f;

		private string Amount
		{
			get
			{
				if (RTDesignUtil.TextForm.HasRow(58))
				{
					string text = RTDesignUtil.TextForm.GetRow(58).Text;
					return string.Format(text, base.Item.Amount);
				}
				return base.Item.Amount.ToString();
			}
		}

		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
			_previousBtn.OnClickCB = ReduceItem;
			_previousBtn.OnPressCB = OnPreviousPress;
			_nextBtn.OnClickCB = IncreaseItem;
			_nextBtn.OnPressCB = OnNextPress;
			_input.OnSubmit = OnSubmit;
		}

		protected override void OnSetData()
		{
			SetValue(Amount);
			HasItem(base.Item.Amount > 0);
		}

		protected override void OnUse()
		{
			string text = (base.Item.Energy * _input.Value).ToString();
			ShowAskMsg(55, _input.Value.ToString(), base.Item.ItemName, text);
		}

		protected override void AskConfirm(UnitSettingOption[] obj)
		{
			SingletonBase<PlayerShop>.Instance.SendUseApItemCmd(base.Item.Id, _input.Value);
		}

		private void OnSubmit()
		{
			if (_input.Value < 1)
			{
				_input.Value = 1;
			}
			if (_input.Value > base.Item.Amount)
			{
				_input.Value = base.Item.Amount;
			}
		}

		private void OnPreviousPress(bool isPress)
		{
			if (isPress)
			{
				InvokeRepeating("ReduceItem", _pressContineAddTime, _contineAddTime);
			}
			else
			{
				CancelInvoke("ReduceItem");
			}
		}

		private void OnNextPress(bool isPress)
		{
			if (isPress)
			{
				InvokeRepeating("IncreaseItem", _pressContineAddTime, _contineAddTime);
			}
			else
			{
				CancelInvoke("IncreaseItem");
			}
		}

		private void IncreaseItem()
		{
			if (_input.Value < base.Item.Amount)
			{
				_input.Value++;
			}
		}

		private void ReduceItem()
		{
			if (_input.Value > 1)
			{
				_input.Value--;
			}
		}

		private void HasItem(bool value)
		{
			_useBtn.Active = value;
			_nextBtn.Active = value;
			_previousBtn.Active = value;
			_input.Active = value;
		}
	}
}
