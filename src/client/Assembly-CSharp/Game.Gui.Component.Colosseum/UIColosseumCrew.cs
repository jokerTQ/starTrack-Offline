using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Common;
using Game.Gui.Component.PanelFormation;
using Game.Gui.Event;
using Game.Gui.Panel;
using Game.Player.Arena;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIColosseumCrew : MonoBehaviour
	{
		private const int PAGE_MAX_MEMBER = 25;

		[SerializeField]
		private UILabel mRoleAmount;

		[SerializeField]
		private UILabel mPage;

		[SerializeField]
		private UIGrid mGrid;

		[SerializeField]
		private RoleSorting mRoleSorting;

		[SerializeField]
		private GameObject[] mBtnPageSwitch;

		[SerializeField]
		private FormationRoleIcon[] mFRCrew;

		private int maxPage;

		private int currentPage;

		private List<RoleData> nowCrew = new List<RoleData>();

		public void Init(List<RoleData> exception)
		{
			SettingCrew(exception);
			calculateMaxPage();
			updateRoleExpand(null);
		}

		public void SettingCrew(List<RoleData> teamRole)
		{
			if (nowCrew == null)
			{
				nowCrew = new List<RoleData>();
			}
			nowCrew.Clear();
			int num = 0;
			foreach (RoleData value in SingletonBase<PlayerRole>.Instance.RolePool.Values)
			{
				if (!value.NonRegular)
				{
					num = 0;
					while (true)
					{
						if (num < teamRole.Count)
						{
							if (value.uid == teamRole[num].uid)
							{
								break;
							}
							num++;
							continue;
						}
						nowCrew.Add(value);
						break;
					}
				}
				num = 0;
			}
			if (mRoleSorting != null)
			{
				mRoleSorting.SetAndSort(nowCrew, refreshCrew);
			}
		}

		public void SetOnDropRolesAction(Action<MoveItemEvent> listener)
		{
			for (int i = 0; i < mFRCrew.Length; i++)
			{
				FormationRoleIcon formationRoleIcon = mFRCrew[i];
				UIMoveItem component = formationRoleIcon.GetComponent<UIMoveItem>();
				if (component == null)
				{
					Log.Error("Button should also have UIMoveItem and FormationRoleIcon component");
				}
				component.Event.AddNotExistListener(MoveItemEvent.ITEM_ON_DROP, listener);
			}
		}

		public void SetOnHoverRolesAction(UIEventListener.BoolDelegate action)
		{
			for (int i = 0; i < mFRCrew.Length; i++)
			{
				UIEventListener.Get(mFRCrew[i].gameObject).onHover = action;
			}
		}

		private void calculateMaxPage()
		{
			int num = nowCrew.Count + 24;
			maxPage = num / 25;
			if (maxPage <= 0)
			{
				maxPage = 1;
			}
			if (currentPage >= maxPage)
			{
				currentPage = maxPage - 1;
			}
			mPage.text = $"{currentPage + 1} / {maxPage}";
		}

		private void refreshCrew(SortType sortType)
		{
			int num = 0;
			for (int i = 0; i < 25; i++)
			{
				num = currentPage * 25 + i;
				if (num < nowCrew.Count)
				{
					mFRCrew[i].sortType = sortType;
					mFRCrew[i].SetRole(nowCrew[num]);
					mFRCrew[i].gameObject.SetGoActive(bActive: true);
				}
				else
				{
					mFRCrew[i].gameObject.SetGoActive(bActive: false);
				}
			}
			mGrid.Reposition();
			mPage.text = $"{currentPage + 1} / {maxPage}";
		}

		private void updateRoleExpand(RoleEvent evt)
		{
			int count = SingletonBase<PlayerRole>.Instance.RolePool.Count;
			int maxNumber = SingletonBase<PlayerRole>.Instance.MaxNumber;
			mRoleAmount.color = ((count >= maxNumber) ? Color.red : Color.white);
			mRoleAmount.text = $"{count}/{maxNumber}";
		}

		private void ShowInCrewCharInfo(FormationRoleBase role)
		{
			if (role.Role != null)
			{
				PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, OnShowCrewLaunchedPanelCharInfoDo);
			}
		}

		private void OnShowCrewLaunchedPanelCharInfoDo()
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			panel.SetRoleList(nowCrew, 0, DisplayType.Player);
		}

		private void onClick_PageSwitch(GameObject go)
		{
			int num = 0;
			int num2 = maxPage - 1;
			if (num2 > 0)
			{
				num = ((Array.IndexOf(mBtnPageSwitch, go) <= 0) ? ((currentPage + 1) % maxPage) : ((currentPage + num2) % maxPage));
				currentPage = num;
				if (mRoleSorting != null)
				{
					mRoleSorting.SetAndSort(nowCrew, refreshCrew);
				}
			}
		}

		private float GetRolePriority(RoleData role)
		{
			if (SingletonBase<PlayerArena>.Instance.IsScorePlusRole(role.RoleGroup))
			{
				return 1f;
			}
			if (SingletonBase<PlayerArena>.Instance.IsBannedRole(role.RoleGroup))
			{
				return -1f;
			}
			return 0f;
		}

		private void OnEnable()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(12, updateRoleExpand);
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(12, updateRoleExpand);
			}
		}

		private void Awake()
		{
			int num = 0;
			for (num = 0; num < mBtnPageSwitch.Length; num++)
			{
				UIEventListener.Get(mBtnPageSwitch[num]).onClick = onClick_PageSwitch;
			}
			if (!(mRoleSorting != null))
			{
				return;
			}
			if (SingletonBase<PlayerArena>.Instance.IsBanModeOn)
			{
				mRoleSorting.SetCustomFunc(GetRolePriority);
				return;
			}
			UIButton btnCustomSort = mRoleSorting.btnCustomSort;
			if (btnCustomSort != null)
			{
				btnCustomSort.gameObject.SetGoActive(bActive: false);
			}
		}
	}
}
