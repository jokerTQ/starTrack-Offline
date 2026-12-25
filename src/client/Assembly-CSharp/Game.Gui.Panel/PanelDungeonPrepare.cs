#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.PanelFormation;
using Game.Gui.Component.Role;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Dungeon;
using Game.Player.Energy;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelDungeonPrepare : PanelBase
	{
		private const int PROCESS_STATE_NONE = 0;

		private const int PROCESS_STATE_TEAM = 1;

		private const int PROCESS_STATE_HELPER = 2;

		[SerializeField]
		private UIButton _btnEnterDungeon;

		[SerializeField]
		private UIButton _btnExchange;

		[SerializeField]
		private GameObject _objBackpack;

		[SerializeField]
		private UILabel _labelBackpackCount;

		[SerializeField]
		private GameObject _objShop;

		[SerializeField]
		private List<FormationRoleHalf> _roleATK;

		[SerializeField]
		private List<UIRoleElement> _roleElementATK;

		[SerializeField]
		private List<FormationRoleSub> _roleSUP;

		[SerializeField]
		private List<UIRoleElement> _roleElementSUP;

		[SerializeField]
		private UILabel _totalTeamScore;

		[SerializeField]
		private UIButton _btnEdit;

		[SerializeField]
		private UILabel _labelAP;

		private readonly int tweenPlayEnter = 1;

		private readonly int tweenPlayStorageStart = 21;

		private readonly int tweenPlayStorageEnd = 29;

		private readonly int tweenPlayHelperStart = 31;

		private readonly int tweenPlayHelperEnd = 39;

		private readonly int tweenPlayExit = 99;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private int processState;

		private bool _awaked;

		private bool _itemExchanged;

		private UIScrollView _backpackScrollView;

		private UIGrid _backpackGrid;

		private ItemView _backpackItem;

		private List<ItemView> _backpackItemList;

		private string _previousPanelName;

		public EventDispatcher<PanelDungeonPrepareEvent> Event { get; private set; }

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		protected override void OnPanelAwake()
		{
			if (!_awaked)
			{
				Event = new EventDispatcher<PanelDungeonPrepareEvent>();
				InitUiTweens();
				InitBackpack();
				_awaked = true;
				_itemExchanged = false;
				_previousPanelName = string.Empty;
				processState = 0;
			}
		}

		protected override void OnPanelStart()
		{
			EventDelegate.Add(_btnExchange.onClick, Exchange);
			EventDelegate.Add(_btnEdit.onClick, OnTeamEditClick);
			EventDelegate.Add(_btnEnterDungeon.onClick, OnDungeonEnterClick);
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(OnReturnClick, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(4, UpdateRoleInfo);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(9, SetBackpack);
			if (customParameters != null && customParameters.Length >= 2)
			{
				int num = (int)customParameters[0];
				int num2 = (int)customParameters[1];
				if (num != 0 && num2 != 0)
				{
					SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectInstance = num;
					SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection = num2;
				}
			}
			if (customParameters != null && customParameters.Length >= 3)
			{
				try
				{
					_previousPanelName = (string)customParameters[2];
				}
				catch (Exception ex)
				{
					Log.Debug("{0}", ex.Message);
					_previousPanelName = string.Empty;
				}
			}
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(2, OnBackpackChange);
			if (!SingletonBase<PlayerBackpack>.Instance.Event.HasListener(1, OnBackpackChange))
			{
				SingletonBase<PlayerBackpack>.Instance.Event.AddListener(1, OnBackpackChange);
			}
			_labelAP.text = RTDesignUtil.DungeonSectionForm.GetRow(SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection).ApTicket.ToString();
			SetBackpack();
			SetBackpackQuantity();
			UpdateRoleInfo();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			_previousPanelName = string.Empty;
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveListener(2, OnBackpackChange);
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveListener(1, OnBackpackChange);
			}
		}

		protected override void OnPanelDestroy()
		{
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(4, UpdateRoleInfo);
		}

		private void InitUiTweens()
		{
			if (_uiTweens != null)
			{
				return;
			}
			_uiTweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (!_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					uIPlayTween.resetOnPlay = false;
					uIPlayTween.resetIfDisabled = true;
					_uiTweens[uIPlayTween.tweenGroup] = uIPlayTween;
				}
			}
			EventDelegate.Add(_uiTweens[tweenPlayEnter].onFinished, delegate
			{
				EnterOnFinished();
			}, oneShot: false);
			EventDelegate.Add(_uiTweens[tweenPlayExit].onFinished, delegate
			{
				BackOnFinished();
			}, oneShot: false);
			EventDelegate.Add(_uiTweens[tweenPlayHelperStart].onFinished, delegate
			{
				GetHelperList();
			}, oneShot: false);
			EventDelegate.Add(_uiTweens[tweenPlayHelperEnd].onFinished, delegate
			{
				EnterOnFinished();
			}, oneShot: false);
		}

		private void EnterOnFinished()
		{
			processState = 1;
		}

		private void BackOnFinished()
		{
			if (_previousPanelName != string.Empty)
			{
				SingletonBase<PanelManager>.Instance.OpenPanel(_previousPanelName);
			}
			SingletonBase<PanelManager>.Instance.ClosePanel("panel_dungeon_prepare");
		}

		private void InitBackpack()
		{
			_backpackScrollView = _objBackpack.transform.GetComponentInChildren<UIScrollView>();
			_backpackGrid = _backpackScrollView.transform.GetChild(0).GetComponent<UIGrid>();
			_backpackItem = _backpackGrid.transform.GetChild(0).GetComponent<ItemView>();
			_backpackItemList = new List<ItemView>();
			_backpackItemList.Add(_backpackItem);
		}

		private void SetBackpack(BackpackEvent evt = null)
		{
			int count = SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList.Count;
			if (_backpackItemList.Count > count)
			{
				for (int i = count; i < _backpackItemList.Count; i++)
				{
					if (i != 0)
					{
						UnityEngine.Object.Destroy(_backpackItemList[i].gameObject);
						_backpackItemList[i] = null;
					}
				}
				int num = _backpackItemList.Count - count;
				if (_backpackItemList.Count > 1)
				{
					if (count == 0)
					{
						_backpackItemList.RemoveRange(1, num - 1);
					}
					else
					{
						_backpackItemList.RemoveRange(count, num);
					}
				}
			}
			if (count <= 0)
			{
				_backpackItemList[0].gameObject.SetActive(value: false);
			}
			else
			{
				for (int j = 0; j < count; j++)
				{
					if (SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList[j] != null)
					{
						if (j > 0 && _backpackItemList.Count < j + 1)
						{
							ItemView itemView = (ItemView)UnityEngine.Object.Instantiate(_backpackItem);
							itemView.transform.parent = _backpackGrid.transform;
							itemView.transform.localScale = new Vector3(1f, 1f, 1f);
							_backpackItemList.Add(itemView);
						}
						_backpackItemList[j].SetItem(SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList[j]);
						_backpackItemList[j].gameObject.SetActive(value: true);
					}
				}
			}
			_backpackGrid.Reposition();
			_backpackScrollView.ResetPosition();
			_backpackScrollView.gameObject.SetActive(value: true);
		}

		private void OnBackpackChange(BackpackEvent e)
		{
			ClientBackpackType clientBackpackType = (ClientBackpackType)(int)e.EventArgs;
			if (clientBackpackType == ClientBackpackType.DungeonNormal)
			{
				SetBackpack();
				SetBackpackQuantity();
			}
		}

		private void SetBackpackQuantity()
		{
			int quantity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[1].quantity;
			int capacity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[1].capacity;
			_labelBackpackCount.text = $"{quantity}/{capacity}";
		}

		private void UpdateRoleInfo(RoleEvent evt = null)
		{
			List<RoleData>[] teamRoles = SingletonBase<PlayerRole>.Instance.GetTeamRoles();
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < 4; i++)
			{
				RoleData roleData = ((teamRoles.Length <= 0 || teamRoles[0].Count <= i) ? null : teamRoles[0][i]);
				RoleData roleData2 = ((teamRoles.Length <= 1 || teamRoles[1].Count <= i) ? null : teamRoles[1][i]);
				RoleUtil.CalculateAndSetSupAddValue(roleData, roleData2);
				_roleATK[i].showSupAdd = true;
				_roleATK[i].SetRole(roleData);
				_roleElementATK[i].SetRoleData(roleData);
				if (roleData != null)
				{
					list.Add(roleData);
				}
				_roleSUP[i].SetRole(roleData2);
				_roleElementSUP[i].SetRoleData(roleData2);
				if (roleData2 != null)
				{
					list.Add(roleData2);
				}
			}
			int dummyTeamScore = RoleUtil.GetDummyTeamScore(list);
			_totalTeamScore.text = dummyTeamScore.ToString();
		}

		private void Exchange()
		{
			PanelUtil.LaunchPanel("panel_inventory", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void GetHelperList()
		{
			processState = 2;
		}

		private bool CheckApEnougn()
		{
			int selectSection = SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection;
			if (selectSection == 0)
			{
				return false;
			}
			int energy = SingletonBase<PlayerEnergy>.Instance.GetEnergy(EnergyType.Action);
			int apTicket = RTDesignUtil.DungeonSectionForm.GetRow(selectSection).ApTicket;
			return energy >= apTicket;
		}

		private bool CheckRole()
		{
			return SingletonBase<PlayerRole>.Instance.IsRoleOverflow(showMsg: true);
		}

		private bool CheckBackpackFull()
		{
			return SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull(overflow: true);
		}

		private void OnReturnClick()
		{
			BR.GCorePanelMgr.ClosePanel("panel_dungeon_prepare");
			PanelUtil.LaunchPanel("panel_dungeon_select", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void OnTeamEditClick()
		{
			CommonUtil.LaunchRole(UIRolePageType.Formation);
		}

		private void OnDungeonEnterClick()
		{
			SingletonBase<PlayerDungeon>.Instance.EnterGame(SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectInstance, SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection);
		}
	}
}
