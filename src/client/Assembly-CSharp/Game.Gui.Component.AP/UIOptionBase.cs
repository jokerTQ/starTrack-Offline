using Game.Common;
using Game.Core.Common;
using Game.Player.Energy;
using UnityEngine;

namespace Game.Gui.Component.AP
{
	public abstract class UIOptionBase : MonoBehaviour
	{
		[SerializeField]
		private int _itemId;

		[SerializeField]
		private UILabel _nameLabel;

		[SerializeField]
		private UILabel _noteLabel;

		[SerializeField]
		private UILabel _valueLabel;

		[SerializeField]
		protected Color _enoughColor = Color.white;

		[SerializeField]
		protected Color _notEnoughColor = Color.red;

		[SerializeField]
		protected UIBtn _useBtn;

		protected ApItem Item { get; private set; }

		protected bool ApFull => SingletonBase<PlayerEnergy>.Instance.GetEnergy(EnergyType.Action) >= EnergyDefine.GetEnergyCapMax(EnergyType.Action);

		protected virtual Color ValueColor => (Item.Amount > 0) ? _enoughColor : _notEnoughColor;

		public int ItemID => _itemId;

		public void SetData(ApItem item)
		{
			if (item != null)
			{
				Item = item;
				SetName(Item.ItemName);
				SetNote(Item.Note1);
				OnSetData();
			}
		}

		private void Awake()
		{
			OnAwake();
		}

		private void Start()
		{
			_useBtn.OnClickCB = Use;
			OnStart();
		}

		private void OnDestroy()
		{
			Item = null;
		}

		protected abstract void OnAwake();

		protected abstract void OnStart();

		protected abstract void OnSetData();

		protected abstract void OnUse();

		protected virtual void AskConfirm(UnitSettingOption[] obj)
		{
		}

		protected virtual void AskCancel(UnitSettingOption[] obj)
		{
		}

		private void Use()
		{
			if (ApFull)
			{
				BR.GSceneMgr.ShowConfirmMsg(57, null);
			}
			else
			{
				OnUse();
			}
		}

		protected void SetName(string name)
		{
			if ((bool)_nameLabel)
			{
				_nameLabel.text = name;
			}
		}

		protected void SetNote(string note)
		{
			if ((bool)_noteLabel)
			{
				_noteLabel.text = note;
			}
		}

		protected void SetValue(string value)
		{
			if ((bool)_valueLabel)
			{
				_valueLabel.text = value;
				_valueLabel.color = ValueColor;
			}
		}

		protected void ShowAskMsg(int content, params string[] args)
		{
			UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(args);
			BR.GSceneMgr.ShowConfirmCacelMsg(content, 13, 14, AskConfirm, AskCancel, unitSettingOption);
		}
	}
}
