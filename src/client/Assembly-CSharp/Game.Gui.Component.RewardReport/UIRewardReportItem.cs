using Game.Common;
using Game.Design;
using Game.Player.Currency;
using Game.Player.Energy;
using Game.Player.Level;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.RewardReport
{
	public class UIRewardReportItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel _lbName;

		[SerializeField]
		private UILabel _lbAmount;

		[SerializeField]
		private UISprite _spIcon;

		private string NOMAL_COLOR_CODE = "392514";

		private string BONUS_COLOR_CODE = "E63F00";

		private RewardReportItemType _type;

		private int _id;

		private int _amount;

		private float _amountRate;

		private RewardReportItemType _changedType;

		public void SetInfo(RewardReportItemType type, int id, int amount, float amountRate = 1f, RewardReportItemType changedType = RewardReportItemType.nullItem)
		{
			_type = type;
			_id = id;
			_amount = amount;
			_amountRate = amountRate;
			_changedType = changedType;
			ShowInfo();
		}

		public void Clear()
		{
			_lbName.text = string.Empty;
			_lbAmount.text = string.Empty;
			_spIcon.spriteName = string.Empty;
			_spIcon.atlas = null;
		}

		private void ShowInfo()
		{
			SetReportItemName();
			SetReportItemAmount();
			SetReportItemSprite();
		}

		private void SetReportItemName()
		{
			string text = string.Empty;
			if (_type == RewardReportItemType.Level)
			{
				text = LevelUtil.GetLevelName((LevelType)_id);
			}
			else if (_type == RewardReportItemType.Role)
			{
				if (RTDesignUtil.RoleForm.HasRow(_id))
				{
					text = RTDesignUtil.RoleForm.GetRow(_id).Name;
				}
				else
				{
					Log.Warn("Invalid role ID {0}", _id);
				}
			}
			else if (_type == RewardReportItemType.Item)
			{
				if (RTDesignUtil.ItemForm.HasRow(_id))
				{
					text = RTDesignUtil.ItemForm.GetRow(_id).ItemName;
				}
				else
				{
					Log.Warn("Invalid item ID {0}", _id);
				}
			}
			else if (_type == RewardReportItemType.Currency)
			{
				text = CommonUtil.GetCurrencyTextString((CurrencyType)_id);
			}
			else if (_type == RewardReportItemType.Energy)
			{
				text = EnergyUtil.GetEnergyName((EnergyType)_id);
			}
			else
			{
				Log.Warn("Invalid reward type to get reward name", _type);
			}
			_lbName.text = text;
		}

		private void SetReportItemAmount()
		{
			_lbAmount.text = _amount.ToString();
			if (_type == RewardReportItemType.Level && _amountRate != 1f)
			{
				if (_changedType == RewardReportItemType.Level)
				{
					_lbAmount.color = Color.white;
					_lbAmount.text = $"[{NOMAL_COLOR_CODE}]{_amount}[-][{BONUS_COLOR_CODE}] X {_amountRate}[-]";
				}
				else
				{
					_lbAmount.text = $"[FFFFFF]{_amount}[-][{BONUS_COLOR_CODE}] X {_amountRate}[-]";
				}
			}
		}

		private void SetReportItemSprite()
		{
			int spriteRowID = 0;
			if (_type == RewardReportItemType.Level)
			{
				spriteRowID = LevelUtil.GetLevelSpriteID((LevelType)_id);
			}
			else if (_type == RewardReportItemType.Role)
			{
				spriteRowID = 96;
			}
			else if (_type == RewardReportItemType.Item)
			{
				if (RTDesignUtil.ItemForm.HasRow(_id))
				{
					spriteRowID = RTDesignUtil.ItemForm.GetRow(_id).Icon;
				}
				else
				{
					Log.Warn("Invalid item ID {0}", _id);
				}
			}
			else if (_type == RewardReportItemType.Currency)
			{
				spriteRowID = CurrencyUtil.GetCurrencySpriteID((CurrencyType)_id);
			}
			else if (_type == RewardReportItemType.Energy)
			{
				spriteRowID = EnergyUtil.GetEnergySpriteID((EnergyType)_id);
			}
			else
			{
				Log.Warn("Invalid reward type to get reward sprite ID", _type);
			}
			AtlasUtil.LoadAtlas(spriteRowID, _spIcon, LoadAtlasOptions.MakePixelPerfect, null, 24);
		}
	}
}
