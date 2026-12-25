using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Backpack;
using Game.Player.Common;
using Game.Player.Exploration;
using Game.Player.Level;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UnlockRelationInfo : MonoBehaviour
	{
		[SerializeField]
		private List<UISprite> _itemIcon;

		[SerializeField]
		private List<UILabel> _itemName;

		[SerializeField]
		private List<UILabel> _itemCount;

		[SerializeField]
		private UILabel _desc;

		[SerializeField]
		private UILabel _craftName;

		[SerializeField]
		private UISprite _unlockIcon;

		[SerializeField]
		private UIButton _unlockBtn;

		[SerializeField]
		private GameObject _craftTitleGroup;

		[SerializeField]
		private UILabel _level;

		[SerializeField]
		private UILabel _levelName;

		[SerializeField]
		private UILabel _descTitle;

		[SerializeField]
		private GameObject _craftDescObj;

		[SerializeField]
		private GameObject _giftDescObj;

		[SerializeField]
		private UISprite _giftIcon;

		[SerializeField]
		private UILabel _giftDesc;

		[SerializeField]
		private UILabel _giftName;

		[SerializeField]
		private GameObject _loading;

		[SerializeField]
		private UILabel _conditionWarn;

		private Level _levelData;

		private RoleData _role;

		private int _unlockAvg;

		private int _relationLevel;

		private void Awake()
		{
			UIEventListener.Get(_unlockBtn.gameObject).onClick = Unlcock;
		}

		private void OnEnable()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(15, RelationEventReceived);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(15, RelationEventReceived);
			}
		}

		public void SetRelationInfo(RoleData role, int relationLevel, Level levelData)
		{
			_role = role;
			_relationLevel = relationLevel;
			_levelData = levelData;
			ResetContent();
			if (!RTDesignUtil.FriendshipUnlockForm.UnlockLookUp.ContainsKey(role.RoleGroup))
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			List<R_DesignFriendshipUnlockRow> list = RTDesignUtil.FriendshipUnlockForm.UnlockLookUp[role.RoleGroup];
			if (list.Count < _relationLevel - 1)
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			if (levelData == null)
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			base.gameObject.SetGoActive(bActive: true);
			SetValue(list[_relationLevel - 1]);
		}

		private void ResetContent()
		{
			for (int i = 0; i < _itemIcon.Count; i++)
			{
				_itemCount[i].gameObject.SetGoActive(bActive: false);
				_itemIcon[i].gameObject.SetGoActive(bActive: false);
				_itemName[i].gameObject.SetGoActive(bActive: false);
			}
		}

		private void RelationEventReceived(RoleEvent evt)
		{
			ServerRelationEventArgs serverRelationEventArgs = evt.EventArgs as ServerRelationEventArgs;
			_loading.SetGoActive(bActive: false);
			if (serverRelationEventArgs.UnlockedRelationLevel != _relationLevel)
			{
				return;
			}
			if (serverRelationEventArgs.Success)
			{
				_unlockBtn.gameObject.SetGoActive(bActive: false);
				if (_unlockAvg > 0)
				{
					ExplorationPlayAvgEventArgs explorationPlayAvgEventArgs = new ExplorationPlayAvgEventArgs();
					explorationPlayAvgEventArgs.AvgId = _unlockAvg;
					SingletonBase<PlayerExploration>.Instance.Event.Dispatch(128, new ExplorationEvent(explorationPlayAvgEventArgs));
				}
				BR.GSceneMgr.ShowConfirmMsg(8602, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(1167, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void Unlcock(GameObject go)
		{
			_loading.SetGoActive(bActive: true);
			SingletonBase<PlayerRole>.Instance.UpgradeRelationLevel(_relationLevel, _role.uid);
		}

		private void SetValue(R_DesignFriendshipUnlockRow row)
		{
			int lv = _levelData.Lv;
			int xp = _levelData.Xp;
			int xpCap = _levelData.XpCap;
			_level.text = row.RelationLv.ToString();
			_levelName.text = CommonUtil.GetRelatioLevelName(row.RelationLv);
			if (row.RelationLv == lv)
			{
				_unlockAvg = row.AVGID;
			}
			Dictionary<int, int> costItems = SingletonBase<CostHandler>.Instance.GetCostItems(row.CostID);
			int num = 0;
			foreach (int key in costItems.Keys)
			{
				R_DesignItemRow row2 = RTDesignUtil.ItemForm.GetRow(key);
				_itemCount[num].gameObject.SetGoActive(bActive: true);
				_itemName[num].gameObject.SetGoActive(bActive: true);
				_itemIcon[num].gameObject.SetGoActive(bActive: true);
				_itemName[num].text = row2.ItemName;
				_itemCount[num].text = costItems[key].ToString();
				AtlasUtil.LoadAtlas(row2.Icon, _itemIcon[num]);
				int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(key);
				if (itemCount < costItems[key])
				{
					_itemName[num].color = Color.gray;
					_itemIcon[num].color = Color.gray;
					_itemCount[num].color = Color.red;
				}
				else
				{
					_itemName[num].color = Color.white;
					_itemIcon[num].color = Color.white;
					_itemCount[num].color = Color.white;
				}
				num++;
			}
			_craftDescObj.SetGoActive(bActive: true);
			_giftDescObj.SetGoActive(bActive: false);
			base.gameObject.SetGoActive(bActive: true);
			if (row.BonusType == 4)
			{
				_craftTitleGroup.gameObject.SetGoActive(bActive: false);
				_desc.text = CommonUtil.GetText(1166);
			}
			else if (row.BonusType == 1)
			{
				_descTitle.text = "Craft";
				_craftTitleGroup.gameObject.SetGoActive(bActive: true);
				R_DesignSkillRow row3 = RTDesignUtil.SkillForm.GetRow(row.Bonus);
				_craftName.text = row3.Name;
				_desc.text = $"{row3.Note1Str}\n{row3.Note2Str}";
			}
			else if (row.BonusType == 3)
			{
				R_DesignExploratorySkillRow row4 = RTDesignUtil.ExploratorySkillForm.GetRow(row.Bonus);
				_descTitle.text = "D-Craft";
				_craftTitleGroup.gameObject.SetGoActive(bActive: true);
				_craftName.text = CommonUtil.GetText(row4.Name);
				_desc.text = $"{CommonUtil.GetText(row4.Note)}";
			}
			else if (row.BonusType == 2)
			{
				_descTitle.text = "Craft";
				_craftTitleGroup.gameObject.SetGoActive(bActive: true);
				R_DesignSkillRow row5 = RTDesignUtil.SkillForm.GetRow(row.Bonus);
				_craftName.text = row5.Name;
				_desc.text = $"{row5.Note1Str}\n{row5.Note2Str}";
			}
			else if (row.BonusType == 5)
			{
				R_DesignItemRow row2 = RTDesignUtil.ItemForm.GetRow(row.Bonus);
				_craftDescObj.SetGoActive(bActive: false);
				_giftDescObj.SetGoActive(bActive: true);
				_giftDesc.text = row2.Note1 + string.Empty + row2.Note2;
				AtlasUtil.LoadAtlas(row2.Icon, _giftIcon);
				_giftName.text = row2.ItemName;
			}
			bool flag = lv > row.RelationLv;
			bool flag2 = SingletonBase<CostHandler>.Instance.IsResourceEnough(row.CostID);
			bool flag3 = lv == row.RelationLv;
			bool flag4 = xp == xpCap;
			bool flag5 = flag3 && flag4;
			_unlockBtn.gameObject.SetGoActive(!flag);
			_unlockBtn.isEnabled = !flag && flag2 && flag5;
			_unlockIcon.gameObject.SetGoActive(!flag);
			_conditionWarn.gameObject.SetGoActive(!flag && (!flag2 || !flag5));
			if (flag || (flag2 && flag5))
			{
				_conditionWarn.text = string.Empty;
			}
			else if (!flag2)
			{
				_conditionWarn.text = CommonUtil.GetText(1169);
			}
			else if (!flag5)
			{
				_conditionWarn.text = CommonUtil.GetText(1168);
			}
		}
	}
}
