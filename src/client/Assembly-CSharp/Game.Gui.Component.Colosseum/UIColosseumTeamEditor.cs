#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.PanelFormation;
using Game.Gui.Component.Role;
using Game.Gui.Event;
using Game.Gui.Panel;
using Game.Player.Arena;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIColosseumTeamEditor : MonoBehaviour
	{
		[HideInInspector]
		public List<RoleData> nowTeam = new List<RoleData>();

		[SerializeField]
		private TweenPosition mFadeIn;

		[SerializeField]
		private UILabel mTxtForce;

		[SerializeField]
		private UILabel mDiffForce;

		[SerializeField]
		private UILabel mTheme;

		[SerializeField]
		private UIColosseumCrew uiCrew;

		[SerializeField]
		private UIColosseumCrewInfo uiCrewInfo;

		[SerializeField]
		private FormationRoleHalf[] mTeamMember;

		[SerializeField]
		private List<UIRoleIcon> _teamIconList;

		[SerializeField]
		private GameObject _btnPlusRole;

		[SerializeField]
		private GameObject _btnBanRole;

		[SerializeField]
		private GameObject _ruleTip;

		[SerializeField]
		private UIColosseumCharEffectInfo _uiCharEffectInfo;

		private int nowForce;

		private int newForce;

		private void Awake()
		{
			for (int i = 0; i < mTeamMember.Length; i++)
			{
				FormationRoleHalf formationRoleHalf = mTeamMember[i];
				UIMoveItem component = formationRoleHalf.GetComponent<UIMoveItem>();
				if (component == null)
				{
					Log.Error("Button should also have UIMoveItem and FormationRoleIcon component");
				}
				component.Event.AddNotExistListener(MoveItemEvent.ITEM_ON_DROP, TeamToCrew);
				UIEventListener.Get(formationRoleHalf.gameObject).onHover = OnCrewRoleHover;
			}
			for (int j = 0; j < mTeamMember.Length; j++)
			{
				UIEventListener.Get(_teamIconList[j].gameObject).onClick = OnRoleClick;
			}
			uiCrew.SetOnDropRolesAction(CrewToTeam);
			uiCrew.SetOnHoverRolesAction(OnCrewRoleHover);
			_btnPlusRole.GetOrAddComponent<UIEventListener>().onClick = OnPlusRoleClick;
			_btnBanRole.GetOrAddComponent<UIEventListener>().onClick = OnBanRoleClick;
		}

		private void OnEnable()
		{
			_btnPlusRole.SetGoActive(SingletonBase<PlayerArena>.Instance.IsBanModeOn);
			_btnBanRole.SetGoActive(SingletonBase<PlayerArena>.Instance.IsBanModeOn);
			_ruleTip.SetGoActive(!SingletonBase<PlayerArena>.Instance.IsBanModeOn);
			UIButton component;
			if ((bool)(component = _btnBanRole.GetComponent<UIButton>()))
			{
				component.isEnabled = SingletonBase<PlayerArena>.FInstanced.CurrentMode == ArenaMode.Ban;
			}
		}

		public void Init()
		{
			R_DesignTextForm textForm = RTDesignUtil.TextForm;
			if (SingletonBase<PlayerArena>.Instance.MyArenaTeam == null)
			{
				Log.Debug("Player Arena Team is NULL !!!");
				return;
			}
			mTheme.text = textForm.GetText(SingletonBase<PlayerArena>.Instance.IndividualGeneral.themeTextID);
			SetNowTeam();
			CalculateNewTeamForce();
			nowForce = newForce;
			mTxtForce.text = nowForce.ToString();
			UpdateTeamMember();
			uiCrew.Init(nowTeam);
			uiCrewInfo.UpdateRole(nowTeam[0]);
		}

		private bool ChkInsertInTeam(int select, RoleData role)
		{
			if (SingletonBase<PlayerArena>.Instance.IsBannedRole(role.RoleGroup))
			{
				BR.GSceneMgr.ShowConfirmMsg(1205, null);
				return false;
			}
			for (int i = 0; i < nowTeam.Count; i++)
			{
				if (nowTeam[i] != null && nowTeam[i].RoleGroup == role.RoleGroup)
				{
					if (i == select)
					{
						return true;
					}
					return false;
				}
			}
			return true;
		}

		private void ClosePanel()
		{
			PanelUtil.CheckToLaunchPanel("panel_colosseum", PanelAnchor.Center, OnClosePanelLaunchedPanelColosseumDo, PanelControlOption.ActivePanel, -1);
		}

		private void OnClosePanelLaunchedPanelColosseumDo()
		{
			PanelColosseum panel = BR.GCorePanelMgr.GetPanel<PanelColosseum>();
			panel.OnActiveMain();
		}

		private void PlayFadeIn()
		{
			mFadeIn.PlayForward();
		}

		private void PlayFadeOut()
		{
			mFadeIn.PlayReverse();
		}

		private void ShowInTeamCharInfo(RoleData roleData)
		{
			PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, delegate
			{
				PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
				panel.SetRole(roleData, DisplayType.Normal);
			});
		}

		private void OnPlusRoleClick(GameObject go)
		{
			_uiCharEffectInfo.Open();
			_uiCharEffectInfo.UpdateRole(SingletonBase<PlayerArena>.Instance.IndividualGeneral.plusRoleGroup, CommonUtil.GetText(200007920));
		}

		private void OnBanRoleClick(GameObject go)
		{
			_uiCharEffectInfo.Open();
			_uiCharEffectInfo.UpdateRole(SingletonBase<PlayerArena>.Instance.IndividualGeneral.banRoleGroup, CommonUtil.GetText(200007921));
		}

		private void SetNowTeam()
		{
			nowTeam.Clear();
			string empty = string.Empty;
			for (int i = 0; i < 4; i++)
			{
				empty = (i + 1).ToString();
				if (SingletonBase<PlayerArena>.Instance.MyArenaTeam.teams.ContainsKey(empty))
				{
					nowTeam.Add(SingletonBase<PlayerArena>.Instance.MyArenaTeam.teams[empty]);
				}
			}
		}

		private void UpdateAllData()
		{
			CalculateNewTeamForce();
			UpdateTeamMember();
			uiCrew.SettingCrew(nowTeam);
		}

		private void CalculateNewTeamForce()
		{
			newForce = RoleUtil.GetTeamScore(nowTeam);
		}

		private void UpdateTeamMember()
		{
			int count = nowTeam.Count;
			for (int i = 0; i < mTeamMember.Length; i++)
			{
				if (i >= count)
				{
					mTeamMember[i].SetRole(null);
				}
				else
				{
					mTeamMember[i].SetRole(nowTeam[i]);
				}
			}
			SetDiffForce();
		}

		private void SetDiffForce()
		{
			int num = newForce - nowForce;
			if (num == 0)
			{
				mDiffForce.gameObject.SetGoActive(bActive: false);
				mTxtForce.text = newForce.ToString();
				return;
			}
			mDiffForce.gameObject.SetGoActive(bActive: true);
			if (num > 0)
			{
				mDiffForce.text = $"({num:+0})";
				mDiffForce.color = Color.red;
			}
			else
			{
				mDiffForce.text = $"({num:0})";
				mDiffForce.color = Color.green;
			}
			mTxtForce.text = newForce.ToString();
		}

		private void OnCrewRoleHover(GameObject go, bool isHover)
		{
			if (isHover)
			{
				FormationRoleBase component = go.GetComponent<FormationRoleBase>();
				uiCrewInfo.UpdateRole(component.Role);
			}
		}

		private void OnRoleClick(GameObject go)
		{
			RoleData role = go.GetComponent<FormationRoleHalf>().Role;
			ShowInTeamCharInfo(role);
		}

		private void CrewToTeam(MoveItemEvent evt)
		{
			if (evt.dropSurface == null || evt.dropSurface.GetComponent<UIDragDropContainer>().reparentTarget == evt.source.transform.parent)
			{
				return;
			}
			FormationRoleIcon component = evt.source.GetComponent<FormationRoleIcon>();
			FormationRoleBase component2 = evt.dropSurface.GetComponent<FormationRoleBase>();
			if (component.Role == null)
			{
				return;
			}
			RoleData role = component.Role;
			int num = Array.IndexOf(mTeamMember, component2);
			if (ChkInsertInTeam(num, role))
			{
				if (num < nowTeam.Count)
				{
					RoleData item = nowTeam[num];
					nowTeam.Remove(item);
					nowTeam.Insert(num, role);
				}
				else
				{
					nowTeam.Add(role);
				}
				UpdateAllData();
			}
		}

		private void TeamToCrew(MoveItemEvent evt)
		{
			FormationRoleBase formationRoleBase = ((!(evt.dropSurface == null)) ? evt.dropSurface.GetComponent<FormationRoleBase>() : null);
			FormationRoleBase component = evt.source.GetComponent<FormationRoleBase>();
			RoleData role = component.Role;
			if (formationRoleBase == null)
			{
				if (nowTeam.Count > 1)
				{
					nowTeam.Remove(role);
					UpdateAllData();
				}
			}
			else if (formationRoleBase.Role != null)
			{
				int num = Array.IndexOf(mTeamMember, component);
				if (evt.dropSurface.GetComponent<UIDragDropContainer>().reparentTarget == evt.source.transform.parent)
				{
					nowTeam.Remove(role);
					nowTeam.Insert(num, formationRoleBase.Role);
					num = Array.IndexOf(mTeamMember, formationRoleBase);
					nowTeam[num] = role;
				}
				else if (ChkInsertInTeam(num, formationRoleBase.Role))
				{
					nowTeam.Remove(role);
					nowTeam.Insert(num, formationRoleBase.Role);
				}
				else
				{
					nowTeam.Remove(role);
				}
				UpdateAllData();
			}
		}
	}
}
