using System;
using System.Collections.Generic;
using Game.Common;
using Game.Common.Checker;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.RewardReport;
using Game.Gui.Panel.Dungeon.Select;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Dungeon;
using Game.Player.Energy;
using Game.Player.EventDungeon;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelDungeonSelect : PanelBase
	{
		[SerializeField]
		private UIPlayTween _playIn;

		[SerializeField]
		private UIPlayTween _playOut;

		[SerializeField]
		private InstanceList _instanceSectionList;

		private TweenCtrl _tweenCtrl;

		private ElementCtrlHolder _ctrlHolder;

		private QueryData _queryData;

		private bool _confirm;

		[SerializeField]
		private UIButton _wipeOutBtn;

		[SerializeField]
		private UITicketSelectMenu _ticketsMenu;

		[SerializeField]
		private DungeonName _titlePrefab;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private DungeonSectionInfo _dungeonSectionInfo;

		private int instanceID;

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		public void Close()
		{
			_confirm = false;
			OnSelectPanelFinished();
		}

		protected override void OnPanelAwake()
		{
			_tweenCtrl = new TweenCtrl(base.gameObject, OnSelectPanelFinished, _playOut);
			_tweenCtrl.SetPlayTween(_playIn);
			_ctrlHolder = base.gameObject.GetOrAddComponent<ElementCtrlHolder>();
			_ctrlHolder.Init(_tweenCtrl);
		}

		private void GoToTabl(UnitSettingOption[] obj)
		{
			UnitSettingOption unitSettingOption = UnitSettingOption.FindOption(obj, "int_param");
			if (unitSettingOption != null)
			{
				int filterType = ((int[])unitSettingOption.value)[0];
				SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection = 0;
				_instanceSectionList.UpdateList(0, filterType);
				CheckShowConfirmButton();
			}
		}

		private void GoToExplorationType(UnitSettingOption[] obj)
		{
			UnitSettingOption unitSettingOption = UnitSettingOption.FindOption(obj, "int_param");
			if (unitSettingOption != null)
			{
				int explorationType = ((int[])unitSettingOption.value)[0];
				SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection = 0;
				_instanceSectionList.UpdateList(explorationType, 0);
				CheckShowConfirmButton();
			}
		}

		private void OnSelectPanelFinished()
		{
			if (_confirm)
			{
				PanelUtil.LaunchPanel("panel_dungeon_prepare", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
				_confirm = false;
			}
			SingletonBase<PanelManager>.Instance.ClosePanel("panel_dungeon_select");
		}

		private void OnClickClose(UnitSettingOption[] options)
		{
			SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection = 0;
		}

		private void OnClickConfirm(UnitSettingOption[] options)
		{
			_confirm = true;
		}

		private void OnSelectSection(PlayerDungeonEvent e)
		{
			int selectInstance = SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectInstance;
			int selectSection = SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection;
			InstanceListData section = SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.GetSection(selectInstance, selectSection);
			bool isEnabled = false;
			List<int> wipeOutTickets = RTDesignUtil.DungeonSectionForm.GetRow(selectSection).WipeOutTickets;
			if (section.Score == "S" && wipeOutTickets.Count > 0)
			{
				isEnabled = true;
			}
			_wipeOutBtn.isEnabled = isEnabled;
		}

		private void ShowWipeOutTickSelect()
		{
			_ticketsMenu.OnClickCB = OnClickWipeOut;
			int selectSection = SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection;
			List<int> wipeOutTickets = RTDesignUtil.DungeonSectionForm.GetRow(selectSection).WipeOutTickets;
			List<ItemStruct> list = new List<ItemStruct>();
			for (int i = 0; i < wipeOutTickets.Count; i++)
			{
				ItemStruct itemStruct = new ItemStruct(wipeOutTickets[i]);
				itemStruct.Amount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(wipeOutTickets[i]);
				list.Add(itemStruct);
			}
			_ticketsMenu.Show(list);
		}

		private void OnClickWipeOut(ItemStruct item)
		{
			Action<UnitSettingOption[]> confirmCb = delegate
			{
				CheckerArgs checkerArgs = new CheckerArgs();
				checkerArgs.AddCheckRoleFull();
				checkerArgs.AddCheckAnyBackpackFull(overflow: true);
				checkerArgs.AddCheckEnergyEnough(EnergyType.Action, GetSectionAp());
				checkerArgs.AddCheckItemEnough(item.Id, 1);
				if (CheckerUtil.Check(checkerArgs))
				{
					OpenLoadingMinor();
					PlayerDungeon.AddListener(41, OnWipeOutReceive);
					SingletonBase<PlayerDungeon>.Instance.SendWipeOut(item.Id);
				}
			};
			SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(2001312, confirmCb, null, UnitSettingOption.TextFormatParam(item.ItemName, GetSectionAp().ToString()));
		}

		private void OnWipeOutReceive(PlayerDungeonEvent obj)
		{
			ShowWipeOutTickSelect();
			PlayerDungeon.RemoveListener(41, OnWipeOutReceive);
			CloseLoadingMinor();
			CReportData cReportData = new CReportData();
			cReportData.Type = ReportType.DungeonRush;
			RewardUtil.ShowRewardReport(cReportData);
		}

		protected override void OnPanelStart()
		{
			EventDelegate.Add(_wipeOutBtn.onClick, ShowWipeOutTickSelect);
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(OnReturnClick, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			SingletonBase<PlayerEventDungeon>.Instance.Event.AddNotExistListener(3, CreateDungeonNameList);
			PlayerDungeon.AddListener(4097, OnSelectSection);
			PlayerDungeon.AddListener(8, OnReceiveInstanceList);
			SingletonBase<PlayerEventDungeon>.Instance.SendPublicEventListReq();
			OpenLoadingMinor();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			SingletonBase<PlayerEventDungeon>.Instance.Event.RemoveExistListener(3, CreateDungeonNameList);
			PlayerDungeon.RemoveListener(8, OnReceiveInstanceList);
			PlayerDungeon.RemoveListener(4097, OnSelectSection);
			_instanceSectionList.Close();
			_confirm = false;
		}

		protected override void OnPanelDestroy()
		{
		}

		private void CreateDungeonNameList(EventDungeonEvent evt = null)
		{
			CloseLoadingMinor();
			_grid.transform.DestroyChildren();
			List<EventDungeon> publicEvtList = SingletonBase<PlayerEventDungeon>.Instance.PublicEvtList;
			if (publicEvtList.Count > 0)
			{
				for (int i = 0; i < publicEvtList.Count; i++)
				{
					R_DesignDgnInstanceRow row = RTDesignUtil.DungeonInstanceForm.GetRow(publicEvtList[i].InstanceId);
					CreateDungeonName(row.Id, row.InstName, publicEvtList[i]);
				}
				BuildList(publicEvtList[0]);
			}
		}

		private void CreateDungeonName(int id, string name, EventDungeon evnt)
		{
			DungeonName dungeonName = (DungeonName)UnityEngine.Object.Instantiate(_titlePrefab);
			dungeonName.transform.SetParent(_grid.transform, worldPositionStays: false);
			dungeonName.transform.localScale = Vector3.one;
			dungeonName.setText(name);
			dungeonName.Id = id;
			EventDelegate eventDelegate = new EventDelegate(this, "BuildList");
			eventDelegate.parameters[0] = new EventDelegate.Parameter(evnt);
			EventDelegate.Add(dungeonName.Button.onClick, eventDelegate);
			_grid.Reposition();
		}

		private void BuildList(EventDungeon list)
		{
			SetBanner(list.Banner2);
			Timing.KillCoroutines("countdown");
			Timing.RunCoroutine(Countdown(list), "countdown");
			int instanceId = list.InstanceId;
			if (instanceId == 0)
			{
				PanelTool.ForcedClosePanel("panel_dungeon_select");
				return;
			}
			SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectInstance = instanceId;
			if (!SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.HasList(instanceId))
			{
				SingletonBase<PlayerDungeon>.Instance.GetInstanceList(instanceId);
				instanceID = instanceId;
				OpenLoadingMinor();
			}
			else
			{
				InitPanel(instanceId);
			}
		}

		private void OnReceiveInstanceList(PlayerDungeonEvent evnt = null)
		{
			CloseLoadingMinor();
			InitPanel(instanceID);
		}

		private void CheckShowConfirmButton()
		{
			QueryData queryData = new QueryData();
			queryData.AddButtonQuery(2, OnClickConfirm, UnitSettingOption.Click(CheckHasSectionId), UnitSettingOption.Click(CheckApEnougn));
			if (_instanceSectionList.GetDisplayCount() <= 0)
			{
				_ctrlHolder.CloseElement(queryData);
			}
			else
			{
				_ctrlHolder.LaunchElement(queryData);
			}
		}

		private bool CheckHasSectionId()
		{
			return SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectInstance != 0 && SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection != 0;
		}

		private bool CheckApEnougn()
		{
			CheckerArgs checkerArgs = new CheckerArgs();
			checkerArgs.AddCheckEnergyEnough(EnergyType.Action, GetSectionAp());
			return CheckerUtil.Check(checkerArgs);
		}

		private int GetSectionAp()
		{
			int selectSection = SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection;
			if (selectSection == 0)
			{
				return -1;
			}
			return RTDesignUtil.DungeonSectionForm.GetRow(selectSection).ApTicket;
		}

		private void InitPanel(int instance_id = -1)
		{
			_ctrlHolder.Launch(GetQueryData(instance_id));
			_instanceSectionList.Open();
			OnSelectSection(null);
		}

		private QueryData GetQueryData(int instance_id)
		{
			QueryData queryData = new QueryData();
			queryData.SetTweenGroup(1);
			queryData.AddButtonQuery(1, OnClickClose);
			queryData.AddButtonQuery(11, GoToExplorationType, UnitSettingOption.IgnoreEnd(), UnitSettingOption.ParamInt(1), UnitSettingOption.DefaultToggle());
			queryData.AddButtonQuery(12, GoToExplorationType, UnitSettingOption.IgnoreEnd(), UnitSettingOption.ParamInt(2));
			if (SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.HasEnableSection(instance_id))
			{
				queryData.AddButtonQuery(2, OnClickConfirm, UnitSettingOption.Click(CheckHasSectionId), UnitSettingOption.Click(CheckApEnougn));
			}
			return queryData;
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("Dungeon");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("Dungeon");
		}

		private void OnReturnClick()
		{
			BR.GCorePanelMgr.ClosePanel("panel_dungeon_select");
		}

		private void SetBanner(int bannerId)
		{
			_dungeonSectionInfo.setBanner(bannerId);
		}

		private IEnumerator<float> Countdown(EventDungeon evnt)
		{
			while (evnt != null)
			{
				long hours = evnt.RestTime / 60 / 60;
				long minutes = evnt.RestTime / 60 % 60;
				long seconds = evnt.RestTime % 60 % 60;
				_dungeonSectionInfo.CountDownText.text = $"{hours:D2}:{minutes:D2}:{seconds:D2}";
				if (evnt.RestTime == 0L)
				{
					_dungeonSectionInfo.CountDownText.gameObject.SetGoActive(bActive: false);
					break;
				}
				if (evnt.RestTime > 0)
				{
					evnt.RestTime--;
					yield return Timing.WaitForSeconds(1f);
				}
			}
		}
	}
}
