using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.BraceInput;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildInformation : MonoBehaviour
	{
		private GuildInfo mGuildInfo;

		[SerializeField]
		private UIBulletinEditor m_PropagadaEditor;

		[SerializeField]
		private UIGuildInvestmentMgr m_UIInvestMgr;

		[SerializeField]
		private UIGuildLevelUpgrade m_LevelMgr;

		[SerializeField]
		private UILabel m_GuildName;

		[SerializeField]
		private UILabel m_CommanderName;

		[SerializeField]
		private UILabel m_MemberAmount;

		[SerializeField]
		private UILabel _guildQQ;

		[SerializeField]
		private UILabel _guildArea;

		[SerializeField]
		private GameObject m_BtnApply;

		[SerializeField]
		private GameObject m_BtnCancel;

		[SerializeField]
		private GameObject m_BtnQuit;

		[SerializeField]
		private GameObject m_BtnDismantled;

		[SerializeField]
		private GameObject m_BtnEditor;

		[SerializeField]
		private GameObject m_BtnConfirm;

		[SerializeField]
		private BRInput _qqInput;

		[SerializeField]
		private UIAreaMenu _uiAreaMenu;

		private void Awake()
		{
			m_LevelMgr.Init(OnDevButtonClick);
			UIEventListener.Get(m_BtnQuit).onClick = OnQuitClick;
			UIEventListener.Get(m_BtnDismantled).onClick = OnDismantleClick;
			UIEventListener.Get(m_BtnEditor).onClick = OnEditorClick;
			UIEventListener.Get(m_BtnConfirm).onClick = OnSaveClick;
			UIEventListener.Get(m_BtnApply).onClick = OnApplyClick;
			UIEventListener.Get(m_BtnCancel).onClick = OnCancelClick;
		}

		public void Init(GuildInfo info)
		{
			if (info == null)
			{
				InfoError();
				return;
			}
			mGuildInfo = info;
			m_GuildName.text = info.Name;
			m_CommanderName.text = info.OwnerName;
			_guildArea.text = CommonUtil.AreaName(info.Area);
			if (!SingletonBase<PlayerGuild>.Instance.HaveGuild())
			{
				_guildQQ.text = "********";
				RefreshGuest();
			}
			else
			{
				_guildQQ.text = info.QQ;
				Refresh();
			}
		}

		public void Init(GuildSimpleInfo info)
		{
			if (info == null)
			{
				InfoError();
				return;
			}
			GuildInfo guildInfo = new GuildInfo();
			guildInfo.UID = info.UID;
			guildInfo.Name = info.Name;
			guildInfo.OwnerName = info.OwnerName;
			guildInfo.OwnerPID = info.OwnerPID;
			guildInfo.OwnerPType = info.OwnerPType;
			guildInfo.MemberCount = info.MemberCount;
			guildInfo.Area = info.Area;
			guildInfo.ADText = info.ADText;
			GuildBuild guildBuild = new GuildBuild();
			guildBuild.active = true;
			guildBuild.level = info.Level;
			guildBuild.xp = 0u;
			guildInfo.builds = new Dictionary<int, GuildBuild>();
			guildInfo.builds.Add(1, guildBuild);
			Init(guildInfo);
		}

		public void Refresh()
		{
			m_PropagadaEditor.SwitchOfficial();
			mGuildInfo = SingletonBase<PlayerGuild>.Instance.MyGuild;
			m_GuildName.text = mGuildInfo.Name;
			_guildQQ.text = mGuildInfo.QQ;
			m_CommanderName.text = mGuildInfo.OwnerName;
			RefreshLevelInfo();
			Refresh_PropagadaInfo();
			if (SingletonBase<PlayerGuild>.Instance.IsLeader)
			{
				m_BtnEditor.SetGoActive(bActive: true);
				m_BtnQuit.SetGoActive(bActive: false);
				m_BtnDismantled.SetGoActive(bActive: true);
			}
			else
			{
				m_BtnEditor.SetGoActive(bActive: false);
				m_BtnQuit.SetGoActive(bActive: true);
				m_BtnDismantled.SetGoActive(bActive: false);
			}
			m_BtnApply.SetGoActive(bActive: false);
			m_BtnCancel.SetGoActive(bActive: false);
		}

		public void RefreshGuest()
		{
			m_PropagadaEditor.SwitchOfficial();
			RefreshLevelInfo();
			Refresh_PropagadaInfo();
			if (SingletonBase<PlayerGuild>.Instance.gStatus == GuildStatus.none)
			{
				m_BtnApply.SetGoActive(bActive: true);
				m_BtnCancel.SetGoActive(bActive: false);
			}
			else if (SingletonBase<PlayerGuild>.Instance.ApplyGuildUID == mGuildInfo.UID)
			{
				m_BtnApply.SetGoActive(bActive: false);
				m_BtnCancel.SetGoActive(bActive: true);
			}
			else
			{
				m_BtnApply.SetGoActive(bActive: false);
				m_BtnCancel.SetGoActive(bActive: false);
			}
			m_BtnQuit.SetGoActive(bActive: false);
			m_BtnDismantled.SetGoActive(bActive: false);
		}

		public void InfoError()
		{
			m_GuildName.text = "ERROR";
			m_CommanderName.text = "ERROR";
			m_MemberAmount.text = "ERROR";
			m_LevelMgr.Update(0, 0, 0);
			m_BtnQuit.SetGoActive(bActive: false);
			m_BtnDismantled.SetGoActive(bActive: false);
			m_BtnApply.SetGoActive(bActive: false);
			m_BtnCancel.SetGoActive(bActive: false);
		}

		private void QuitGuild(UnitSettingOption[] option)
		{
			SingletonBase<PlayerGuild>.Instance.RequestServerQuitGuild();
		}

		private void GuildApplyCancel(UnitSettingOption[] option)
		{
			ParamUnitSettingOption<int> paramUnitSettingOption = UnitSettingOption.FindOption(option, "int_param") as ParamUnitSettingOption<int>;
			SingletonBase<PlayerGuild>.Instance.RequestServerApplyGuild(mGuildInfo.UID, mGuildInfo.Name, (uint)paramUnitSettingOption.paramLists[0]);
		}

		private bool CheckQQPass()
		{
			if (!string.IsNullOrEmpty(_qqInput.value))
			{
				if (_qqInput.value.Length <= 15)
				{
					return true;
				}
				_qqInput.value = mGuildInfo.QQ;
				BR.GSceneMgr.ShowConfirmMsg(931, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return false;
			}
			_qqInput.label.text = string.Empty;
			_qqInput.value = string.Empty;
			_qqInput.label.text = string.Empty;
			_qqInput.value = string.Empty;
			return true;
		}

		public void Refresh_PropagadaInfo()
		{
			string text = mGuildInfo.ADText;
			if (string.IsNullOrEmpty(text))
			{
				text = string.Empty;
			}
			m_PropagadaEditor.SetOfficialInfo(text);
			_qqInput.value = mGuildInfo.QQ;
			_qqInput.label.text = mGuildInfo.QQ;
			_uiAreaMenu.AreaID = mGuildInfo.Area;
		}

		private void InitLevelInfo()
		{
			RefreshLevelInfo();
		}

		public void RefreshLevelInfo()
		{
			if (mGuildInfo != null)
			{
				int num = (int)Mathf.Max(mGuildInfo.Level, 1f);
				m_LevelMgr.Update(num, (int)mGuildInfo.Xp, RTDesignUtil.GuildForm.BuildMap[1][num].needXP);
				m_MemberAmount.text = $"{mGuildInfo.MemberCount}/{RTDesignUtil.GuildForm.BuildMap[1][num].skillID}";
				m_UIInvestMgr.Refresh((int)mGuildInfo.Xp, RTDesignUtil.GuildForm.BuildMap[1][num].needXP);
			}
		}

		private void OnQuitClick(GameObject go)
		{
			BR.GSceneMgr.ShowConfirmCacelMsg(2001256, (Action<UnitSettingOption[]>)QuitGuild, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		private void OnDismantleClick(GameObject go)
		{
			if (SingletonBase<PlayerGuild>.Instance.MyGuild.MemberCount == 1)
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(2001256, (Action<UnitSettingOption[]>)QuitGuild, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(SingletonBase<PlayerGuild>.Instance.MyGuild.OwnerName);
			BR.GSceneMgr.ShowConfirmMsg(2001255, null, unitSettingOption);
		}

		private void OnApplyClick(GameObject go)
		{
			UnitSettingOption unitSettingOption = UnitSettingOption.ParamInt(1);
			UnitSettingOption unitSettingOption2 = UnitSettingOption.TextFormatParam(mGuildInfo.Name);
			BR.GSceneMgr.ShowConfirmCacelMsg(2001252, GuildApplyCancel, null, unitSettingOption2, unitSettingOption);
		}

		private void OnCancelClick(GameObject go)
		{
			UnitSettingOption unitSettingOption = UnitSettingOption.ParamInt(default(int));
			UnitSettingOption unitSettingOption2 = UnitSettingOption.TextFormatParam(mGuildInfo.Name);
			BR.GSceneMgr.ShowConfirmCacelMsg(2001253, GuildApplyCancel, null, unitSettingOption2, unitSettingOption);
		}

		private void OnEditorClick(GameObject go)
		{
			_qqInput.value = mGuildInfo.QQ;
			_qqInput.label.text = mGuildInfo.QQ;
			m_PropagadaEditor.SwitchEditor();
		}

		private void OnSaveClick(GameObject go)
		{
			string newOfficial = m_PropagadaEditor.GetNewOfficial();
			if (CheckQQPass())
			{
				if (string.IsNullOrEmpty(newOfficial))
				{
					BR.GSceneMgr.ShowConfirmMsg(149, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					return;
				}
				SingletonBase<PlayerGuild>.Instance.RequestServerEditOuter(EditType.AD, newOfficial, _qqInput.value);
				m_PropagadaEditor.SwitchOfficial();
			}
		}

		private void OnDevButtonClick()
		{
			int level = (int)mGuildInfo.Level;
			string title = string.Format(CommonUtil.GetText(2001223), CommonUtil.GetText(2001222));
			m_UIInvestMgr.Init((int)mGuildInfo.Xp, RTDesignUtil.GuildForm.BuildMap[1][level].needXP, title, OnUpgradeButtonClick);
			m_UIInvestMgr.SetItem(InvestType.Sepith, RTDesignUtil.GuildForm.BuildMap[1][level].CurrencyToXP);
		}

		private void OnUpgradeButtonClick(List<uint> donate)
		{
			donate.Insert(0, 1u);
			donate.Insert(0, 0u);
			SingletonBase<PlayerGuild>.Instance.RequestServerDonate(donate);
		}
	}
}
