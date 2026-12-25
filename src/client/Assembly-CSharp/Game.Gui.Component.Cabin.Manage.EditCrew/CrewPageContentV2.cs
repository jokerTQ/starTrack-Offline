using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.AirshipSimulation.Bonus;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Cabin.Components;
using Game.Gui.Component.Common;
using Game.Gui.Component.PanelFormation;
using Game.Gui.Event;
using Game.Gui.Panel;
using Game.Player.Airship;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.EditCrew
{
	public class CrewPageContentV2 : UIPageContentBase
	{
		private const int MAX_ITEM_PER_PAGE = 15;

		[SerializeField]
		private RoleSorting roleSorter;

		[SerializeField]
		private UIMemberItem[] memberItems;

		[SerializeField]
		private UIHoveringMemberInfo hovringInfo;

		[SerializeField]
		private UIMemberSlotCtrl uiMemberSlotCtrl;

		[SerializeField]
		private GameObject _showItemHighlight;

		private Dictionary<int, List<RoleData>> memberGroupDic = new Dictionary<int, List<RoleData>>();

		private List<RoleData> curRoleDatas;

		private Dictionary<RoleData, float> _rolePriority;

		private SortType sortType = SortType.Custom;

		private UIMemberItem _showMemberItem;

		private bool enableShowBonus;

		private CabinDataInfo curCabinDataInfo;

		private bool _isDragStart;

		private Action<GameObject> _onClickEditCrewCB;

		public bool EnableShowBonus
		{
			get
			{
				return enableShowBonus;
			}
			set
			{
				enableShowBonus = value;
			}
		}

		public void Init()
		{
			hovringInfo.Init();
			for (int i = 0; i < memberItems.Length; i++)
			{
				memberItems[i].RoleIcon.displayType = DisplayType.Cabin;
				UIEventListener.Get(memberItems[i].RoleIcon.gameObject).onDragStart = OnMemberDragStart;
				UIEventListener.Get(memberItems[i].RoleIcon.gameObject).onPress = HideInfo;
				UIEventListener.Get(memberItems[i].RoleIcon.gameObject).onClick = OnEditCrewMemberClick;
			}
			_showMemberItem = null;
		}

		public void SetContent(List<RoleData> roleDatas, CabinDataInfo cabinDataInfo)
		{
			curCabinDataInfo = cabinDataInfo;
			curRoleDatas = roleDatas;
			PreCalculateRolePriority();
			roleSorter.SortType = sortType;
			roleSorter.SetCustomFunc(GetRolePriority);
			roleSorter.SetAndSort(curRoleDatas, CbOnSortFinished);
			SetMemberGroup(roleDatas);
			SetMaxPage(curRoleDatas.Count, 15);
			SetPage(1);
		}

		public UIMemberItem GetMemberItemByUID(string roleDataUid)
		{
			for (int i = 0; i < memberItems.Length; i++)
			{
				if (memberItems[i].CurRoleData != null && memberItems[i].CurRoleData.uid == roleDataUid)
				{
					return memberItems[i];
				}
			}
			return null;
		}

		public void AddOnDropCB(Action<MoveItemEvent> callback)
		{
			for (int i = 0; i < memberItems.Length; i++)
			{
				memberItems[i].AddOnDropCB(callback);
			}
		}

		public void AddOnLongPressCB(Action<MoveItemEvent> callback)
		{
			for (int i = 0; i < memberItems.Length; i++)
			{
				memberItems[i].AddOnLongPressCB(callback);
			}
		}

		public void SetOnClickCB(Action<GameObject> callback)
		{
			_onClickEditCrewCB = callback;
		}

		public RoleData FindTrueWorkingRoleInGroup(RoleData role)
		{
			if (role == null)
			{
				Log.Warn("role == null");
				return null;
			}
			if (role.behavior.Id == RoleBehavior.None)
			{
				return role;
			}
			if (!memberGroupDic.ContainsKey(role.RoleGroup))
			{
				Log.Warn("memberGroupDic.ContainsKey(role.RoleGroup). RoleGroup : " + role.RoleGroup);
				return null;
			}
			int num = 0;
			List<RoleData> list = memberGroupDic[role.RoleGroup];
			for (int i = 0; i < list.Count; i++)
			{
				RoleData roleData = list[i];
				if (SingletonBase<PlayerAirship>.Instance.GetCrewLocation(roleData.uid) != 0)
				{
					return roleData;
				}
			}
			return role;
		}

		public void SetRoleBehaviourInMemberGroupDic(RoleData targetRole, RoleBehavior behaviour)
		{
			if (targetRole == null)
			{
				Log.Warn("role == null");
				return;
			}
			if (!memberGroupDic.ContainsKey(targetRole.RoleGroup))
			{
				Log.Warn("memberGroupDic.ContainsKey(role.RoleGroup). RoleGroup : " + targetRole.RoleGroup);
				return;
			}
			UIMemberItem uIMemberItem = null;
			targetRole.SetBehavior(behaviour, isReal: true);
			uIMemberItem = GetMemberItemByUID(targetRole.uid);
			if (uIMemberItem != null)
			{
				uIMemberItem.ResetRoleData();
			}
			List<RoleData> list = memberGroupDic[targetRole.RoleGroup];
			for (int i = 0; i < list.Count; i++)
			{
				RoleData roleData = list[i];
				if (roleData != targetRole)
				{
					roleData.SetBehavior(behaviour, isReal: false);
					uIMemberItem = GetMemberItemByUID(roleData.uid);
					if (uIMemberItem != null)
					{
						uIMemberItem.ResetRoleData();
					}
				}
			}
		}

		private void OnMemberDragStart(GameObject go)
		{
			FormationRoleBase component = go.GetComponent<FormationRoleBase>();
			if (component != null && component.Role != null)
			{
				_isDragStart = true;
				CbOnMemberItemDrag(component);
			}
		}

		private void OnEditCrewMemberClick(GameObject go)
		{
			if (_onClickEditCrewCB != null)
			{
				_onClickEditCrewCB(go);
			}
		}

		private void HideInfo(GameObject go, bool isPress)
		{
			if (!isPress)
			{
				hovringInfo.Hide();
			}
		}

		private void CbOnMemberItemDrag(FormationRoleBase formationRoleBase)
		{
			UIMemberItem component = formationRoleBase.GetComponent<UIMemberItem>();
			if ((bool)component)
			{
				if (enableShowBonus)
				{
					hovringInfo.SetValueWithBonus(component.CurRoleData, uiMemberSlotCtrl, curCabinDataInfo);
				}
				else
				{
					hovringInfo.SetValue(FindTrueWorkingRoleInGroup(component.CurRoleData), curCabinDataInfo);
				}
			}
			if ((bool)_showMemberItem && _showMemberItem == component && !_isDragStart)
			{
				PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, delegate
				{
					PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
					panel.Role = formationRoleBase.Role;
				});
			}
			_isDragStart = false;
			_showMemberItem = component;
			ShowMemberInfo();
		}

		private void ShowMemberInfo()
		{
			if (!_showMemberItem)
			{
				hovringInfo.Hide();
				_showItemHighlight.transform.localPosition = Vector3.one * 10000f;
			}
			else
			{
				hovringInfo.UpdateProcessBar();
				_showItemHighlight.transform.position = _showMemberItem.transform.position;
			}
		}

		private void CbOnSortFinished(SortType sortType)
		{
			this.sortType = sortType;
			SetPage(curPageIndex);
		}

		protected override void V_SetPage(int pageIndex)
		{
			_showMemberItem = null;
			ShowMemberInfo();
			int num = 15 * (curPageIndex - 1);
			int count = curRoleDatas.Count;
			for (int i = 0; i < memberItems.Length; i++)
			{
				if (num < count)
				{
					memberItems[i].SetContent(curRoleDatas[num], sortType);
					memberItems[i].Show();
					num++;
				}
				else
				{
					memberItems[i].Hide();
				}
			}
		}

		private void SetMemberGroup(List<RoleData> roleDataList)
		{
			foreach (List<RoleData> value in memberGroupDic.Values)
			{
				value.Clear();
			}
			for (int i = 0; i < roleDataList.Count; i++)
			{
				RoleData roleData = roleDataList[i];
				if (!memberGroupDic.ContainsKey(roleData.RoleGroup))
				{
					memberGroupDic.Add(roleData.RoleGroup, new List<RoleData>());
				}
				memberGroupDic[roleData.RoleGroup].Add(roleData);
			}
		}

		private void PreCalculateRolePriority()
		{
			if (curRoleDatas == null || curCabinDataInfo == null)
			{
				return;
			}
			if (_rolePriority == null)
			{
				_rolePriority = new Dictionary<RoleData, float>(curRoleDatas.Count);
			}
			else
			{
				_rolePriority.Clear();
			}
			int count = curCabinDataInfo.Row.AdditionValueMap.Count;
			for (int i = 0; i < curRoleDatas.Count; i++)
			{
				float num = 0f;
				for (int j = 0; j < count; j++)
				{
					CabinAdditionDataValue cabinAdditionDataValue = curCabinDataInfo.Row.AdditionValueMap[j];
					if (RTDesignUtil.CrewModForm.HasRow(cabinAdditionDataValue.CrewModID))
					{
						R_DesignCrewModRow row = RTDesignUtil.CrewModForm.GetRow(cabinAdditionDataValue.CrewModID);
						for (int k = 0; k < row.CrewModEnableList.Length; k++)
						{
							num += CabinCrewBonusCalculator.GetSingleCrewBonus(curRoleDatas[i], row, k);
						}
					}
				}
				_rolePriority.Add(curRoleDatas[i], num);
			}
		}

		private float GetRolePriority(RoleData role)
		{
			if (_rolePriority == null)
			{
				PreCalculateRolePriority();
			}
			if (_rolePriority.TryGetValue(role, out var value))
			{
				return value;
			}
			return 0f;
		}
	}
}
