using System;
using System.Collections.Generic;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Battle.Common;
using Game.Gui.Component.Common.SelectMenu;
using Game.Player.Battle;
using Game.Player.Role;
using Game.Player.StarPlate;
using UnityEngine;

namespace Game.Gui.Component.Battle.SelectMenu.Skill
{
	public class UISkillMenu : UISelectMenuBase
	{
		private const string STAR_PLATE_BUFF_SKILL_COLOR = "[00bb00]";

		[SerializeField]
		private UISelectMenuCtrl _menuCtrl;

		[SerializeField]
		private List<UIGroupButton> _group;

		[SerializeField]
		private UITargetCheck _uiTargetCheck;

		private UIGroupButton _currGroupBtn;

		private Dictionary<EnSubType, List<SkillInfo>> _groupDic = new Dictionary<EnSubType, List<SkillInfo>>(EnSubTypeComparer.CommInst);

		private BattleUnit _unit;

		private UIGroupButton _lastBtn;

		private UISelectButton _lockTargetBtn;

		public Action<SkillInfo> OnClickCB { get; set; }

		public Action<SkillInfo, bool> OnHoverCB { get; set; }

		public Action OnCancel { get; set; }

		public void SwitchSubMenu(EnSubType type)
		{
			for (int i = 0; i < _group.Count; i++)
			{
				if (_group[i].SubGroup == type && _group[i] != _currGroupBtn)
				{
					OnGroupClick(_group[i]);
					break;
				}
			}
		}

		protected override void OnShow(object obj)
		{
			_menuCtrl.OnClickCB = OnCancel;
			_menuCtrl.PlayIn();
			BattleUnit battleUnit = (BattleUnit)obj;
			if (_unit != battleUnit)
			{
				_lastBtn = _group[0];
			}
			_unit = battleUnit;
			List<SkillInfo> skills = _unit.Property.Skills;
			for (int i = 0; i < skills.Count; i++)
			{
				if (!skills[i].IsHideInBattle && _groupDic.ContainsKey(skills[i].SubType))
				{
					_groupDic[skills[i].SubType].Add(skills[i]);
				}
			}
			OnGroupClick(_lastBtn);
		}

		protected override void OnHide()
		{
			_uiTargetCheck.OnHide();
			_menuCtrl.OnClickCB = null;
			_menuCtrl.PlayOut();
			_currGroupBtn = null;
			for (int i = 0; i < _group.Count; i++)
			{
				_groupDic[_group[i].SubGroup].Clear();
			}
		}

