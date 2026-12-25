#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Dungeon2;
using Game.Battle.Skill;
using Game.Common;
using Game.Core.Common;
using Game.Core.Scene;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.Remote;
using Game.Gui.Component.Common.SelectMenu;
using Game.Gui.Component.Dungeon.Backpack;
using Game.Gui.Component.Dungeon.Team;
using Game.Player.Battle;
using Game.Player.Dungeon;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Skill
{
	public class DungeonSkillMenu : UISelectMenuBase
	{
		private const int _CELL_AMOUNT = 4;

		private const string _PAGE_PRE_NAME = "cell_";

		[SerializeField]
		private ItemOperatMenu _itemOperatMenu;

		[SerializeField]
		private DungeonTeamTargetSelectMenu _targetSelectMenu;

		[SerializeField]
		private UILabel _quantity;

		[SerializeField]
		private UIToggle _firstToggle;

		[SerializeField]
		private UIRemoteCtrl _uiRemoteCtrl;

		[SerializeField]
		private UIRemoteCtrl _tabUiRemoteCtrl;

		private SkillInfo _skillInfo;

		private RoleData _caster;

		private List<RoleData> _roleList;

		private bool _isUsingItem;

		private bool _tryResetListPos;

		[SerializeField]
		private UIPageFlip _pageFlip;

		[SerializeField]
		private RoleDataToolBar _toolBar;

		private int _maxPage;

		private Dictionary<int, List<RoleData>> _pageCache;

		public void OnHoverOut()
		{
			_msg.text = string.Empty;
		}

		protected override void OnAwake()
		{
			_toolBar.OnClick = OnToolBarItemClick;
			_pageFlip.AddCallBack(OnPageUpdate);
			_itemOperatMenu.CacelCb = Reset;
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
			if (_tryResetListPos)
			{
				_tryResetListPos = false;
				ResetScrollPosition();
			}
		}

		protected override void OnClick(UISelectButton btn)
		{
			DungeonSkillMenuBtn dungeonSkillMenuBtn = btn as DungeonSkillMenuBtn;
			if (!(dungeonSkillMenuBtn == null))
			{
				_itemOperatMenu.Hide();
				_skillInfo = dungeonSkillMenuBtn.SkillInfo;
				ItemOperatButton itemOperatButton = _itemOperatMenu.AddButton(CommonUtil.GetText(15));
				itemOperatButton.gameObject.SetActive(value: true);
				itemOperatButton.OnClickCB = OnClickSkillBtn;
				ResetUiRemoteCtrl(itemOperatButton);
				SetItemOperatBtnPos(dungeonSkillMenuBtn);
				_itemOperatMenu.Show();
			}
		}

		protected override void OnHover(UISelectButton btn, bool isOver)
		{
			DungeonSkillMenuBtn dungeonSkillMenuBtn = btn as DungeonSkillMenuBtn;
			_msg.text = dungeonSkillMenuBtn.Info;
		}

		protected override void OnShow(object obj)
		{
			PlayerDungeon.AddListener(22, OnReplyUseSkill);
			_roleList = SingletonBase<PlayerRole>.Instance.TransTeamToList(SingletonBase<PlayerBattle>.Instance.TeamRoles);
			ResetToFirst(_roleList);
			_targetSelectMenu.ItemAmount.gameObject.SetActive(value: false);
			UpdatePage();
			_tryResetListPos = true;
			base.gameObject.SetActive(value: true);
			BR.GPanelMgr.PushReturnEvent(OnCancelClick, this);
			SingletonBase<DungeonManager>.Instance.ShowSettingPanel(show: false);
		}

		protected override void OnHide()
		{
			PlayerDungeon.RemoveListener(22, OnReplyUseSkill);
			_itemOperatMenu.Hide();
			ClearSelectBtn();
			if (_pageFlip.Page != 0)
			{
				_pageFlip.ToFirstPage();
			}
			_toolBar.Clear();
			_caster = null;
			_skillInfo = null;
			_firstToggle.value = true;
			base.gameObject.SetActive(value: false);
			SingletonBase<DungeonManager>.Instance.ShowSettingPanel(show: true);
		}

		private void OnDisable()
		{
			_isUsingItem = false;
		}

		private void OnDestroy()
		{
		}

		private void OnCancelClick()
		{
			Reset();
			Hide();
		}

		private void Reset()
		{
			_skillInfo = null;
			ResetTabIndex();
		}

		private void OnClickSkillBtn()
		{
			_itemOperatMenu.Hide();
			_targetSelectMenu.Show();
			_targetSelectMenu.OnClickTarget = OnTargetClick;
		}

		private void OnReplyUseSkill(PlayerDungeonEvent obj)
		{
			_isUsingItem = false;
			UpdateQuantity();
		}

		private void OnTargetClick(DungeonTeamTargetSelectItem target)
		{
			try
			{
				if (!_isUsingItem && CheckIsNotEnemy())
				{
					if (EnergyEnough())
					{
						_isUsingItem = true;
						SingletonBase<PlayerDungeon>.Instance.UseSkill(_skillInfo.ID, _caster.uid, GetCastees(target.Data));
					}
					else
					{
						SingletonBase<SceneManager>.Instance.ShowConfirmMsg(16, null);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error("select target error: {0}", ex.Message);
			}
		}

		private bool CheckIsNotEnemy()
		{
			return !_skillInfo.TargetInfo.CastEnemy;
		}

		private bool CheckIsRangeSkill()
		{
			return _skillInfo.TargetInfo.Area != EnArea.Single;
		}

		private bool EnergyEnough()
		{
			if (GetRoleExpendType() >= _skillInfo.CostDungeon)
			{
				return true;
			}
			return false;
		}

		private int GetRoleExpendType()
		{
			return _caster.Ep;
		}

		private bool IsDungeonSkill(SkillInfo info)
		{
			return info.CostDungeon > 0 && !info.TargetInfo.CastEnemy;
		}

		private void CreateSkillItem(List<int> list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				SkillInfo skillInfo = RTDesignUtil.SkillForm.GetSkillInfo(list[i]);
				skillInfo.SetSkillInfoEffect(_caster.GetSkillInfoEffect());
				if (IsDungeonSkill(skillInfo))
				{
					DungeonSkillMenuBtn dungeonSkillMenuBtn = (DungeonSkillMenuBtn)CreateBtn(-_selectBtns.Count * _space);
					dungeonSkillMenuBtn.SetData(skillInfo);
				}
			}
			ResetScrollPosition();
		}

		private List<string> GetCastees(RoleData data)
		{
			if (!CheckIsRangeSkill())
			{
				List<string> list = new List<string>();
				list.Add(data.uid);
				return list;
			}
			List<string> uids = new List<string>();
			_roleList.ForEach(delegate(RoleData role)
			{
				uids.Add(role.uid);
			});
			return uids;
		}

		private void UpdateMenu()
		{
			ClearSelectBtn();
			Log.Debug("caster :{0}", _caster.uid);
			CreateSkillItem(_caster.arts);
			UpdateQuantity();
		}

		private void UpdateQuantity()
		{
			RoleData caster = _caster;
			int ep = caster.Ep;
			int maxEp = caster.MaxEp;
			_quantity.text = $"{ep}/{maxEp}";
		}

		private void ResetToFirst(List<RoleData> roleData)
		{
			_caster = roleData[0];
			UpdateMenu();
		}

		private void UpdatePage()
		{
			_firstToggle.value = true;
			_pageFlip.ResetPageTexts(GetPageList());
			_pageCache = CreatePageMap(_pageFlip.PageCount);
			_pageFlip.Active = _pageFlip.PageCount > 1;
			UpdateToolBar();
		}

		private List<string> GetPageList()
		{
			if (_roleList == null)
			{
				return new List<string>();
			}
			List<string> list = new List<string>();
			int num = (int)Mathf.Ceil((float)_roleList.Count / 4f);
			for (int i = 0; i < num; i++)
			{
				list.Add(string.Format("{0}{1}", "cell_", i));
			}
			return list;
		}

		private Dictionary<int, List<RoleData>> CreatePageMap(int maxPage)
		{
			Dictionary<int, List<RoleData>> dictionary = new Dictionary<int, List<RoleData>>();
			int count = _roleList.Count;
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < maxPage; i++)
			{
				list = new List<RoleData>();
				for (int j = 0; j < 4; j++)
				{
					int num = i * 4 + j;
					if (num >= count)
					{
						list.Add(null);
						continue;
					}
					RoleData roleData = _roleList[num];
					Log.Debug("page:{0}, uid:{1}", i, roleData.uid);
					list.Add(roleData);
				}
				dictionary[i] = list;
			}
			return dictionary;
		}

		private void OnPageUpdate()
		{
			UpdatePage();
			UpdateMenu();
		}

		private void UpdateToolBar()
		{
			List<RoleData> list = _pageCache[_pageFlip.Page];
			_toolBar.UpdateToolBar(list);
			ResetToFirst(list);
		}

		private void OnToolBarItemClick(RoleData data)
		{
			if (data != null)
			{
				_caster = data;
				ClearSelectBtn();
				_itemOperatMenu.Hide();
				UpdateMenu();
			}
		}

		private void ResetUiRemoteCtrl(ItemOperatButton button)
		{
		}

		private void ResetTabIndex()
		{
		}

		private void SetItemOperatBtnPos(DungeonSkillMenuBtn skillbtn)
		{
			if ((bool)skillbtn.Anchor)
			{
				Vector3 position = skillbtn.Anchor.transform.position;
				_itemOperatMenu.SetPosition(position);
			}
		}
	}
}
