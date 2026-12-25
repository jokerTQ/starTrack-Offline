using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Level;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Giving
{
	public class UIGivingCraftInfo : MonoBehaviour
	{
		[SerializeField]
		private GameObject _goFriendshipMax;

		[SerializeField]
		private GameObject _goCraftInfo;

		[SerializeField]
		private UILabel _lbCraftName;

		[SerializeField]
		private UILabel _lbCraftLevel;

		[SerializeField]
		private UILabel _lbCraftDescription;

		[SerializeField]
		private UILabel _lbCraftAbilities;

		[SerializeField]
		private UISprite _spCraftType;

		[SerializeField]
		private UIToggle _switch;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UILabel _lbCraftAbilityItem;

		public Color availableCraftColor;

		public Color unavailableCraftColor;

		private readonly string _EMPTY_CONTENT = "---";

		private RoleData _role;

		private List<UILabel> _lbCraftAbilityItemList;

		private void Awake()
		{
			_switch.onChange.Add(new EventDelegate(OnSwitchChanged));
		}

		public void SetRole(RoleData role)
		{
			_role = role;
			RefreshInfo();
		}

		private void OnSwitchChanged()
		{
			RefreshInfo();
		}

		private void RefreshInfo()
		{
			if (_role == null)
			{
				Log.Warn("Invalid role data");
				ClearCraftInfo();
				return;
			}
			Level relationshipLevelData = SingletonBase<PlayerRole>.Instance.GetRelationshipLevelData(_role.uid);
			int num = relationshipLevelData?.Lv ?? 0;
			bool flag = relationshipLevelData == null || relationshipLevelData.Lv == relationshipLevelData.LvMax;
			_goFriendshipMax.SetGoActive(flag);
			_goCraftInfo.SetGoActive(!flag);
			if (flag)
			{
				return;
			}
			if (!RTDesignUtil.FriendshipUnlockForm.UnlockLookUp.ContainsKey(_role.RoleGroup))
			{
				ClearCraftInfo();
				return;
			}
			List<R_DesignFriendshipUnlockRow> list = RTDesignUtil.FriendshipUnlockForm.UnlockLookUp[_role.RoleGroup];
			R_DesignFriendshipUnlockRow r_DesignFriendshipUnlockRow = default(R_DesignFriendshipUnlockRow);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].RelationLv == num)
				{
					r_DesignFriendshipUnlockRow = list[i];
					break;
				}
			}
			if (!r_DesignFriendshipUnlockRow.IsAvailable())
			{
				ClearCraftInfo();
				return;
			}
			int roleCurrentCraftLevel = GetRoleCurrentCraftLevel(r_DesignFriendshipUnlockRow.ReplaceCraftGroup);
			int craftID = ((!_switch.value) ? GetCraftID(r_DesignFriendshipUnlockRow.ReplaceCraftGroup, roleCurrentCraftLevel) : GetCraftID(r_DesignFriendshipUnlockRow.Bonus, roleCurrentCraftLevel));
			ShowCraftInfo(craftID);
		}

		private static int SkillRowCompare(R_DesignSkillRow xRow, R_DesignSkillRow yRow)
		{
			if (xRow.SkillLV > yRow.SkillLV)
			{
				return -1;
			}
			if (xRow.SkillLV == yRow.SkillLV)
			{
				return xRow.Id.CompareTo(yRow.Id);
			}
			return 1;
		}

		private void ShowCraftInfo(int craftID)
		{
			if (!RTDesignUtil.SkillForm.HasRow(craftID))
			{
				ClearCraftInfo();
				return;
			}
			R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(craftID);
			_lbCraftName.text = row.Name;
			_lbCraftLevel.text = $"{row.SkillLV}/{RTDesignUtil.SkillForm.GetMaximumLevelInGroupBySkillID(craftID)}";
			_lbCraftDescription.text = $"{row.Note1Str}";
			ResetCraftAbilityItemList();
			List<R_DesignSkillRow> list = new List<R_DesignSkillRow>();
			for (int i = 1; i < RTDesignUtil.SkillForm.SkillGroupList[row.SkillGroup].Count; i++)
			{
				list.Add(RTDesignUtil.SkillForm.SkillGroupList[row.SkillGroup][i]);
			}
			list.Sort(SkillRowCompare);
			for (int j = 1; j < list.Count; j++)
			{
				GameObject gameObject = _grid.gameObject.AddChild(_lbCraftAbilityItem.gameObject);
				gameObject.SetGoActive(bActive: true);
				UILabel component = gameObject.GetComponent<UILabel>();
				component.text = $"{list[j].Note3Str}";
				component.color = ((list[j].SkillLV > row.SkillLV) ? unavailableCraftColor : availableCraftColor);
				_lbCraftAbilityItemList.Add(component);
			}
			_spCraftType.gameObject.SetGoActive(bActive: true);
			_spCraftType.spriteName = row.Icon;
			_grid.Reposition();
			_scrollView.ResetPosition();
		}

		private void ResetCraftAbilityItemList()
		{
			if (_lbCraftAbilityItemList != null)
			{
				for (int i = 0; i < _lbCraftAbilityItemList.Count; i++)
				{
					_lbCraftAbilityItemList[i].gameObject.SetGoActive(bActive: false);
					Object.Destroy(_lbCraftAbilityItemList[i].gameObject);
				}
			}
			_lbCraftAbilityItemList = new List<UILabel>();
		}

		private int GetRoleCurrentCraftLevel(int craftGroup)
		{
			if (_role == null)
			{
				return 0;
			}
			if (_role.crafts == null)
			{
				return 0;
			}
			R_DesignSkillForm skillForm = RTDesignUtil.SkillForm;
			for (int i = 0; i < _role.crafts.Count; i++)
			{
				if (skillForm.HasRow(_role.crafts[i]))
				{
					R_DesignSkillRow row = skillForm.GetRow(_role.crafts[i]);
					if (row.SkillGroup == craftGroup)
					{
						return row.SkillLV;
					}
				}
			}
			return 0;
		}

		private int GetCraftID(int craftGroup, int craftLevel)
		{
			R_DesignSkillForm skillForm = RTDesignUtil.SkillForm;
			if (!skillForm.SkillGroupList.ContainsKey(craftGroup))
			{
				return 0;
			}
			for (int i = 0; i < skillForm.SkillGroupList[craftGroup].Count; i++)
			{
				if (skillForm.SkillGroupList[craftGroup][i].SkillLV == craftLevel)
				{
					return skillForm.SkillGroupList[craftGroup][i].Id;
				}
			}
			return 0;
		}

		private void ClearCraftInfo()
		{
			_lbCraftName.text = _EMPTY_CONTENT;
			_lbCraftLevel.text = _EMPTY_CONTENT;
			_lbCraftDescription.text = _EMPTY_CONTENT;
			ResetCraftAbilityItemList();
			_spCraftType.gameObject.SetGoActive(bActive: false);
		}
	}
}