		protected override void OnAwake()
		{
			for (int i = 0; i < _group.Count; i++)
			{
				_group[i].OnClickCB = OnGroupClick;
				_groupDic.Add(_group[i].SubGroup, new List<SkillInfo>());
			}
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnClick(UISelectButton btn)
		{
			if (_lockTargetBtn == null)
			{
				ShowInfo(btn);
			}
			if (btn != _lockTargetBtn)
			{
				UISkillButton uISkillButton = (UISkillButton)_lockTargetBtn;
				OnHoverCB(uISkillButton.SkillInfo, arg2: false);
				uISkillButton.SetHightLight(isShow: false);
				ShowInfo(btn);
			}
			if (!_lockTargetBtn.IsActive)
			{
				_uiTargetCheck.OnHide();
				return;
			}
			_uiTargetCheck.OnShow();
			_uiTargetCheck.AddClick(CheckBtnType.confirm, ConfirmSelect);
			_uiTargetCheck.AddClick(CheckBtnType.cancel, CancelSelect);
		}

		protected override void OnHover(UISelectButton btn, bool isOver)
		{
		}

		private void OnGroupClick(UIGroupButton btn)
		{
			_lastBtn = btn;
			for (int i = 0; i < _group.Count; i++)
			{
				_group[i].SetMain(isMain: false);
			}
			btn.SetMain(isMain: true);
			if (_currGroupBtn != btn)
			{
				_currGroupBtn = btn;
				UpDateMenu(_groupDic[btn.SubGroup]);
			}
		}

		private void UpDateMenu(List<SkillInfo> infos)
		{
			ClearSelectBtn();
			for (int i = 0; i < infos.Count; i++)
			{
				UISelectButton uISelectButton = CreateBtn(base.StartPos - i * _space);
				UISkillButton uISkillButton = (UISkillButton)uISelectButton;
				uISkillButton.SetBattleUnit(_unit);
				uISkillButton.SetSkillInfo(infos[i]);
				uISkillButton.IsActive = CheckCostEnough(infos[i]);
				ClearInfo();
			}
			UISkillButton btn = null;
			if (_selectBtns.Count > 0)
			{
				btn = (UISkillButton)_selectBtns[0];
			}
			OnHover(btn, isOver: false);
		}

		private void ClearInfo()
		{
			_msg.text = string.Empty;
		}

		private bool CheckCostEnough(SkillInfo info)
		{
			if (SingletonBase<PlayerBattle>.Instance.IsUnlimited)
			{
				return true;
			}
			BattleRoleProperty property = _unit.Property;
			if (info.Expend == EnExpend.HP)
			{
				return CalcRemainingProperty(info, property.Hp, property.MaxHp) > 0;
			}
			if (info.Expend == EnExpend.EP)
			{
				return CalcRemainingProperty(info, property.Ep, property.MaxEp) >= 0;
			}
			if (info.Expend == EnExpend.CP)
			{
				if (info.SubType == EnSubType.SCraft)
				{
					return property.Cp >= 100f;
				}
				return CalcRemainingProperty(info, property.Cp, property.MaxCp) >= 0;
			}
			return false;
		}

		private int CalcRemainingProperty(SkillInfo info, float property, float maxProperty)
		{
			if (info.CostType == EnCostType.Value)
			{
				return (int)(property - (float)info.Cost);
			}
			if (info.CostType == EnCostType.NowValuePercent)
			{
				return (int)(property - property * (float)info.Cost / 100f);
			}
			if (info.CostType == EnCostType.MaxValuePercent)
			{
				return (int)(property - maxProperty * (float)info.Cost / 100f);
			}
			return 0;
		}

		private void ShowInfo(UISelectButton btn)
		{
			UISkillButton uISkillButton = (UISkillButton)btn;
			if (uISkillButton == null)
			{
				_msg.text = string.Empty;
				return;
			}
			_msg.text = $"{uISkillButton.SkillInfo.Note1}\n{uISkillButton.SkillInfo.Note2}";
			RoleData data = _unit.Property.Data;
			StarPlateData starPlateData = SingletonBase<PlayerStarPlate>.Instance.SafeGetStarPlateData(data);
			List<LevelSkillData> maxLvLevelSkillDataList = starPlateData.GetMaxLvLevelSkillDataList(data);
			for (int i = 0; i < maxLvLevelSkillDataList.Count; i++)
			{
				LevelSkillData levelSkillData = maxLvLevelSkillDataList[i];
				if (levelSkillData.skillGroup == uISkillButton.SkillInfo.SkillGroup)
				{
					_msg.text = string.Format("{0}\n{1}{2}[-]", _msg.text, "[00bb00]", levelSkillData.GetSkillNote());
				}
			}
			if (uISkillButton.SkillInfo != null && OnHoverCB != null)
			{
				_lockTargetBtn = btn;
				OnHoverCB(uISkillButton.SkillInfo, arg2: true);
				uISkillButton.SetHightLight(isShow: true);
			}
		}

		private void RevertInfo()
		{
			_msg.text = string.Empty;
		}

		private void ConfirmSelect()
		{
			_uiTargetCheck.OnHide();
			UISkillButton uISkillButton = (UISkillButton)_lockTargetBtn;
			if (_lockTargetBtn != null)
			{
				uISkillButton.SetHightLight(isShow: false);
			}
			if (OnClickCB != null)
			{
				OnClickCB(uISkillButton.SkillInfo);
				uISkillButton.SetHightLight(isShow: false);
			}
		}

		private void CancelSelect()
		{
			_uiTargetCheck.OnHide();
			UISkillButton uISkillButton = (UISkillButton)_lockTargetBtn;
			if (_lockTargetBtn != null)
			{
				uISkillButton.SetHightLight(isShow: false);
				_lockTargetBtn = null;
				RevertInfo();
			}
		}
	}
}
